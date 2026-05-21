using D08.Models;
using D08.Repositories;
using D08.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace D08.Controllers
{
    public class TrackController : Controller
    {

        private readonly ITrackRepository Repo;

        public TrackController(ITrackRepository repo)
        {
            Repo = repo;
        }

        public IActionResult GetAllTracks()
        {
            var tracks = Repo.GetAllTracks();
            return View(tracks);
        }

        public IActionResult Details(int id)
        {
            var Track = Repo.GetTrackById(id);

            return View(Track);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Track track)
        {
            Repo.Add(track);
            return RedirectToAction("GetAllTracks");

        }


        public IActionResult Edit(int id)
        {
            var track = Repo.GetTrackById(id);

            return View(track);
        }

        [HttpPost]
        public IActionResult Edit(Track track)
        {
            Repo.Update(track);
            return RedirectToAction("GetAllTracks");


        }

        public IActionResult Delete(int id)
        {
            Repo.Delete(id);
            return RedirectToAction("GetAllTracks");
        }

    }
}
