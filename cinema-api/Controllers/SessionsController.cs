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


        [HttpGet]
        public async Task<IActionResult> Index(int? cinemaId)
        {
            var sessions = _context.Sessions.AsQueryable();

            if (cinemaId.HasValue)
            {
                sessions = sessions.Where(s => s.Auditorium.CinemaId == cinemaId.Value);
            }

            var result = await sessions
                .Select(s => new SessionDto
                {
                    Id = s.Id,
                    FilmTitle = s.FilmTitle,
                    StartTime = s.StartTime,
                    AuditoriumId = s.AuditoriumId
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSession(int id)
        {
            var session = await _context.Sessions
                .Where(s => s.Id == id)
                .Select(s => new SessionDto
                {
                    Id = s.Id,
                    FilmTitle = s.FilmTitle,
                    StartTime = s.StartTime,
                    AuditoriumId = s.AuditoriumId
                })
                .FirstOrDefaultAsync();

            if (session == null)
                return NotFound();

            return Ok(session);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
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

            _context.Sessions.Add(session);
            _context.SaveChanges();

            var result = new SessionDto
            {
                Id = session.Id,
                AuditoriumId = auditorium.Id,
                FilmTitle = session.FilmTitle,
                StartTime = session.StartTime
            };

            return CreatedAtAction(nameof(GetSession), new { id = session.Id }, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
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
