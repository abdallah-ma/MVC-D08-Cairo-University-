using D08.Repositories.Interfaces;
using D08_Commerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace D08.Controllers
{
    public class ProductController : Controller
    {

        private readonly IProductRepository Repo;

        public ProductController(IProductRepository repo)
        {
            Repo = repo;
        }

        public IActionResult GetAllProducts()
        {
            var products = Repo.GetAllProducts();
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var Product = Repo.GetProductById(id);

            return View(Product);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            Repo.Add(product);
            return RedirectToAction("GetAllProducts");

        }


        public IActionResult Edit(int id)
        {
            var product = Repo.GetProductById(id);

            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            Repo.Update(product);
            return RedirectToAction("GetAllProducts");


        }

        public IActionResult DeleteView(int id)
        {
            var product = Repo.GetProductById(id);

            return View("Delete",product);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            Repo.Delete(id);
            return RedirectToAction("GetAllProducts");
        }

    }
}
