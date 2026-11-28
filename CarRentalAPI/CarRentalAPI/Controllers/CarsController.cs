using System.Collections.Generic;
using CarRentalAPI.Data;
using CarRentalAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CarRentalAPI.Controllers;

[Route("api/cars")]
[ApiController]
public class CarsController : DbControllerBase
{
    private const string DefaultImage = "/images/car-placeholder.svg";

    public CarsController(Db db) : base(db) { }

    // GET api/cars            -> all cars
    // GET api/cars?search=au  -> search in ONE table (Cars)
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search)
    {
        const string sql = @"
            SELECT CarId, Brand, Model, [Year], PricePerDay, ImageUrl
            FROM Cars
            WHERE @search IS NULL OR Brand LIKE @like OR Model LIKE @like
            ORDER BY CarId";

        using var con = Db.Open();
        using var cmd = new SqlCommand(sql, con);
        AddSearch(cmd, search);

        var cars = new List<Car>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) cars.Add(ReadCar(reader));
        return Ok(cars);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        using var con = Db.Open();
        using var cmd = new SqlCommand(
            "SELECT CarId, Brand, Model, [Year], PricePerDay, ImageUrl FROM Cars WHERE CarId = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Ok(ReadCar(reader)) : NotFound(new { message = $"Car {id} not found." });
    }

    // INSERT - CarId is generated automatically (IDENTITY)
    [HttpPost]
    public IActionResult Create(Car car)
    {
        const string sql = @"
            INSERT INTO Cars (Brand, Model, [Year], PricePerDay, ImageUrl)
            OUTPUT INSERTED.CarId
            VALUES (@brand, @model, @year, @price, @image)";
        try
        {
            using var con = Db.Open();
            using var cmd = new SqlCommand(sql, con);
            AddParameters(cmd, car);
            car.CarId = (int)cmd.ExecuteScalar()!;
            return CreatedAtAction(nameof(GetById), new { id = car.CarId }, car);
        }
        catch (SqlException ex) { return SqlError(ex); }
    }

    // UPDATE - only the row with this id changes
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Car car)
    {
        const string sql = @"
            UPDATE Cars
            SET Brand = @brand, Model = @model, [Year] = @year, PricePerDay = @price, ImageUrl = @image
            WHERE CarId = @id";
        try
        {
            using var con = Db.Open();
            using var cmd = new SqlCommand(sql, con);
            AddParameters(cmd, car);
            cmd.Parameters.AddWithValue("@id", id);
            if (cmd.ExecuteNonQuery() == 0) return NotFound(new { message = $"Car {id} not found." });
            car.CarId = id;
            return Ok(car);
        }
        catch (SqlException ex) { return SqlError(ex); }
    }

    // DELETE - the car's rentals are deleted too (ON DELETE CASCADE)
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            using var con = Db.Open();
            using var count = new SqlCommand("SELECT COUNT(*) FROM Rentals WHERE CarId = @id", con);
            count.Parameters.AddWithValue("@id", id);
            int rentals = (int)count.ExecuteScalar()!;

            using var cmd = new SqlCommand("DELETE FROM Cars WHERE CarId = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            if (cmd.ExecuteNonQuery() == 0) return NotFound(new { message = $"Car {id} not found." });

            return Ok(new { message = $"Car {id} deleted, together with {rentals} related rental(s)." });
        }
        catch (SqlException ex) { return SqlError(ex); }
    }

    private static void AddParameters(SqlCommand cmd, Car car)
    {
        cmd.Parameters.AddWithValue("@brand", car.Brand.Trim());
        cmd.Parameters.AddWithValue("@model", car.Model.Trim());
        cmd.Parameters.AddWithValue("@year", car.Year);
        cmd.Parameters.AddWithValue("@price", car.PricePerDay);
        cmd.Parameters.AddWithValue("@image",
            string.IsNullOrWhiteSpace(car.ImageUrl) ? DefaultImage : car.ImageUrl.Trim());
    }

    internal static void AddSearch(SqlCommand cmd, string? search)
    {
        bool empty = string.IsNullOrWhiteSpace(search);
        cmd.Parameters.AddWithValue("@search", empty ? System.DBNull.Value : search!.Trim());
        cmd.Parameters.AddWithValue("@like", empty ? "%" : "%" + search!.Trim() + "%");
    }

    private static Car ReadCar(SqlDataReader r) => new()
    {
        CarId = r.GetInt32(0),
        Brand = r.GetString(1),
        Model = r.GetString(2),
        Year = r.GetInt32(3),
        PricePerDay = r.GetDecimal(4),
        ImageUrl = r.GetString(5)
    };
}
