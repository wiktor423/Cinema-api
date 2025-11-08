namespace CinemaApp.Models;
public class Cinema
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int SeatsNum { get; set; }

    public Auditorium Auditorium { get; set; }
}