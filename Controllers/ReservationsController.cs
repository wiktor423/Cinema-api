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
    public IActionResult Create(Reservation reservation)
    {
        if(!ModelState.IsValid) return View("Confirm", reservation); 

        _context.Reservations.Add(reservation); 
        _context.SaveChanges();

        return RedirectToAction("Success");
    }

    public IActionResult Success()
    {
        return View();
    }
}