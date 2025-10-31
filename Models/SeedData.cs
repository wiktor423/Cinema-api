using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }
            context.Movie.AddRange(
                new Movie
                {
                    Title = "When Harry Met Sally",
                    ReleaseDate = new DateTime(1989, 2, 12, 0 ,0 ,0, DateTimeKind.Utc),
                    Genre = "Romantic Comedy",
                    Price = 7.99M, 
                    Rating = "3"
                },
                new Movie
                {
                    Title = "Ghostbusters ",
                    ReleaseDate = new DateTime(1984, 3, 13, 0 ,0 ,0, DateTimeKind.Utc),
                    Genre = "Comedy",
                    Price = 8.99M,
                    Rating = "3"
                },
                new Movie
                {
                    Title = "Ghostbusters 2",
                    ReleaseDate = new DateTime(1986, 2, 23, 0, 0, 0, DateTimeKind.Utc),
                    Genre = "Comedy",
                    Price = 9.99M,
                    Rating = "3"
                },
                new Movie
                {
                    Title = "Rio Bravo",
                    ReleaseDate = new DateTime(1959, 4, 15, 0 ,0 ,0, DateTimeKind.Utc),
                    Genre = "Western",
                    Price = 3.99M,
                    Rating = "3"
                }
            );
            context.SaveChanges();
        }
    }
}