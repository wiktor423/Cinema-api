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

namespace CinemaApp.Controllers;
public class CinemaController : Controller
{
    private readonly CinemaContext _context;
    public CinemaController(CinemaContext context)
        {
            _context = context;
        }
    public async Task<IActionResult> Index()
    {
        var cinemaContext = _context.Cinemas.Include(c => c.Auditorium);
        return View(await cinemaContext.ToListAsync());
    }
}