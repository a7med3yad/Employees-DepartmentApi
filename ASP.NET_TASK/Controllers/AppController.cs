using ASP.NET_TASK.Data;
using ASP.NET_TASK.Dtos;
using ASP.NET_TASK.Dtos.DepartmentDtos;
using ASP.NET_TASK.Dtos.EmployeeDtos;
using ASP.NET_TASK.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_TASK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AppController : ControllerBase
    {
        private readonly AppDBContext _db;
        public AppController(AppDBContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await _db.Departments.ToListAsync();
            var result = departments.Select(d => new DepartmentDto
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name,
                Description = d.Description,
                ManagerName = d.ManagerName
            }).ToHashSet();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartment(int id)
        {
            if (id == 0) return BadRequest();
            var department = await _db.Departments.FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (department == null) return NotFound();

            var result = new DepartmentDto {
                DepartmentId = department.DepartmentId,
                Name = department.Name,
                Description = department.Description,
                ManagerName = department.ManagerName
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddDepartment([FromBody] DepartmentDto DeptDto)
        {
            var department = new Department
            {
                Name = DeptDto.Name,
                Description = DeptDto.Description,
                ManagerName = DeptDto.ManagerName
            };
            _db.Departments.Add(department);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetDepartment), new { id = department.DepartmentId }, department);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int id,[FromBody] DepartmentDto deptDto)
        {
            if(id == 0) return BadRequest();

            var department = await _db.Departments.FirstOrDefaultAsync(d => d.DepartmentId == id);

            if(department == null) return NotFound();

            department.Name = deptDto.Name;
            department.Description = deptDto.Description; 
            department.ManagerName = deptDto.ManagerName;
            
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            if (id == 0) return BadRequest();

            var department = await _db.Departments.FirstOrDefaultAsync(d=> d.DepartmentId == id);
            if (department == null) return NotFound();

            _db.Departments.Remove(department);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("DepartmentEmployees")]
        public async Task<IActionResult> GetDepartmentEmployees()
        {
            var departments = await _db.Departments
                                       .Include(d => d.Employees)
                                       .ToListAsync();

            var result = departments.Select(d => new DepartmentDto4
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name,
                Employees = d.Employees.Select(e => new EmployeeDto1
                {
                    EmployeeId = e.EmployeeId,
                    Name = e.Name,
                    Position = e.Position
                }).ToList()
            }).ToList();

            return Ok(result);
        }

        [HttpGet("Employees")]
        public async Task<IActionResult> GetAllEmployees()
        {
            var Employees = await _db.Employees.ToListAsync();

            var result = Employees.Select(e => new EmployeeDto
            {
                EmployeeId=e.EmployeeId,
                Name = e.Name,
                Position=e.Position
            });

            return Ok(result);
        }


        [HttpGet("Employee/{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var Employee = await _db.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id);
            if(Employee == null) return NotFound();
            var result = new EmployeeDto5
            {
                EmployeeId = Employee.EmployeeId,
                Name = Employee.Name,
                Position = Employee.Position,
                DepartmentId = Employee.DepartmentId,
                DepartmentName = Employee.Department.Name
            };
            return Ok(Employee);
        }

        [HttpGet("Department/{id}/Employees")]
        public async Task<IActionResult> GetEmployeesByDepartment(int id)
        {
            var employees = await _db.Employees
                                     .Where(e => e.DepartmentId == id)
                                     .ToListAsync();
            return Ok(employees);
        }

        [HttpPost("Employee")]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Position = dto.Position,
                DepartmentId = dto.DepartmentId
            };
            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.EmployeeId }, employee);
        }

        [HttpPut("Employee/{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeDto dto)
        {
            var employee = await _db.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            employee.Name = dto.Name;
            employee.Position = dto.Position;
            employee.DepartmentId = dto.DepartmentId;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("Employee/{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _db.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            _db.Employees.Remove(employee);
            await _db.SaveChangesAsync();
            return NoContent();
        }


        [HttpGet("EmployeesPaged")]
        public async Task<IActionResult> GetEmployeesPaged([FromQuery] int page = 1 ,[FromQuery] int pageSize = 10)
        {
            var totalCount = await _db.Employees.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            var employees = await _db.Employees.Skip((page-1)*pageSize).Take(pageSize).Select(e=>new EmployeeDto1
            {
                EmployeeId = e.EmployeeId,
                Name = e.Name,
                Position = e.Position
            }).ToListAsync();

            var response = new
            {
                Page = page,
                PageSize = pageSize,
                TotalPages = totalPages,
                TotalCount = totalCount,
                Data = employees
            };
            return Ok(response);
        }



    }
}
