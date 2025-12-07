using Humanizer;
namespace CinemaApp.Models;

public class Reservation
{
    public int Id{ get; set; }

    public int SessionId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Session? Session { get; set; }

    public string UserId { get; set; }
    public User? User { get; set; }
    
    public int SeatId { get; set; }
    public Seat? Seat{ get; set; } 
}