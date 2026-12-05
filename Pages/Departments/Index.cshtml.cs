using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Departments;
public class IndexModel(SchoolContext context) : PageModel { public IList<Department> Items { get; private set; } = new List<Department>(); public async Task OnGetAsync() => Items = await context.Departments.AsNoTracking().ToListAsync(); }
