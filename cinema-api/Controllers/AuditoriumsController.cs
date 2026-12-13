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


namespace CinemaApp.Controllers; 

[ApiController] 
[Route("api/auditoriums")]
public class AuditoriumsController : ControllerBase
{
    private readonly CinemaContext _context; 
    public AuditoriumsController(CinemaContext context)
    {
        _context = context;
    }


    [HttpGet("{auditoriumId}/sessions/{sessionId}")]
    public async Task<IActionResult> SeatMap(int AuditoriumId, int SessionId)
    {
        var auditorium = await _context.Auditoriums
        .AsNoTracking()
        .FirstOrDefaultAsync(a => a.Id == AuditoriumId);

        if (auditorium == null)
            return NotFound("Auditorium not found");

        var seats = await _context.Seats 
            .Where(s => s.AuditoriumId == AuditoriumId) 
            .OrderBy(s => s.Xcoordinate) 
            .ThenBy(s => s.Ycoordinate) 
            .ToListAsync();

        var reservedSeats = _context.Reservations
            .Where(r => r.SessionId == SessionId) 
            .Select(r => r.SeatId) 
            .ToHashSet();

        var seatViews = seats.Select(s => new SeatView
        {
            Id = s.Id, 
            Xcoordinate = s.Xcoordinate, 
            Ycoordinate = s.Ycoordinate, 
            IsReserved = reservedSeats.Contains(s.Id)
        }).ToList();

        var response = new SeatMapResponse
        {
            SessionId = SessionId,
            AuditoriumId = auditorium.Id,
            AuditoriumName = auditorium.Name,
            RowNum = auditorium.RowNum,
            SeatsPerRow = auditorium.SeatsPerRow,
            Seats = seatViews
        };

        return Ok(response);
    }
}