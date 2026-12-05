using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SchoolAppCoreRazor.Models;
public class Department { public int DepartmentID { get; set; } [Column("Name"), Required, StringLength(100)] public string DepartmentName { get; set; } = string.Empty; [Range(0, 1000000000)] public decimal Budget { get; set; } [DataType(DataType.Date)] public DateTime StartDate { get; set; } = DateTime.Today; public ICollection<Course> Courses { get; set; } = new List<Course>(); }