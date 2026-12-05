using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Enrollments;
public class CreateModel(SchoolContext context) : PageModel { [BindProperty] public Enrollment Item { get; set; } = new(); public async Task<IActionResult> OnGetAsync() { ViewData["CourseID"] = new SelectList(await context.Courses.AsNoTracking().OrderBy(c => c.Title).ToListAsync(), "CourseID", "Title"); ViewData["StudentID"] = new SelectList(await context.Students.AsNoTracking().OrderBy(s => s.LastName).ThenBy(s => s.FirstName).Select(s => new { s.StudentID, FullName = s.FirstName + " " + s.LastName }).ToListAsync(), "StudentID", "FullName"); return Page(); } public async Task<IActionResult> OnPostAsync() { if (!ModelState.IsValid) { ViewData["CourseID"] = new SelectList(await context.Courses.AsNoTracking().OrderBy(c => c.Title).ToListAsync(), "CourseID", "Title"); ViewData["StudentID"] = new SelectList(await context.Students.AsNoTracking().OrderBy(s => s.LastName).ThenBy(s => s.FirstName).Select(s => new { s.StudentID, FullName = s.FirstName + " " + s.LastName }).ToListAsync(), "StudentID", "FullName"); return Page(); } context.Enrollments.Add(Item); await context.SaveChangesAsync(); return RedirectToPage("Index"); } }
