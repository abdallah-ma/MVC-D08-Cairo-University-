using D08.Models;
using D08.Repositories;
using D08.Repositories.Interfaces;
using D08.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace D08.Controllers
{
    public class TraineeController : Controller
    {
        private readonly ITraineeRepository Repo;

        public TraineeController(ITraineeRepository repo)
        {
            Repo = repo;
        }
        public IActionResult GetAllTrainees()
        {
            var trainees = Repo.GetAllTrainees();
            return View(trainees);
        }

        public IActionResult Details(int id)
        {
            var trainee = Repo.GetTraineeById(id);

            var vm = new TraineeCourseViewModel
            {
                Name = trainee.Name,
                Gender = trainee.Gender,
                Email = trainee.Email,
                MobileNo = trainee.MobileNo,
                BirthDate = trainee.BirthDate,

                Course = trainee.TraineeCourses
                    .Select(tc => tc.Course)
                    .ToList()
            };

            return View(vm);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Trainee trainee)
        {
            Repo.Add(trainee);
            return RedirectToAction("GetAllTrainees");

        }


        public IActionResult Edit(int id)
        {
            var trainee = Repo.GetTraineeById(id);

            return View(trainee);
        }

        [HttpPost]
        public IActionResult Edit(Trainee trainee)
        {
            Repo.Update(trainee);
            return RedirectToAction("GetAllTrainees");


        }

        public IActionResult Delete(int id)
        {
            Repo.Delete(id);
            return RedirectToAction("GetAllTrainees");
        }


        public IActionResult AssignCourseToTrainee()
        {
            ViewBag.Trainees = Repo.GetAllTrainees();
            return View();
        }

        [HttpPost]
        public IActionResult AssignCourseToTrainee(AssignCourseToTraineeViewModel model)
        {
            Repo.AssignCourseToTrainee(model.TraineeId , model.CourseId , 0);
            return RedirectToAction("GetAllTrainees");
        }

    }
}
