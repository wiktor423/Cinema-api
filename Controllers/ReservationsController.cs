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


namespace CinemaApp.Controllers; 

public class ReservationsController : Controller
{
    private readonly CinemaContext _context; 
    private readonly UserManager<User> _userManager;

    public ReservationsController(CinemaContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IActionResult Index()
    {   
        var userId = _userManager.GetUserId(User);

        var reservations = _context.Reservations 
            .Include(r => r.Session) 
            .Include(r => r.Seat) 
            .Include(r => r.Session.Auditorium.Cinema)
            .Where(r => r.UserId == userId) 
            .ToList();

        return View(reservations);
    }

    public IActionResult SelectSeat()
    {
        return View();
    }   
    public IActionResult Create(int seat_Id, int session_Id)
    {   
        var session = _context.Sessions.FirstOrDefault(s => s.Id == session_Id);
        var seat = _context.Seats.FirstOrDefault(s => s.Id == seat_Id); 

        if(session == null || seat == null)
        {
            return NotFound();
        }

        var user_Id = _userManager.GetUserId(User);
        var user = _context.Users.FirstOrDefault(u => u.Id == user_Id);

        var viewModel = new Reservation
        {
            SessionId = session_Id,
            UserId = user_Id,
            SeatId = seat_Id,
            Session = session,
            Seat = seat, 
            User = user
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Reservation reservation)
    {
        if(!ModelState.IsValid) return View("Confirm", reservation);

        try
        {
            _context.Reservations.Add(reservation); 
            await _context.SaveChangesAsync();
            return RedirectToAction("Success");
        }

        catch (DbUpdateException ex)
        {
            if(ex.InnerException is Npgsql.PostgresException pgEx && pgEx.SqlState == "23505")
            ModelState.AddModelError("", "Sorry, this seat was just reserved");

            return View("ConcurrencyError", reservation);
        }
    }



    // GET:  Reservations/Delete/5
    public async Task<IActionResult> Delete(int?  id, bool? concurrencyError)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reservation = await _context. Reservations
            .Include(r => r.Session)
            .Include(r => r.Seat)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation == null)
        {
            if (concurrencyError.GetValueOrDefault())
            {
                return RedirectToAction(nameof(Index));
            }
            return NotFound();
        }

    
        var xmin = _context.Entry(reservation).Property<uint>("xmin").CurrentValue;
        ViewData["RowVersion"] = xmin;

        if (concurrencyError.GetValueOrDefault())
        {
            ViewData["ConcurrencyErrorMessage"] = "The record you tried to delete was modified by another user. ";
        }

        return View(reservation);
    }

    // POST: Reservations/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, uint rowVersion)
    {
        var reservation = await _context.Reservations.FindAsync(id);

        if (reservation == null)
        {
            return RedirectToAction(nameof(Index));
        }

        _context.Entry(reservation).Property<uint>("xmin").OriginalValue = rowVersion;

        try
        {
            _context. Reservations.Remove(reservation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            return RedirectToAction(nameof(Delete), new
            {
                id = id,
                concurrencyError = true
            });
        }
    }



    public IActionResult Success()
    {
        return View();
    }
}