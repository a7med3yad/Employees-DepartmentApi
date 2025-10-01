using System.ComponentModel.DataAnnotations;

namespace ASP.NET_TASK.Dtos.DepartmentDtos
{
    public class DepartmentDto
    {
        public int DepartmentId { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public string ManagerName { get; set; }

    }
}
