using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CrmDemo.Data;
using CrmDemo.Security;
using System.ComponentModel.DataAnnotations;

namespace CrmDemo.Pages.Users;

public class EditModel : PageModel
{
    private readonly CrmDbContext _db;
    private readonly IPasswordHasher _hasher;
    public EditModel(CrmDbContext db, IPasswordHasher hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    [BindProperty] public EditInput Input { get; set; } = new();
    public int UserId { get; set; }

    public class EditInput
    {
        public int Id { get; set; }
        [Required] public string Username { get; set; } = string.Empty;
        public string? NewPassword { get; set; }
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

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        Input = new EditInput
        {
            Id = user.Id,
            Username = user.Username,
            Name = user.Name,
            Surname = user.Surname,
            YearOfBirth = user.YearOfBirth,
            City = user.City,
            Country = user.Country,
            Gender = user.Gender,
            PhoneNumber = user.PhoneNumber,
            Email = user.Email,
            Address = user.Address
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == Input.Id);
        if (user == null) return NotFound();

        if (user.Username != Input.Username && await _db.Users.AnyAsync(u => u.Username == Input.Username))
        {
            ModelState.AddModelError("Input.Username", "Username already taken.");
            return Page();
        }

        user.Username = Input.Username;
        user.Name = Input.Name;
        user.Surname = Input.Surname;
        user.YearOfBirth = Input.YearOfBirth;
        user.City = Input.City;
        user.Country = Input.Country;
        user.Gender = Input.Gender;
        user.PhoneNumber = Input.PhoneNumber;
        user.Email = Input.Email;
        user.Address = Input.Address;

        if (!string.IsNullOrWhiteSpace(Input.NewPassword))
        {
            var (hash, salt) = _hasher.HashPassword(Input.NewPassword);
            user.PasswordHash = hash;
            user.PasswordSalt = salt;
        }

        await _db.SaveChangesAsync();
        return RedirectToPage("/Index");
    }
}
