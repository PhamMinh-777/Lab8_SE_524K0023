using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Courses;
public class DetailsModel(SchoolContext context) : PageModel { public Course? Item { get; private set; } public async Task<IActionResult> OnGetAsync(int? id) { if (id == null) return NotFound(); Item = await context.Courses.Include(x=>x.Department).FirstOrDefaultAsync(x => x.CourseID == id); return Item == null ? NotFound() : Page(); } }
