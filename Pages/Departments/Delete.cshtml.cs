using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolAppCoreRazor.Models;
namespace SchoolAppCoreRazor.Pages.Departments;
public class DeleteModel(SchoolContext context) : PageModel
{
    public Department Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await context.Departments.FindAsync(id);
        if (item == null) return NotFound();

        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var item = await context.Departments.FindAsync(id);
        if (item == null) return RedirectToPage("Index");

        context.Departments.Remove(item);
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (await context.Departments.AnyAsync(x => x.DepartmentID == id)) throw;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            Item = item;
            ModelState.AddModelError(string.Empty, "Move or delete the courses in this department before deleting it.");
            return Page();
        }

        return RedirectToPage("Index");
    }
}
