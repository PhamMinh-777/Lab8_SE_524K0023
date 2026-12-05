using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Instructors;
public class DeleteModel(SchoolContext context) : PageModel { [BindProperty] public Instructor? Item { get; private set; } public async Task<IActionResult> OnGetAsync(int? id) { if (id == null) return NotFound(); Item = await context.Instructors.FindAsync(id); return Item == null ? NotFound() : Page(); } public async Task<IActionResult> OnPostAsync(int? id) { if (id == null) return NotFound(); var item = await context.Instructors.FindAsync(id); if (item != null) { context.Instructors.Remove(item); await context.SaveChangesAsync(); } return RedirectToPage("Index"); } }
