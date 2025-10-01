using System.ComponentModel.DataAnnotations;

namespace ASP.NET_TASK.Dtos.DepartmentDtos
{
    public class DepartmentDto4
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public ICollection<EmployeeDto1> Employees { get; set; }
    }
}
