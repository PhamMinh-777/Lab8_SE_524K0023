using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Students;
public class EditModel(SchoolContext context) : PageModel { [BindProperty] public Student Item { get; set; } = new(); public async Task<IActionResult> OnGetAsync(int? id) { if (id == null) return NotFound(); var item = await context.Students.FindAsync(id); if (item == null) return NotFound(); Item = item;  return Page(); } public async Task<IActionResult> OnPostAsync() { if (!ModelState.IsValid) {  return Page(); } context.Attach(Item).State = EntityState.Modified; try { await context.SaveChangesAsync(); } catch (DbUpdateConcurrencyException) { if (!await context.Students.AnyAsync(x => x.StudentID == Item.StudentID)) return NotFound(); throw; } return RedirectToPage("Index"); } }
