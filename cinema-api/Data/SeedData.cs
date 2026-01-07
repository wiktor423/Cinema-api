using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CinemaApp.Models;
using System;
using System.Linq;

namespace CinemaApp.Data; 

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new CinemaContext(serviceProvider.GetRequiredService<DbContextOptions<CinemaContext>>()))
        {
            if (context.Cinemas.Any() || context.Auditoriums.Any())
                return;

            var cinemas = new[]
            {
                new Cinema {Name = "Kino Femina",  SeatsNum = 50},
                new Cinema {Name = "Kino Luna",    SeatsNum = 60},
                new Cinema {Name = "Kino Muranów", SeatsNum = 40}
            };

            context.Cinemas.AddRange(cinemas);
            context.SaveChanges();

            var auditoriums = new[]
            {
                new Auditorium {Name = "Kino Femina - Auditorium", RowNum = 5, SeatsPerRow = 10, CinemaId = cinemas[0].Id, Cinema = cinemas[0]},
                new Auditorium {Name = "Kino Luna - Auditorium",   RowNum = 6, SeatsPerRow = 10, CinemaId = cinemas[1].Id, Cinema = cinemas[1]},
                new Auditorium {Name = "Kino Muranów - Auditorium", RowNum = 4, SeatsPerRow = 10, CinemaId = cinemas[2].Id, Cinema = cinemas[2]}
            };

            cinemas[0].Auditorium = auditoriums[0]; 
            cinemas[1].Auditorium = auditoriums[1]; 
            cinemas[2].Auditorium = auditoriums[2]; 

            context.Auditoriums.AddRange(auditoriums);
            context.SaveChanges();

            foreach(var auditorium in auditoriums)
            {
                var seats = new List<Seat>(); 

                for(int row = 1; row <= auditorium.RowNum; row++)
                {
                    for(int col = 1; col <= auditorium.SeatsPerRow; col++)
                    {
                        seats.Add(new Seat
                        {
                            Xcoordinate = col, 
                            Ycoordinate = row, 
                            AuditoriumId = auditorium.Id
                        });
                    }
                }

                context.Seats.AddRange(seats);

            }
            context.SaveChanges();
        } 
    }
}