using Microsoft.AspNetCore.Mvc;
using PlaylistApp.DAL;
using PlaylistApp.Models;

namespace PlaylistApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly SongDAL _songDAL;

        public HomeController(SongDAL songDAL)
        {
            _songDAL = songDAL;
        }

        // 1. STARTSIDA / INDEX (Vy 1)
        public IActionResult Index()
        {
            var songs = _songDAL.GetAllSongs();

            ViewBag.Message = "Välkommen till din musikapplikation!";
            ViewData["TotalSongsCount"] = songs.Count;

            return View(songs);
        }

        // 2.1 DETALJSIDA / DETAILS (Vy 2)
        public IActionResult Details(int id)
        {
            var song = _songDAL.GetSongById(id);

            if (song == null)
            {
                return NotFound();
            }

            return View(song);
        }

        // 2.2 DETALJSIDA / DETAILS - SPARA ÄNDRINGAR (HTTP POST)
        [HttpPost]
        public IActionResult Details(Song updatedSong)
        {
            if (ModelState.IsValid)
            {
                _songDAL.UpdateSong(updatedSong);
                return RedirectToAction("Index");
            }

            return View(updatedSong);
        }

        // 3. FORMULÄRSIDA / CREATE (Vy 3)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 3. FORMULÄRSIDA - TA EMOT INMATNING OCH SPARA I SESSION
        [HttpPost]
        public IActionResult Create(Song newSong)
        {
            if (ModelState.IsValid)
            {
                _songDAL.AddSong(newSong);
                return RedirectToAction("Index");
            }

            return View(newSong);
        }

        // 4. TA BORT LÅT / DELETE (POST) - Radera en låt från databasen
        [HttpPost]
        public IActionResult Delete(int id)
        {
            _songDAL.DeleteSong(id);
            return RedirectToAction("Index");
        }
    }
}