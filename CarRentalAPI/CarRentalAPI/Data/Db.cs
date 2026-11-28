using System;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CarRentalAPI.Data;

/// <summary>Opens connections to the SQL Server database (connection string is in appsettings.json).</summary>
public class Db
{
    private readonly string _connectionString;

    public Db(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing in appsettings.json");
    }

    public SqlConnection Open()
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }
}
