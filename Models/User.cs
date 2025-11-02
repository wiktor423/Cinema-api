using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMovie.Models;

public class User
{
    public int Id { get; set; }

    [StringLength(20, MinimumLength = 3)]
    [Required]
    public string? FisrtName { get; set; }

    [StringLength(20, MinimumLength = 3)]
    [Required]
    public string? LastName { get; set; }

    [RegularExpression(@"^\d+$", ErrorMessage = "Phone number must contain only digits.")]
    [Required]
    public string? PhoneNumber { get; set; }
}