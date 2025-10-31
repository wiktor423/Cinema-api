using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMovie.Models;

public class Movie
{
    private DateTime _releaseDate; 
    public int Id { get; set; }
    public string? Title { get; set; }
    [Display(Name = "Release Date")]
    [DataType(DataType.Date)]
    public DateTime ReleaseDate {
        get => _releaseDate;
        set => _releaseDate = DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }
    public string? Genre { get; set; }
    [Column(TypeName = "Decimal(18, 2)")]
    public decimal Price { get; set; } 
    public string? Rating {  get; set; }
}