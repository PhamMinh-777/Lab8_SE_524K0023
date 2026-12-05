using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Instructors;
public class IndexModel(SchoolContext context) : PageModel { public IList<Instructor> Items { get; private set; } = new List<Instructor>(); public async Task OnGetAsync() => Items = await context.Instructors.AsNoTracking().ToListAsync(); }
