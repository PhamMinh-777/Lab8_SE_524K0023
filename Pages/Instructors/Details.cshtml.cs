using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Instructors;
public class DetailsModel(SchoolContext context) : PageModel { public Instructor? Item { get; private set; } public async Task<IActionResult> OnGetAsync(int? id) { if (id == null) return NotFound(); Item = await context.Instructors.FirstOrDefaultAsync(x => x.InstructorID == id); return Item == null ? NotFound() : Page(); } }
