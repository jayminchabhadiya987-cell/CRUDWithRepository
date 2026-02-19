using CRUDWithRepository.Core;
using CRUDWithRepository.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using CRUDWithRepository.Core.Models;
using CRUDWithRepository.Core.Entities;


namespace CRUDWithRepository.UI.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository _repository;

        public DepartmentController(IDepartmentRepository repository)
        {
            _repository = repository;
        }
        public async Task<IActionResult> Index()
        {
            var departments = await _repository.GetAll();
            return View(departments);
        }

        public IActionResult Create()
        {
            return View(new Department
            {
                DepartmentName = string.Empty,
                DepartmentId = 0,

            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(Department department)
        {
            if (ModelState.IsValid)
            {
                await _repository.Add(department);
                return RedirectToAction("Index");
            }
            return View(department);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var department = await _repository.GetById(id);
            if (department == null) return NotFound();
            return View(department);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Department department)
        {
            if (ModelState.IsValid)
            {
                await _repository.Update(department);
                return RedirectToAction("Index");
            }
            return View(department);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _repository.Delete(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var department = await _repository.GetById(id);
            if (department == null) return NotFound();
            return View(department);
        }

        public async Task<IActionResult> SearchIndex(string searchString)
        {

            if (string.IsNullOrEmpty(searchString))
            {
                var departments = await _repository.GetAll();
                return View("Index", departments);
            }
            else
            {
                var departments = await _repository.GetAllByKeyword(searchString);
                return View("Index", departments);
            }
        }
    }
}