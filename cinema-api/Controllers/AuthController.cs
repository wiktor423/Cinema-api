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
using System.Reflection.Metadata;

namespace CinemaApp.Controllers; 

[ApiController] 
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    
    public AuthController(UserManager<User> userManager, SignInManager<User> signInManager)
    {
        _userManager = userManager; 
        _signInManager = signInManager;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var user = new User
        {
            UserName = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName, 
            Email = dto.Email,
            PhoneNumber  = dto.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, dto.Password); 

        if(!result.Succeeded) 
            return BadRequest(result.Errors); 

        await _userManager.AddToRoleAsync(user, "User");

        return Ok();
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _signInManager.PasswordSignInAsync(
            dto.Email, 
            dto.Password, 
            isPersistent: true, 
            lockoutOnFailure: false
        );    

        if(!result.Succeeded) 
            return Unauthorized(new {message = "Invalid email or password"});

        return Ok(new {message = "Login successful "});
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync(); 
        return Ok(); 
    }


    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        if (!User.Identity.IsAuthenticated)
            return Ok(new { isAuthenticated = false, roles = Array.Empty<string>() });

        var currentUser = await _userManager.FindByNameAsync(User.Identity.Name);
        var roles = await _userManager.GetRolesAsync(currentUser);

        return Ok(new
        {
            isAuthenticated = true,
            userName = currentUser.UserName,
            roles
        });
    }

}