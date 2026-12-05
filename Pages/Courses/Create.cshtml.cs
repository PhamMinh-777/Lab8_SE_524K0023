using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Courses;
public class CreateModel(SchoolContext context) : PageModel { [BindProperty] public Course Item { get; set; } = new(); public async Task<IActionResult> OnGetAsync() { ViewData["DepartmentID"] = new SelectList(await context.Departments.AsNoTracking().Select(d => new { d.DepartmentID, DisplayText = d.DepartmentID + " - " + d.DepartmentName }).ToListAsync(), "DepartmentID", "DisplayText"); return Page(); } public async Task<IActionResult> OnPostAsync() { if (!ModelState.IsValid) { ViewData["DepartmentID"] = new SelectList(await context.Departments.AsNoTracking().Select(d => new { d.DepartmentID, DisplayText = d.DepartmentID + " - " + d.DepartmentName }).ToListAsync(), "DepartmentID", "DisplayText"); return Page(); } context.Courses.Add(Item); await context.SaveChangesAsync(); return RedirectToPage("Index"); } }
