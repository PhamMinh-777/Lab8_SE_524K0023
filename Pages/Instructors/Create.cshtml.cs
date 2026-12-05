using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Instructors;
public class CreateModel(SchoolContext context) : PageModel { [BindProperty] public Instructor Item { get; set; } = new(); public async Task<IActionResult> OnGetAsync() {  return Page(); } public async Task<IActionResult> OnPostAsync() { if (!ModelState.IsValid) {  return Page(); } context.Instructors.Add(Item); await context.SaveChangesAsync(); return RedirectToPage("Index"); } }
