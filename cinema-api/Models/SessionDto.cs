using System.Security.Cryptography.X509Certificates;

namespace CinemaApp.Models; 

public class SessionDto
{   
    public int Id {get; set;}
    public string FilmTitle { get; set; }
    public DateTime StartTime { get; set; } 
    public int AuditoriumId {get; set;}
}