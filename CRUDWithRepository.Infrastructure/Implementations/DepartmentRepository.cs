using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CRUDWithRepository.Core;
using CRUDWithRepository.Core.Models;
using Microsoft.EntityFrameworkCore;
using CRUDWithRepository.Core.Entities;
using CRUDWithRepository.Infrastructure.Interfaces;
namespace CRUDWithRepository.Infrastructure.Implementations

{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly MyAppDbContext _context;
        public DepartmentRepository(MyAppDbContext context) => _context = context;

        public async Task<IEnumerable<Department>> GetAllByKeyword(string keyword)
        {
            return await _context.Departments.Where(d => d.DepartmentName.ToLower().Contains(keyword.ToLower())).ToListAsync();
        }
        public async Task<IEnumerable<Department>> GetAll()
        {
            return await _context.Departments.ToListAsync();
        }

        public async Task<Department> GetById(int id)
        {
            return await _context.Departments.FindAsync(id);
        }

        public async Task Add(Department model)
        {
            await _context.Departments.AddAsync(model);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Department model)
        {
            _context.Departments.Update(model);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var d = await _context.Departments.FindAsync(id);
            if (d != null) { _context.Departments.Remove(d); await _context.SaveChangesAsync(); }
        }
    }
}


