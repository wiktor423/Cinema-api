using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace MvcMovie.Data
{
    public class MvcMovieContext : IdentityDbContext<User>
    {
        public MvcMovieContext(DbContextOptions<MvcMovieContext> options)
            : base(options)
        {
        }

        public DbSet<Cinema> Cinemas { get; set; }
        public DbSet<Session> Sessions { get; set; }
        
        public DbSet<Auditorium> Auditoriums { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); 

            builder.Entity<User>().ToTable("Users");
            builder.Entity<IdentityRole>().ToTable("Roles");
            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
            builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");

            builder.Entity<Cinema>()
                .HasOne(c => c.Auditorium)
                .WithOne(a => a.Cinema)
                .HasForeignKey<Auditorium>(a => a.CinemaId)
                .OnDelete(DeleteBehavior.Cascade);

            //Auditorium 1:N Seats
            builder.Entity<Auditorium>()
                .HasMany(a => a.Seats)
                .WithOne(s => s.Auditorium)
                .HasForeignKey(s => s.AuditoriumId)
                .OnDelete(DeleteBehavior.Cascade);

            //Auditorium 1:N Session
            builder.Entity<Auditorium>()
                .HasMany(s => s.Sessions)
                .WithOne(a => a.Auditorium)
                .HasForeignKey(s => s.AuditoriumId)
                .OnDelete(DeleteBehavior.Cascade);

            //Session 1:N Reservation 
            builder.Entity<Session>()
                .HasMany(s => s.Reservations)
                .WithOne(r => r.Session)
                .HasForeignKey(r => r.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seat 1:N Reservations
            builder.Entity<Seat>()
            .HasMany(s => s.Reservations)
            .WithOne(r => r.Seat)
            .HasForeignKey(r => r.SeatId)
            .OnDelete(DeleteBehavior.Cascade);

            //A seat can be reserved only once per session    
            builder.Entity<Reservation>()
            .HasIndex(r => new { r.SessionId, r.SeatId })
            .IsUnique();

        }

    }
}
