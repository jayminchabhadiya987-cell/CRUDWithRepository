using CRUDWithRepository.Core.Entities;
using CRUDWithRepository.Infrastructure.Interfaces;

namespace CRUDWithRepository.Infrastructure.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MyAppDbContext _context;

        public IProductRepository Products { get; }
        public IDepartmentRepository Departments { get; }

        public UnitOfWork(
            MyAppDbContext context,
            IProductRepository productRepository,
            IDepartmentRepository departmentRepository)
        {
            _context = context;
            Products = productRepository;
            Departments = departmentRepository;
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}