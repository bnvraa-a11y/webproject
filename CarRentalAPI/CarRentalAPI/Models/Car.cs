using System.ComponentModel.DataAnnotations;

namespace CarRentalAPI.Models;

public class Car
{
    public int CarId { get; set; }

    [Required]
    [RegularExpression(@"^[A-Za-z][A-Za-z\- ]{1,49}$", ErrorMessage = "Brand must contain letters only (no numbers).")]
    public string Brand { get; set; } = "";

    [Required]
    [RegularExpression(@"^[A-Za-z0-9][A-Za-z0-9\- ]{0,49}$", ErrorMessage = "Model may contain letters, numbers, spaces and '-'.")]
    public string Model { get; set; } = "";

    [Range(1990, 2030, ErrorMessage = "Year must be between 1990 and 2030.")]
    public int Year { get; set; }

    [Range(1, 100000, ErrorMessage = "Price per day must be greater than 0.")]
    public decimal PricePerDay { get; set; }

    public string? ImageUrl { get; set; }
}
