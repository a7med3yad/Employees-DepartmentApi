using System;
using System.Collections.Generic;
using ASP.NET_TASK.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_TASK.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext()
        {
            
        }
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

    }
}
