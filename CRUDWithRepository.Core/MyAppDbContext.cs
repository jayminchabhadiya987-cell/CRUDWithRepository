using CRUDWithRepository.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CRUDWithRepository.Core.Entities;
using CRUDWithRepository.Core.Models;

namespace CRUDWithRepository.Core.Entities
{
    public class MyAppDbContext : DbContext
    {
        public MyAppDbContext(DbContextOptions<MyAppDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
        public DbSet<Department> Departments { get; set; }
    }
}
