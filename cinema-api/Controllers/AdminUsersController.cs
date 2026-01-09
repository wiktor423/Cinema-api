using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaApp.Data;
using CinemaApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Data.Common;
using System.Data;
using System.Security.Cryptography.X509Certificates;

namespace CinemaApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : ControllerBase 
    {
        private readonly CinemaContext _context;
        private readonly UserManager<User> _userManager;

        public AdminUsersController(CinemaContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet("getusers")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users.Select(u => new UserDto
            {
                Id = u.Id,
                FirstName = u.FirstName, 
                LastName = u.LastName, 
                Email = u.Email, 
                ConcurrencyStamp = u.ConcurrencyStamp
            }).ToListAsync();

            return Ok(users);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserDetails(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            var model = new EditUserViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                ConcurrencyStamp = user.ConcurrencyStamp 
            };
            return Ok(model);
        }

    [HttpPut("{id}")]
    public async Task<IActionResult> EditUser(string id, [FromBody] EditUserViewModel model)
    {
        if (id != model.Id) return BadRequest("ID Mismatch");

        var existingUser = await _context.Users. FindAsync(model. Id);
        if (existingUser == null) return NotFound();

        // Set the original value for concurrency check
        _context.Entry(existingUser).Property(x => x.ConcurrencyStamp).OriginalValue = model.ConcurrencyStamp;

        // Update the properties
        existingUser.FirstName = model.FirstName;
        existingUser.LastName = model.LastName;
        existingUser. Email = model.Email;
        existingUser.PhoneNumber = model.PhoneNumber;
        
        // Generate a new concurrency stamp manually
        existingUser.ConcurrencyStamp = Guid.NewGuid().ToString();

        try
        {
            await _context.SaveChangesAsync(); // Use DbContext directly, not UserManager
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "Concurrent update of the user.  Please refresh." });
        }

        return Ok(new { message = "Update successful" });
    }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id, [FromQuery] string concurrencyStamp)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            if (user.ConcurrencyStamp != concurrencyStamp)
            {
                return Conflict(new { message = "The user state has changed. Refresh before deleting." });
            }

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return NoContent(); 
        }
    }
}