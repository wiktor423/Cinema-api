using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CinemaApp.Data;
using CinemaApp.Models;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Identity;
using Npgsql;
using Microsoft.AspNetCore.Authorization;

namespace CinemaApp.Controllers; 

[ApiController] 
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly CinemaContext _context; 
    private readonly UserManager<User> _userManager;

    public ReservationsController(CinemaContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }
   

    [HttpGet("{seatId}/{sessionId}")]
    public IActionResult Create(int seatId, int sessionId)
    {   
        var session = _context.Sessions.FirstOrDefault(s => s.Id == sessionId);
        var seat = _context.Seats.FirstOrDefault(s => s.Id == seatId); 

        if(session == null || seat == null)
        {
            return NotFound();
        }

        var user_Id = _userManager.GetUserId(User);
        var user = _context.Users.FirstOrDefault(u => u.Id == user_Id);

        var viewModel = new Reservation
        {
            SessionId = sessionId,
            UserId = user_Id,
            SeatId = seatId,
            Session = session,
            Seat = seat, 
        };

        return Ok(viewModel);
    }

    [HttpGet("mine")]
    [Authorize]
    public async Task<IActionResult> GetMyReservations()
    {   
        var userId = _userManager.GetUserId(User);

        //if(userId == null) return Unauthorized();

        var reservations = await _context.Reservations
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.Session.StartTime) 
            .Select(r => new ReservationDto
            {
                ReservationId = r.Id, 
                FilmTitle = r.Session.FilmTitle,
                StartTime = r.Session.StartTime,
                XCoordinate = r.Seat.Xcoordinate,  
                YCoordinate = r.Seat.Ycoordinate

            }).ToListAsync();

        return Ok(reservations);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ReservationDto reservation)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var newReservation = new Reservation
            {
                SeatId = reservation.SeatId, 
                SessionId = reservation.SessionId, 
                UserId = reservation.UserId     
            };

            _context.Reservations.Add(newReservation); 
            await _context.SaveChangesAsync();
            return Ok();
        }

        catch (DbUpdateException ex)
        {
            if (ex.InnerException is Npgsql.PostgresException pgEx && pgEx.SqlState == "23505")
            {
                return Conflict("Sorry, this seat was just reserved"); 
            }
            return BadRequest(ex.Message);
        }
    }



    // GET:  Reservations/Delete/5
    // public async Task<IActionResult> Delete(int?  id, bool? concurrencyError)
    // {
    //     if (id == null)
    //     {
    //         return NotFound();
    //     }

    //     var reservation = await _context. Reservations
    //         .Include(r => r.Session)
    //         .Include(r => r.Seat)
    //         .FirstOrDefaultAsync(r => r.Id == id);

    //     if (reservation == null)
    //     {
    //         if (concurrencyError.GetValueOrDefault())
    //         {
    //             return RedirectToAction(nameof(Index));
    //         }
    //         return NotFound();
    //     }

    
    //     var xmin = _context.Entry(reservation).Property<uint>("xmin").CurrentValue;
    //     ViewData["RowVersion"] = xmin;

    //     if (concurrencyError.GetValueOrDefault())
    //     {
    //         ViewData["ConcurrencyErrorMessage"] = "The record you tried to delete was modified by another user. ";
    //     }

    //     return View(reservation);
    // }

    // // POST: Reservations/Delete/5
    // [HttpPost, ActionName("Delete")]
    // [ValidateAntiForgeryToken]
    // public async Task<IActionResult> DeleteConfirmed(int id, uint rowVersion)
    // {
    //     var reservation = await _context.Reservations.FindAsync(id);

    //     if (reservation == null)
    //     {
    //         return RedirectToAction(nameof(Index));
    //     }

    //     _context.Entry(reservation).Property<uint>("xmin").OriginalValue = rowVersion;

    //     try
    //     {
    //         _context. Reservations.Remove(reservation);
    //         await _context.SaveChangesAsync();
    //         return RedirectToAction(nameof(Index));
    //     }
    //     catch (DbUpdateConcurrencyException)
    //     {
    //         return RedirectToAction(nameof(Delete), new
    //         {
    //             id = id,
    //             concurrencyError = true
    //         });
    //     }
    // }
}