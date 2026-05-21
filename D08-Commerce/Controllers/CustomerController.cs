using D08.Repositories;
using D08.Repositories.Interfaces;
using D08_Commerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace D08.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerRepository Repo;

        public CustomerController(ICustomerRepository repo)
        {
            Repo = repo;
        }
        public IActionResult GetAllCustomers()
        {
            var customers = Repo.GetAllCustomers();
            return View(customers);
        }

        public IActionResult Details(int id)
        {
            var Track = Repo.GetCustomerById(id);

            return View(Track);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            Repo.Add(customer);
            return RedirectToAction("GetAllCustomers");

        }


        public IActionResult Edit(int id)
        {
            var customer = Repo.GetCustomerById(id);

            return View(customer);
        }

        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            Repo.Update(customer);
            return RedirectToAction("GetAllCustomers");


        }

        public IActionResult Delete(int id)
        {
            Repo.Delete(id);
            return RedirectToAction("GetAllCustomers");
        }

    }
}
