using System.ComponentModel.DataAnnotations;

namespace ASP.NET_TASK.Models
{
    
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } 

        [StringLength (255)]
        public string? Description { get; set; }

        [Required]
        [StringLength (100)]
        public string ManagerName { get; set; }

        public ICollection<Employee> Employees {  get; set; } = new HashSet<Employee>();
    }
}
