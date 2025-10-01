using ASP.NET_TASK.Models;
using System.ComponentModel.DataAnnotations;

namespace ASP.NET_TASK.Dtos
{
    public class EmployeeDto1
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
    }
}
