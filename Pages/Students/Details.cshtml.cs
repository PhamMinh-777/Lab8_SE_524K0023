using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Students;
public class DetailsModel(SchoolContext context) : PageModel { public Student? Item { get; private set; } public async Task<IActionResult> OnGetAsync(int? id) { if (id == null) return NotFound(); Item = await context.Students.FirstOrDefaultAsync(x => x.StudentID == id); return Item == null ? NotFound() : Page(); } }
