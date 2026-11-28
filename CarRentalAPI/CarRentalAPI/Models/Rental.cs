using System;
using System.ComponentModel.DataAnnotations;

namespace CarRentalAPI.Models;

/// <summary>What the client sends when creating / updating a rental.</summary>
public class RentalInput
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a car.")]
    public int CarId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a customer.")]
    public int CustomerId { get; set; }

    [Required] public DateTime? StartDate { get; set; }
    [Required] public DateTime? EndDate { get; set; }
}

/// <summary>A rental row joined with its car and customer (result of the JOIN query).</summary>
public class RentalView
{
    public int RentalId { get; set; }
    public int CarId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string CarName { get; set; } = "";
    public decimal PricePerDay { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Days { get; set; }
    public decimal TotalPrice { get; set; }
}
