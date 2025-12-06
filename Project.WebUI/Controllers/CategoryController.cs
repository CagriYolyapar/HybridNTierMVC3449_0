using Microsoft.AspNetCore.Mvc;
using Project.Bll.ManagerInterfaces;
using Project.Entities.Models;
using System.Threading.Tasks;

namespace Project.WebUI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryManager _categoryManager;

        public CategoryController(ICategoryManager categoryManager)
        {
            _categoryManager = categoryManager;
        }

        public async Task<IActionResult> GetCategories()
        {
            List<Category> categories = await _categoryManager.GetAllAsync();
            return View(categories);
        }

        public IActionResult CreateCategory()
        {
            return View();

        }

        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            _categoryManager.CreateAsync(category);
            return RedirectToAction("GetCategories");
        }

        public async Task<IActionResult> UpdateCategory(int id)
        {
            Category category = await _categoryManager.GetByIdAsync(id);
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCategory(Category category)
        {
            await _categoryManager.UpdateAsync(category);
            return RedirectToAction("GetCategories");
        }

        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _categoryManager.SoftDeleteAsync(id);
            return RedirectToAction("GetCategories");
        }
    }
}
