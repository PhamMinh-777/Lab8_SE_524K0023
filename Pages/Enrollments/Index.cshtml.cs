using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Enrollments;
public class IndexModel(SchoolContext context) : PageModel { public IList<Enrollment> Items { get; private set; } = new List<Enrollment>(); public async Task OnGetAsync() => Items = await context.Enrollments.Include(x => x.Course).Include(x => x.Student).AsNoTracking().ToListAsync(); }
