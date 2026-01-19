namespace CinemaApp.Models;

public class SeatMapResponse
{
    public int AuditoriumId { get; set; }
    public string AuditoriumName { get; set; }
    public int RowNum { get; set; }
    public int SeatsPerRow { get; set; }

    public int SessionId {get; set;}
    public List<SeatView> Seats { get; set; }
}
