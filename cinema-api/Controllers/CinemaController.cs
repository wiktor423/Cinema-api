using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CinemaApp.Data;
using CinemaApp.Models;
using SQLitePCL;
using System.Data.Common;
using System.Reflection.Metadata.Ecma335;
using System.Security.Principal;
using System.IO.Pipes;

namespace CinemaApp.Controllers;

[ApiController] 
[Route("api/cinemas")]
public class CinemaController : ControllerBase
{
    private readonly CinemaContext _context;
    public CinemaController(CinemaContext context)
        {
            _context = context;
        }

    [HttpGet("getcinemas")]
    public async Task<IActionResult> GetCinemas()
    {
        var cinemas = await _context.Cinemas
            .Select(c => new CinemaDto
            {
                Id = c.Id,
                Name = c.Name,
                SeatsNum = c.SeatsNum,
                Auditorium = c.Auditorium == null
                    ? null
                    : new AuditoriumDto
                    {
                        Id = c.Auditorium.Id,
                        Name = c.Auditorium.Name
                    }
            })
            .ToListAsync();

        return Ok(cinemas);
    }
    
    [HttpGet("{cinemaId}/sessions")]
    public async Task<IActionResult> GetSessionsForCinema(int cinemaId)
    {
        var sessions = await _context.Sessions
            .Where(s => s.Auditorium.CinemaId == cinemaId)
            .Select(s => new SessionDto
            {
                Id = s.Id,
                FilmTitle = s.FilmTitle,
                StartTime = s.StartTime,
                AuditoriumId = s.AuditoriumId 
            })
            .ToListAsync();

        return Ok(sessions);
    }

}