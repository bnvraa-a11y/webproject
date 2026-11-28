using CarRentalAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CarRentalAPI.Controllers;

/// <summary>Shared helpers: access to the database and friendly messages for SQL errors.</summary>
public abstract class DbControllerBase : ControllerBase
{
    protected readonly Db Db;

    protected DbControllerBase(Db db) => Db = db;

    protected IActionResult SqlError(SqlException ex) => ex.Number switch
    {
        547 => BadRequest(new { message = "Rejected by a database constraint: " + ex.Message }),
        2627 or 2601 => Conflict(new { message = "Duplicate value (must be unique): " + ex.Message }),
        _ => StatusCode(500, new { message = "Database error: " + ex.Message })
    };
}
