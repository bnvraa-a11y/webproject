using System.ComponentModel.DataAnnotations;

namespace CarRentalAPI.Models;

public class Customer
{
    public int CustomerId { get; set; }

    [Required]
    [RegularExpression(@"^[A-Za-z ]{3,100}$", ErrorMessage = "Full name must contain letters only (e.g. 12345 is not allowed).")]
    public string FullName { get; set; } = "";

    [Required]
    [RegularExpression(@"^(\+[0-9]{9,14}|[0-9]{10,15})$", ErrorMessage = "Phone must be 10-15 digits.")]
    public string Phone { get; set; } = "";

    [Required]
    [EmailAddress(ErrorMessage = "Email is not valid.")]
    public string Email { get; set; } = "";
}
