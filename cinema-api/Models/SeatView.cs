namespace CinemaApp.Models; 

public class SeatView
{
        public int Id { get; set; }
        public int Xcoordinate { get; set; }
        public int Ycoordinate { get; set; } 
        public bool IsReserved { get; set; }
        public int AuditoriumId{get; set;}
}