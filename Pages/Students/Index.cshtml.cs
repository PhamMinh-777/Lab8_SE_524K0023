using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Students;
public class IndexModel(SchoolContext context) : PageModel { public IList<Student> Items { get; private set; } = new List<Student>(); public async Task OnGetAsync() => Items = await context.Students.AsNoTracking().ToListAsync(); }
