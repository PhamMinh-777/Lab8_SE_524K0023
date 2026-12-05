using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Courses;
public class DeleteModel(SchoolContext context) : PageModel
{
    public Course Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await context.Courses.FindAsync(id);
        if (item == null) return NotFound();

        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var item = await context.Courses.FindAsync(id);
        if (item == null) return RedirectToPage("Index");

        context.Courses.Remove(item);
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (await context.Courses.AnyAsync(x => x.CourseID == id)) throw;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            Item = item;
            ModelState.AddModelError(string.Empty, "Remove the enrollments for this course before deleting it.");
            return Page();
        }

        return RedirectToPage("Index");
    }
}
