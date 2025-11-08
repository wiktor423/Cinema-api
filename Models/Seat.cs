using Humanizer;
namespace CinemaApp.Models;

public class Seat
{
    public int Id{ get; set; }
    public int Xcoordinate { get; set; }
    public int Ycoodinate { get; set; }

    public int AuditoriumId { get; set; }
    public Auditorium Auditorium { get; set; }

    public int ReservationId { get; set; }
    public ICollection<Reservation> Reservations{ get; set; }
}