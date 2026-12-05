using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Enrollments;
public class DetailsModel(SchoolContext context) : PageModel { public Enrollment? Item { get; private set; } public async Task<IActionResult> OnGetAsync(int? id) { if (id == null) return NotFound(); Item = await context.Enrollments.Include(x=>x.Course).Include(x=>x.Student).FirstOrDefaultAsync(x => x.EnrollmentID == id); return Item == null ? NotFound() : Page(); } }
