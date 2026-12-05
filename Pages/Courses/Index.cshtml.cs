using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Courses;
public class IndexModel(SchoolContext context) : PageModel { public IList<Course> Items { get; private set; } = new List<Course>(); public async Task OnGetAsync() => Items = await context.Courses.Include(x => x.Department).AsNoTracking().ToListAsync(); }
