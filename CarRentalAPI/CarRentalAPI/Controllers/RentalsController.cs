using System;
using System.Collections.Generic;
using CarRentalAPI.Data;
using CarRentalAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CarRentalAPI.Controllers;

[Route("api/rentals")]
[ApiController]
public class RentalsController : DbControllerBase
{
    // JOIN of three tables: Rentals + Customers + Cars
    private const string JoinSelect = @"
        SELECT r.RentalId, r.CarId, r.CustomerId,
               c.FullName, c.Phone,
               car.Brand + ' ' + car.Model AS CarName, car.PricePerDay,
               r.StartDate, r.EndDate,
               DATEDIFF(DAY, r.StartDate, r.EndDate) AS Days,
               r.TotalPrice
        FROM Rentals r
        INNER JOIN Customers c ON c.CustomerId = r.CustomerId
        INNER JOIN Cars car    ON car.CarId    = r.CarId";

    public RentalsController(Db db) : base(db) { }

    // GET api/rentals?search=tesla -> search across MULTIPLE tables (JOIN)
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search)
    {
        string sql = JoinSelect + @"
            WHERE @search IS NULL
               OR c.FullName LIKE @like OR c.Phone LIKE @like
               OR car.Brand  LIKE @like OR car.Model LIKE @like
            ORDER BY r.StartDate, r.RentalId";

        using var con = Db.Open();
        using var cmd = new SqlCommand(sql, con);
        CarsController.AddSearch(cmd, search);

        var rentals = new List<RentalView>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) rentals.Add(ReadRental(reader));
        return Ok(rentals);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        using var con = Db.Open();
        using var cmd = new SqlCommand(JoinSelect + " WHERE r.RentalId = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Ok(ReadRental(reader)) : NotFound(new { message = $"Rental {id} not found." });
    }

    [HttpPost]
    public IActionResult Create(RentalInput input)
    {
        try
        {
            using var con = Db.Open();
            var total = CalculateTotal(con, input, out var error);
            if (error != null) return error;

            using var cmd = new SqlCommand(@"
                INSERT INTO Rentals (CarId, CustomerId, StartDate, EndDate, TotalPrice)
                OUTPUT INSERTED.RentalId
                VALUES (@car, @customer, @start, @end, @total)", con);
            AddParameters(cmd, input, total);
            int id = (int)cmd.ExecuteScalar()!;
            return CreatedAtAction(nameof(GetById), new { id }, new { rentalId = id, totalPrice = total });
        }
        catch (SqlException ex) { return SqlError(ex); }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, RentalInput input)
    {
        try
        {
            using var con = Db.Open();
            var total = CalculateTotal(con, input, out var error);
            if (error != null) return error;

            using var cmd = new SqlCommand(@"
                UPDATE Rentals
                SET CarId = @car, CustomerId = @customer, StartDate = @start, EndDate = @end, TotalPrice = @total
                WHERE RentalId = @id", con);
            AddParameters(cmd, input, total);
            cmd.Parameters.AddWithValue("@id", id);
            if (cmd.ExecuteNonQuery() == 0) return NotFound(new { message = $"Rental {id} not found." });
            return Ok(new { rentalId = id, totalPrice = total });
        }
        catch (SqlException ex) { return SqlError(ex); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            using var con = Db.Open();
            using var cmd = new SqlCommand("DELETE FROM Rentals WHERE RentalId = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            if (cmd.ExecuteNonQuery() == 0) return NotFound(new { message = $"Rental {id} not found." });
            return Ok(new { message = $"Rental {id} deleted." });
        }
        catch (SqlException ex) { return SqlError(ex); }
    }

    /// <summary>Total price = number of days x the car's price per day.</summary>
    private decimal CalculateTotal(SqlConnection con, RentalInput input, out IActionResult? error)
    {
        error = null;
        int days = (input.EndDate!.Value.Date - input.StartDate!.Value.Date).Days;
        if (days <= 0)
        {
            error = BadRequest(new { message = "End date must be after start date." });
            return 0;
        }

        using var cmd = new SqlCommand("SELECT PricePerDay FROM Cars WHERE CarId = @id", con);
        cmd.Parameters.AddWithValue("@id", input.CarId);
        var price = cmd.ExecuteScalar();
        if (price == null)
        {
            error = BadRequest(new { message = $"Car {input.CarId} does not exist." });
            return 0;
        }
        return days * (decimal)price;
    }

    private static void AddParameters(SqlCommand cmd, RentalInput input, decimal total)
    {
        cmd.Parameters.AddWithValue("@car", input.CarId);
        cmd.Parameters.AddWithValue("@customer", input.CustomerId);
        cmd.Parameters.AddWithValue("@start", input.StartDate!.Value.Date);
        cmd.Parameters.AddWithValue("@end", input.EndDate!.Value.Date);
        cmd.Parameters.AddWithValue("@total", total);
    }

    private static RentalView ReadRental(SqlDataReader r) => new()
    {
        RentalId = r.GetInt32(0),
        CarId = r.GetInt32(1),
        CustomerId = r.GetInt32(2),
        CustomerName = r.GetString(3),
        Phone = r.GetString(4),
        CarName = r.GetString(5),
        PricePerDay = r.GetDecimal(6),
        StartDate = r.GetDateTime(7),
        EndDate = r.GetDateTime(8),
        Days = r.GetInt32(9),
        TotalPrice = r.GetDecimal(10)
    };
}
