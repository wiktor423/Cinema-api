using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity; 
using CinemaApp.Data; 
using CinemaApp.Models; 
using CinemaApp.Controllers; 
using Microsoft.Extensions.DependencyInjection;


var builder = WebApplication.CreateBuilder(args);

var allowOrigins = "AllowReact";

builder.Services.AddCors(options =>
{
    options.AddPolicy(allowOrigins, policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials());
});

builder.Services.AddDbContext<CinemaContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CinemaContext")));

builder.Services.AddDefaultIdentity<User>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<CinemaContext>();

builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

    string[] roles = { "Admin", "User" };

    foreach (var role in roles)
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));

    var adminEmail = "admin@cinema.com";
    var adminPassword = "Cinema123!";

    var admin = await userManager.FindByEmailAsync(adminEmail);
    if (admin == null)
    {
        admin = new User
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Wiktor",
            LastName = "Klepacz"
        };

        if ((await userManager.CreateAsync(admin, adminPassword)).Succeeded)
            await userManager.AddToRoleAsync(admin, "Admin");
    }

    SeedData.Initialize(scope.ServiceProvider);
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseCors(allowOrigins);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();