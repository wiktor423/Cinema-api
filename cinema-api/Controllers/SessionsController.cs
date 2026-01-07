using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CinemaApp.Data;
using CinemaApp.Models;
using Microsoft.AspNetCore.Authorization;
using System.Data.Common;

namespace CinemaApp.Controllers
{
[ApiController] 
[Route("api/[controller]")]
    public class SessionsController : ControllerBase
    {
        private readonly CinemaContext _context;

        public SessionsController(CinemaContext context)
        {
            _context = context;
        }

        // GET: Sessions
      public async Task<IActionResult> Index(int? cinemaId)
        {
            var sessions = _context.Sessions
                .Include(s => s.Auditorium)
                .ThenInclude(a => a.Cinema)
                .AsQueryable();

            if (cinemaId.HasValue)
            {
                sessions = sessions.Where(s => s.Auditorium.CinemaId == cinemaId.Value);
            }

            return Ok(await sessions.ToListAsync());
        }


    [HttpPost("create")]
    public IActionResult Create(int cinemaId, SessionDto dto)
    {
        var auditorium = _context.Auditoriums.FirstOrDefault(a => a.CinemaId == cinemaId);
        if (auditorium == null)
            return NotFound("No auditorium found for this cinema.");

        var session = new Session
        {
            Auditorium = auditorium,
            AuditoriumId = auditorium.Id,
            FilmTitle = dto.FilmTitle,
            StartTime = dto.StartTime
        };

        var result = new SessionDto
        {
            Id = session.Id, 
            FilmTitle = session.FilmTitle, 
            StartTime = session.StartTime
        };

        _context.Sessions.Add(session);
        _context.SaveChanges();

        return Ok(result);
    }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FilmTitle,StartTime,AuditoriumId")] Session session, int cinemaId)
        {
            if (ModelState.IsValid)
            {
                var existingSessions = await _context.Sessions
                .Where(s => s.AuditoriumId == session.AuditoriumId)
                .ToListAsync();

                bool conflict = existingSessions.Any(s => Math.Abs((s.StartTime - session.StartTime).TotalHours) < 2);

                if (conflict)
                {
                    ModelState.AddModelError("StartTime", "This start time conflicts with another session in the same auditorium");
                    return Ok(session);
                }
                
                session.StartTime = DateTime.SpecifyKind(session.StartTime, DateTimeKind.Utc);

                _context.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { cinemaId = cinemaId });
            }
            return Ok(session);
        }

        
       [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var session = _context.Sessions.FirstOrDefault(s => s.Id == id);
            if (session == null)
                return NotFound();

            _context.Sessions.Remove(session);
            _context.SaveChanges();

            return NoContent(); 
        }
    }
}
