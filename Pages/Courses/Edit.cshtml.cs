using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Courses;
public class EditModel(SchoolContext context) : PageModel { [BindProperty] public Course Item { get; set; } = new(); public async Task<IActionResult> OnGetAsync(int? id) { if (id == null) return NotFound(); var item = await context.Courses.FindAsync(id); if (item == null) return NotFound(); Item = item; ViewData["DepartmentID"] = new SelectList(await context.Departments.AsNoTracking().Select(d => new { d.DepartmentID, DisplayText = d.DepartmentID + " - " + d.DepartmentName }).ToListAsync(), "DepartmentID", "DisplayText"); return Page(); } public async Task<IActionResult> OnPostAsync() { if (!ModelState.IsValid) { ViewData["DepartmentID"] = new SelectList(await context.Departments.AsNoTracking().Select(d => new { d.DepartmentID, DisplayText = d.DepartmentID + " - " + d.DepartmentName }).ToListAsync(), "DepartmentID", "DisplayText"); return Page(); } context.Attach(Item).State = EntityState.Modified; try { await context.SaveChangesAsync(); } catch (DbUpdateConcurrencyException) { if (!await context.Courses.AnyAsync(x => x.CourseID == Item.CourseID)) return NotFound(); throw; } return RedirectToPage("Index"); } }
