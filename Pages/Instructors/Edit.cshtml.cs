using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Instructors;
public class EditModel(SchoolContext context) : PageModel { [BindProperty] public Instructor Item { get; set; } = new(); public async Task<IActionResult> OnGetAsync(int? id) { if (id == null) return NotFound(); var item = await context.Instructors.FindAsync(id); if (item == null) return NotFound(); Item = item;  return Page(); } public async Task<IActionResult> OnPostAsync() { if (!ModelState.IsValid) {  return Page(); } context.Attach(Item).State = EntityState.Modified; try { await context.SaveChangesAsync(); } catch (DbUpdateConcurrencyException) { if (!await context.Instructors.AnyAsync(x => x.InstructorID == Item.InstructorID)) return NotFound(); throw; } return RedirectToPage("Index"); } }
