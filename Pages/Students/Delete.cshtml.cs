using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Students;
public class DeleteModel(SchoolContext context) : PageModel
{
    public Student Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await context.Students.FindAsync(id);
        if (item == null) return NotFound();

        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var item = await context.Students.FindAsync(id);
        if (item == null) return RedirectToPage("Index");

        context.Students.Remove(item);
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (await context.Students.AnyAsync(x => x.StudentID == id)) throw;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            Item = item;
            ModelState.AddModelError(string.Empty, "Remove this student's enrollments before deleting the student.");
            return Page();
        }

        return RedirectToPage("Index");
    }
}
