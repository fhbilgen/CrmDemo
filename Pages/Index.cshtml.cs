using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CrmDemo.Data;

namespace CrmDemo.Pages.Users;

public class IndexModel : PageModel
{
    private readonly CrmDbContext _db;
    public IndexModel(CrmDbContext db) => _db = db;

    public IList<AppUser> Users { get; set; } = new List<AppUser>();

    public async Task OnGetAsync()
    {
        Users = await _db.Users
            .OrderBy(u => u.Username)
            .AsNoTracking()
            .ToListAsync();
    }
}