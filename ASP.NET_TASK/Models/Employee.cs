using ASP.NET_TASK.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
[Table("Employees")]
public class Employee
{
    [Key]
    public int EmployeeId { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    [StringLength(100)]
    public string Position { get; set; }  

    public int DepartmentId { get; set; }   // Foreign key

    public Department Department { get; set; }  // Navigation property
}
