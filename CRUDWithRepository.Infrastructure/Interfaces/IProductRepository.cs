using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CRUDWithRepository.Core;
using System.Threading.Tasks;
using CRUDWithRepository.Core.Models;
namespace CRUDWithRepository.Infrastructure.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAll();
        Task<Product> GetById(int id);
        Task Add(Product model);
        Task Update(Product model);
        Task Delete(int id);
        Task<IEnumerable<Product>> GetAllByKeyword(string keyword);
    }
}
