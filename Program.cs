using CrmDemo.Data;
using CrmDemo.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Connection string (override in Azure App Settings: Name=DefaultConnection)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Database=CrmDemo;Trusted_Connection=True;TrustServerCertificate=True;";
builder.Services.AddDbContext<CrmDbContext>(opt => opt.UseSqlServer(connectionString));

builder.Services.AddRazorPages(options =>
{
    //options.Conventions.AuthorizeFolder("/Users");
    //options.Conventions.AllowAnonymousToPage("/Account/Login");
});

//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//    .AddCookie(o =>
//    {
//        o.LoginPath = "/Account/Login";
//        o.LogoutPath = "/Account/Logout";
//        o.AccessDeniedPath = "/Account/Login";
//        o.ExpireTimeSpan = TimeSpan.FromHours(8);
//        o.SlidingExpiration = true;
//    });

builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

var app = builder.Build();

// Apply migrations & seed admin (simple demo)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CrmDbContext>();
    //db.Database.Migrate();
    
    if (!db.Users.Any())
    {
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var (hash, salt) = hasher.HashPassword("Admin123!");
        db.Users.Add(new AppUser
        {
            Username = "admin",
            PasswordHash = hash,
            PasswordSalt = salt,
            Name = "System",
            Surname = "Administrator",
            YearOfBirth = 1980,
            City = "Seattle",
            Country = "USA",
            Gender = "Other",
            PhoneNumber = "000-000-0000",
            Email = "admin@example.com",
            Address = "Head Office"
        });
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();

