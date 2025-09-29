using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CrmDemo.Data;
using CrmDemo.Security;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CrmDemo.Pages.Users;

public class CreateModel : PageModel
{
    private readonly CrmDbContext _db;
    private readonly IPasswordHasher _hasher;
    public CreateModel(CrmDbContext db, IPasswordHasher hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    [BindProperty]
    public CreateInput Input { get; set; } = new();

    public class CreateInput
    {
        [Required] public string Username { get; set; } = string.Empty;
        [Required, DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
        [Required] public string Name { get; set; } = string.Empty;
        [Required] public string Surname { get; set; } = string.Empty;
        [Range(1900, 2100)] public int YearOfBirth { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        [EmailAddress] public string? Email { get; set; }
        public string? Address { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (_db.Users.Any(u => u.Username == Input.Username))
        {
            ModelState.AddModelError("Input.Username", "Username already exists.");
            return Page();
        }

        var (hash, salt) = _hasher.HashPassword(Input.Password);
        var user = new AppUser
        {
            Username = Input.Username,
            PasswordHash = hash,
            PasswordSalt = salt,
            Name = Input.Name,
            Surname = Input.Surname,
            YearOfBirth = Input.YearOfBirth,
            City = Input.City,
            Country = Input.Country,
            Gender = Input.Gender,
            PhoneNumber = Input.PhoneNumber,
            Email = Input.Email,
            Address = Input.Address
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return RedirectToPage("/index");
    }
}
