namespace CinemaApp.Models;

public class Auditorium
{
    public int Id { get; set; }
    public string Name{ get; set; }
    public int RowNum { get; set; }

    public int SeatsPerRow { get; set; }

    public int CinemaId { get; set; }
    public Cinema Cinema { get; set; }

    public ICollection<Seat> Seats { get; set; }
    public ICollection<Session> Sessions { get; set; }
}