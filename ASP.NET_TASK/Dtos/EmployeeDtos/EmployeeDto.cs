using ASP.NET_TASK.Models;

namespace ASP.NET_TASK.Dtos.EmployeeDtos
{
    public class EmployeeDto
    {
        public int EmployeeId { get; set; }

        public string Name { get; set; }

        public string Position { get; set; }

        public int DepartmentId { get; set; }   

    }
}
