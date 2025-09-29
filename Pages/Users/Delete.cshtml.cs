using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CrmDemo.Data;
using Microsoft.EntityFrameworkCore;

namespace CrmDemo.Pages.Users;

public class DeleteModel : PageModel
{
    private readonly CrmDbContext _db;
    public DeleteModel(CrmDbContext db) => _db = db;
    public AppUser? UserToDelete { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        UserToDelete = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (UserToDelete == null) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return RedirectToPage("/Index");
    }
}