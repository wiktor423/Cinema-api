using System.ComponentModel.DataAnnotations;
using Humanizer;
namespace CinemaApp.Models;


public class Session
{
    public int Id { get; set; }
    [Required]
    [Display(Name = "Movie title")]
    public string FilmTitle { get; set; }
    [Required]
    [Display(Name = "Start time")]
    public DateTime StartTime { get; set; } 
    [Required]
    [Display(Name = "Auditorium")]
    public int AuditoriumId { get; set; }

    public Auditorium? Auditorium { get; set; } 

    public ICollection<Reservation>? Reservations {get; set;} 
}   