using Microsoft.EntityFrameworkCore;
//using MvcMovie.Data;
//using MvcMovie.Models;
using Microsoft.AspNetCore.Identity;
using CinemaApp.Data;
using CinemaApp.Models;
using CinemaApp.Controllers;
using Microsoft.Extensions.DependencyInjection;

//namespace CinemaApp;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CinemaContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CinemaContext")));

//Adds Identity roles 
builder.Services.AddDefaultIdentity<User>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()  
    .AddEntityFrameworkStores<CinemaContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();
//System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
//System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = System.Globalization.CultureInfo.InvariantCulture;

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

    string[] roleNames = { "Admin", "User"};

    foreach (var roleName in roleNames)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    string adminEmail = "admin@cinema.com";
    string adminPassword = "Cinema123!";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if(adminUser == null)
    {
        adminUser = new User {UserName = adminEmail, Email = adminEmail, FirstName = "Wiktor", LastName = "Klepacz"};
        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    SeedData.Initialize(services);
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); 
app.UseAuthorization();

app.MapStaticAssets();

// READ ABOUT THAT: 
// app.MapGet("/", context =>
// {
//     context.Response.Redirect("/Identity/Account/Login");
//     return Task.CompletedTask;
// });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();
