using Humanizer;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;
namespace CinemaApp.Models;

public class Seat
{
    public int Id{ get; set; }

    [Display(Name = "Column")]
    public int Xcoordinate { get; set; }

    [Display(Name = "Row")]
    public int Ycoordinate { get; set; }

    public int AuditoriumId { get; set; }
    public Auditorium Auditorium { get; set; }

    public int ReservationId { get; set; }
    public ICollection<Reservation> Reservations{ get; set; }
}