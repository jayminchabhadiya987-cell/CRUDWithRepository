using CRUDWithRepository.Core;
using CRUDWithRepository.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using CRUDWithRepository.Core.Models;
using CRUDWithRepository.Core.Entities;


namespace CRUDWithRepository.UI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDepartmentRepository _departmentRepository;

        public ProductController(IProductRepository repository, IUnitOfWork unitOfWork, IDepartmentRepository departmentRepository)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _departmentRepository = departmentRepository;
        }
        public async Task<IActionResult> Index()
        {
            var products = await _repository.GetAll();
            return View(products);
        }

        public IActionResult Create()
        {
            return View(new Product
            {
                ProductName = string.Empty,
                DepartmentId = 0,
               // DepartmentName = string.Empty,

            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                await _repository.Add(product);
                await _unitOfWork.SaveAsync();
                return RedirectToAction("Index");
            }
            return View(product);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _repository.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                await _repository.Update(product);
                await _unitOfWork.SaveAsync();
                return RedirectToAction("Index");
            }
            return View(product);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _repository.Delete(id);
            await _unitOfWork.SaveAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _repository.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        public async Task<IActionResult> SearchIndex(string searchString)
        {

            if (string.IsNullOrEmpty(searchString))
            {
                var products = await _repository.GetAll();
                return View("Index", products);
            }
            else
            {
                var products = await _repository.GetAllByKeyword(searchString);
                return View("Index", products);
            }
        }
    }
}