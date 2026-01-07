using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;
using Microsoft.AspNetCore.Identity;
namespace CinemaApp.Models;


public class User : IdentityUser
{
    [StringLength(20, MinimumLength = 3)]
    [Required]
    public string? FirstName { get; set; }

    [StringLength(20, MinimumLength = 3)]
    [Required]
    public string? LastName { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}