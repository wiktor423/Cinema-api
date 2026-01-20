namespace CinemaApp.Models; 

public class ReservationDto
{
    public string? UserId{get; set;}
    public int SessionId {get; set;}
    public int SeatId {get; set;}
    public int? ReservationId { get; set; }
    public string? FilmTitle { get; set; }
    public DateTime? StartTime { get; set; }
    public int? XCoordinate { get; set; } 
    public int? YCoordinate { get; set; } 
}