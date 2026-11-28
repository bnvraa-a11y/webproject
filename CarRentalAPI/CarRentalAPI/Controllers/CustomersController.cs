using System.Collections.Generic;
using CarRentalAPI.Data;
using CarRentalAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CarRentalAPI.Controllers;

[Route("api/customers")]
[ApiController]
public class CustomersController : DbControllerBase
{
    public CustomersController(Db db) : base(db) { }

    // GET api/customers?search=ahmed -> search in ONE table (Customers)
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search)
    {
        const string sql = @"
            SELECT CustomerId, FullName, Phone, Email
            FROM Customers
            WHERE @search IS NULL OR FullName LIKE @like OR Phone LIKE @like OR Email LIKE @like
            ORDER BY CustomerId";

        using var con = Db.Open();
        using var cmd = new SqlCommand(sql, con);
        CarsController.AddSearch(cmd, search);

        var customers = new List<Customer>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) customers.Add(ReadCustomer(reader));
        return Ok(customers);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        using var con = Db.Open();
        using var cmd = new SqlCommand(
            "SELECT CustomerId, FullName, Phone, Email FROM Customers WHERE CustomerId = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Ok(ReadCustomer(reader)) : NotFound(new { message = $"Customer {id} not found." });
    }

    [HttpPost]
    public IActionResult Create(Customer customer)
    {
        const string sql = @"
            INSERT INTO Customers (FullName, Phone, Email)
            OUTPUT INSERTED.CustomerId
            VALUES (@name, @phone, @email)";
        try
        {
            using var con = Db.Open();
            using var cmd = new SqlCommand(sql, con);
            AddParameters(cmd, customer);
            customer.CustomerId = (int)cmd.ExecuteScalar()!;
            return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
        }
        catch (SqlException ex) { return SqlError(ex); }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Customer customer)
    {
        const string sql = @"
            UPDATE Customers SET FullName = @name, Phone = @phone, Email = @email
            WHERE CustomerId = @id";
        try
        {
            using var con = Db.Open();
            using var cmd = new SqlCommand(sql, con);
            AddParameters(cmd, customer);
            cmd.Parameters.AddWithValue("@id", id);
            if (cmd.ExecuteNonQuery() == 0) return NotFound(new { message = $"Customer {id} not found." });
            customer.CustomerId = id;
            return Ok(customer);
        }
        catch (SqlException ex) { return SqlError(ex); }
    }

    // DELETE - the customer's rentals are deleted too (ON DELETE CASCADE)
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            using var con = Db.Open();
            using var count = new SqlCommand("SELECT COUNT(*) FROM Rentals WHERE CustomerId = @id", con);
            count.Parameters.AddWithValue("@id", id);
            int rentals = (int)count.ExecuteScalar()!;

            using var cmd = new SqlCommand("DELETE FROM Customers WHERE CustomerId = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            if (cmd.ExecuteNonQuery() == 0) return NotFound(new { message = $"Customer {id} not found." });

            return Ok(new { message = $"Customer {id} deleted, together with {rentals} related rental(s)." });
        }
        catch (SqlException ex) { return SqlError(ex); }
    }

    private static void AddParameters(SqlCommand cmd, Customer c)
    {
        cmd.Parameters.AddWithValue("@name", c.FullName.Trim());
        cmd.Parameters.AddWithValue("@phone", c.Phone.Trim());
        cmd.Parameters.AddWithValue("@email", c.Email.Trim());
    }

    private static Customer ReadCustomer(SqlDataReader r) => new()
    {
        CustomerId = r.GetInt32(0),
        FullName = r.GetString(1),
        Phone = r.GetString(2),
        Email = r.GetString(3)
    };
}
