using System.ComponentModel.DataAnnotations;
namespace CinemaApp.Models;

public class Cinema
{
    public int Id { get; set; }
    public string Name { get; set; }

    [Display(Name = "Number of sits")]
    public int SeatsNum { get; set; }

    [Display(Name = "Auditorium")]
    public Auditorium Auditorium { get; set; }
}