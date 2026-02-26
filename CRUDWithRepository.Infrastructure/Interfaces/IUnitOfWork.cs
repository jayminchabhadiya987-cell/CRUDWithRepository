using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDWithRepository.Infrastructure.Interfaces
{
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }
        IDepartmentRepository Departments { get; }
        Task<int> SaveAsync();

    }
}
