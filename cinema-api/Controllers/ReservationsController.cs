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
    public IActionResult GetReservationPreview(int seatId, int sessionId)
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
    [Authorize]
    public async Task<IActionResult> Create([FromBody] ReservationDto reservation)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = _userManager.GetUserId(User);
        if (userId == null) return Unauthorized();

        try
        {
            var newReservation = new Reservation
            {
                SeatId = reservation.SeatId, 
                SessionId = reservation.SessionId, 
                UserId = userId
            };

            _context.Reservations.Add(newReservation); 
            await _context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status201Created, new { id = newReservation.Id });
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

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> CancelReservation(int id)
    {
        var userId = _userManager.GetUserId(User);
        
        if (userId == null) return Unauthorized();

        var reservation = await _context.Reservations
            .Include(r => r.Session) 
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation == null)
        {
            return NotFound("Reservation not found.");
        }

        //Additional safety check 
        if (reservation.UserId != userId)
        {
            return Forbid();
        }

        if (reservation.Session.StartTime <= DateTime.UtcNow)
        {
            return BadRequest("Cannot cancel a reservation for a session that has already started.");
        }

        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}