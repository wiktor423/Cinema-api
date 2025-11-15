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

public class AuditoriumsController : Controller
{
    private readonly CinemaContext _context; 
    public AuditoriumsController(CinemaContext context)
    {
        _context = context;
    }

    public IActionResult SeatMap(int AuditoriumId, int SessionId)
    {
        var seats = _context.Seats 
            .Where(s => s.AuditoriumId == AuditoriumId) 
            .Where(s => s.Reservations.Any(r => r.SessionId == SessionId)) 
            .OrderBy(s => s.Xcoordinate) 
            .ThenBy(s => s.Ycoodinate) 
            .ToList();

        return View(seats);
    }
}