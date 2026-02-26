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
    public class ProductRepository : IProductRepository
    {
       private readonly MyAppDbContext _context;

        public ProductRepository(MyAppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllByKeyword(string keyword)
        {
            return await _context.Products.Where(p => p.ProductName.ToLower().Contains(keyword.ToLower())).ToListAsync();
        }
        public async Task<IEnumerable<Product>> GetAll()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product> GetById(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task Add(Product model)
        {
            await _context.Products.AddAsync(model);
           
        }

        public async Task Update(Product model)
        {
            _context.Products.Update(model);
            await Task.CompletedTask;
            
        }

        public async Task Delete(int id)
        {
            var p = await _context.Products.FindAsync(id);
            if (p != null) { _context.Products.Remove(p); }
            await Task.CompletedTask;
            
        }
    }
}


