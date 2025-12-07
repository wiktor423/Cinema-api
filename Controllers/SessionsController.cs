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


namespace CinemaApp.Controllers
{
    public class SessionsController : Controller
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

            return View(await sessions.ToListAsync());
        }


        // GET: Sessions/Details/5
        public async Task<IActionResult> Details(int? id, int cinemaId)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.Auditorium)
                .ThenInclude(a => a.Cinema)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (session == null)
            {
                return NotFound();
            }

            ViewBag.CinemaId = cinemaId;
            return View(session);
        }

        // GET: Sessions/Create

        [Authorize(Roles = "Admin")]    
        public IActionResult Create(int? cinemaId)
        {
            if (cinemaId.HasValue)
            {
                var auditorium = _context.Auditoriums.FirstOrDefault(a => a.CinemaId == cinemaId.Value);
                var now = DateTime.Now;
                now = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);


                if (auditorium == null)
                {
                    return NotFound("No auditorium found for this cinema.");
                }

                var session = new Session
                {
                    AuditoriumId = auditorium.Id,
                    StartTime = now, 
                    Auditorium = auditorium
                };

                ViewBag.CinemaName = auditorium.Cinema?.Name;
                ViewBag.AuditoriumName = auditorium.Name;

                return View(session);
            }

            var emptySession = new Session();
            ViewData["AuditoriumId"] = new SelectList(_context.Auditoriums, "Id", "Id");
            return View(emptySession);
        }

        // POST: Sessions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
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
                    return View(session);
                }
                
                session.StartTime = DateTime.SpecifyKind(session.StartTime, DateTimeKind.Utc);

                _context.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { cinemaId = cinemaId });
            }
            return View(session);
        }

        // GET: Sessions/Edit/5
        // public async Task<IActionResult> Edit(int? id)
        // {
        //     if (id == null)
        //     {
        //         return NotFound();
        //     }

        //     var session = await _context.Sessions.FindAsync(id);
        //     if (session == null)
        //     {
        //         return NotFound();
        //     }
        //     ViewData["AuditoriumId"] = new SelectList(_context.Auditoriums, "Id", "Id", session.AuditoriumId);
        //     return View(session);
        // }

        // // POST: Sessions/Edit/5
        // // To protect from overposting attacks, enable the specific properties you want to bind to.
        // // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public async Task<IActionResult> Edit(int id, [Bind("Id,FilmTitle,StartTime,AuditoriumId")] Session session)
        // {
        //     if (id != session.Id)
        //     {
        //         return NotFound();
        //     }

        //     if (ModelState.IsValid)
        //     {
        //         try
        //         {
        //             _context.Update(session);
        //             await _context.SaveChangesAsync();
        //         }
        //         catch (DbUpdateConcurrencyException)
        //         {
        //             if (!SessionExists(session.Id))
        //             {
        //                 return NotFound();
        //             }
        //             else
        //             {
        //                 throw;
        //             }
        //         }
        //         return RedirectToAction(nameof(Index));
        //     }
        //     ViewData["AuditoriumId"] = new SelectList(_context.Auditoriums, "Id", "Id", session.AuditoriumId);
        //     return View(session);
        // }

        // GET: Sessions/Delete/5
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.Auditorium)
                .ThenInclude(a => a.Cinema)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // POST: Sessions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, int cinemaId)
        {
            var session = await _context.Sessions.FindAsync(id);
            if (session != null)
            {
                _context.Sessions.Remove(session);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { cinemaId = cinemaId });
        }

        private bool SessionExists(int id)
        {
            return _context.Sessions.Any(e => e.Id == id);
        }
    }
}
