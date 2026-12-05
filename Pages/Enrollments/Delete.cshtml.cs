using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Enrollments;
public class DeleteModel(SchoolContext context) : PageModel { [BindProperty] public Enrollment? Item { get; private set; } public async Task<IActionResult> OnGetAsync(int? id) { if (id == null) return NotFound(); Item = await context.Enrollments.FindAsync(id); return Item == null ? NotFound() : Page(); } public async Task<IActionResult> OnPostAsync(int? id) { if (id == null) return NotFound(); var item = await context.Enrollments.FindAsync(id); if (item != null) { context.Enrollments.Remove(item); await context.SaveChangesAsync(); } return RedirectToPage("Index"); } }
