
namespace CinemaApp.Models;
public class CinemaDto
{
    public int Id {get; set;}
    public string Name {get; set;}
    public int  SeatsNum {get; set;}
    public AuditoriumDto Auditorium {get; set;}
}