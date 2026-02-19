using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CRUDWithRepository.Core;
using System.Threading.Tasks;
using CRUDWithRepository.Core.Models;
namespace CRUDWithRepository.Infrastructure.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAll();
        Task<Department> GetById(int id);
        Task Add(Department model);
        Task Update(Department model);
        Task Delete(int id);
        Task<IEnumerable<Department>> GetAllByKeyword(string keyword);
    }
}
