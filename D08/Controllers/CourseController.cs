using D08.Models;
using D08.Repositories;
using D08.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace D08.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseRepository Repo;

        public CourseController(ICourseRepository repo)
        {
            Repo = repo;
        }
        public IActionResult GetAllCourses()
        {
            var courses = Repo.GetAllCourses();
            return View(courses);
        }

        public IActionResult Details(int id)
        {
            var course = Repo.GetCourseById(id);

            return View(course);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Course course)
        {

            if(!ModelState.IsValid)
            {
                return View(course);
            }

            Repo.Add(course);
            return RedirectToAction("GetAllCourses");

        }


        public IActionResult Edit(int id)
        {
            var course = Repo.GetCourseById(id);

            return View(course);
        }

        [HttpPost]
        public IActionResult Edit(Course course)
        {
            if (ModelState.IsValid)
            {
                Repo.Update(course);
                return RedirectToAction("GetAllCourses");

            }

            return View(course);
        }

        public IActionResult Delete(int id)
        {
            Repo.Delete(id);
            return RedirectToAction("GetAllCourses");
        }

    }
}
