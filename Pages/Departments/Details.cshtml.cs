using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Departments;
public class DetailsModel(SchoolContext context) : PageModel { public Department? Item { get; private set; } public async Task<IActionResult> OnGetAsync(int? id) { if (id == null) return NotFound(); Item = await context.Departments.FirstOrDefaultAsync(x => x.DepartmentID == id); return Item == null ? NotFound() : Page(); } }
