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
using Microsoft.AspNetCore.Identity;

namespace CinemaApp.Controllers
{
    
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : Controller
    {
        private readonly CinemaContext _context;
        private readonly UserManager<User> _userManager;

        public AdminUsersController(CinemaContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: AdminUsers
        public async Task<IActionResult> Index()
        {
            return View(await _context.Users.ToListAsync());
        }

        // GET: AdminUsers/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: AdminUsers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: AdminUsers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,Id,UserName,NormalizedUserName,Email,NormalizedEmail,EmailConfirmed,PasswordHash,SecurityStamp,ConcurrencyStamp,PhoneNumber,PhoneNumberConfirmed,TwoFactorEnabled,LockoutEnd,LockoutEnabled,AccessFailedCount")] User user)
        {
            if (ModelState.IsValid)
            {
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: AdminUsers/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var viewModel = new EditUserViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                ConcurrencyStamp = user.ConcurrencyStamp 
            };

            return View(viewModel);
        }

        // POST: AdminUsers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Edit(EditUserViewModel model)
{
    if (!ModelState. IsValid)
    {
        return View(model);
    }

    var existingUser = await _userManager.FindByIdAsync(model.Id);
    if (existingUser == null)
        return NotFound();

    if (existingUser.ConcurrencyStamp != model.ConcurrencyStamp)
    {
        return RedirectToAction("ConcurrencyError");
    }

    existingUser.FirstName = model.FirstName;
    existingUser.LastName = model.LastName;
    existingUser.Email = model. Email;
    existingUser.PhoneNumber = model.PhoneNumber;

    var result = await _userManager.UpdateAsync(existingUser);

    if (!result. Succeeded)
    {
        foreach (var error in result. Errors)
            ModelState.AddModelError("", error. Description);
        
        return View(model);
    }
    
    return RedirectToAction(nameof(Index));
}


// GET: AdminUsers/Delete/5
public async Task<IActionResult> Delete(string id)
{
    if (id == null)
    {
        return NotFound();
    }

    var user = await _context.Users
        .AsNoTracking()
        .FirstOrDefaultAsync(m => m.Id == id);

    if (user == null)
    {
        return NotFound();
    }

    return View(user);
}

// POST: AdminUsers/Delete/5
[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(string id, string concurrencyStamp)
{
    var user = await _context.Users. FindAsync(id);

    if (user == null)
    {
        return RedirectToAction(nameof(ConcurrencyDelete));
    }

    if (user.ConcurrencyStamp != concurrencyStamp)
    {
        return RedirectToAction(nameof(ConcurrencyDelete));
    }

    var result = await _userManager. DeleteAsync(user);

    if (!result.Succeeded)
    {
        if (result.Errors.Any(e => e.Code == "ConcurrencyFailure"))
        {
            return RedirectToAction(nameof(ConcurrencyDelete));
        }

        TempData["Error"] = string.Join(", ", result. Errors.Select(e => e.Description));
        return RedirectToAction(nameof(Index));
    }

    return RedirectToAction(nameof(Index));
}

        public IActionResult ConcurrencyError()
        {
            return View();
        }

        public IActionResult ConcurrencyDelete()
        {
            return View();
        }
        private bool UserExists(string id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}
