using Microsoft.AspNetCore.Mvc;
using PlaylistApp.DAL;
using PlaylistApp.Models;

namespace PlaylistApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly PlaylistDAL _playlistDAL;

        public HomeController(PlaylistDAL playlistDAL)
        {
            _playlistDAL = playlistDAL;
        }

        // 1. STARTSIDA / INDEX (Vy 1) - sök, filtrera på artist och sortera
        public IActionResult Index(string? search, string? artist, string sortBy = "name_asc")
        {
            var songs = _playlistDAL.GetSongs(search, artist, sortBy);

            ViewBag.Message = "Välkommen till din musikapplikation!";
            ViewData["TotalSongsCount"] = songs.Count;
            ViewBag.Search = search;
            ViewBag.Artist = artist;
            ViewBag.SortBy = sortBy;
            ViewBag.Artists = _playlistDAL.GetArtists();

            return View(songs);
        }

        // 2.1 DETALJSIDA / DETAILS (Vy 2)
        [HttpGet]
        public IActionResult Details(int id)
        {
            var song = _playlistDAL.GetSongById(id);

            if (song == null)
            {
                return NotFound();
            }

            ViewBag.Artists = _playlistDAL.GetArtists();
            return View(song);
        }

        // 2.2 DETALJSIDA / DETAILS - SPARA ÄNDRINGAR (HTTP POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Details(Song updatedSong)
        {
            if (ModelState.IsValid)
            {
                _playlistDAL.UpdateSong(updatedSong);
                return RedirectToAction("Index");
            }

            // Dropplistan behöver artisterna igen när formuläret visas på nytt
            ViewBag.Artists = _playlistDAL.GetArtists();
            return View(updatedSong);
        }

        // 3. FORMULÄRSIDA / CREATE (Vy 3)
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Artists = _playlistDAL.GetArtists();
            return View();
        }

        // 3. FORMULÄRSIDA - TA EMOT INMATNING OCH SPARA I DATABASEN
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Song newSong, string? newArtist)
        {
            // Om en ny artist är ifylld: skapa/hitta den och använd dess id
            if (!string.IsNullOrWhiteSpace(newArtist))
            {
                newSong.ArtistId = _playlistDAL.GetOrAddArtist(newArtist.Trim());
                ModelState.Remove(nameof(Song.ArtistId));
            }

            if (ModelState.IsValid)
            {
                _playlistDAL.AddSong(newSong);
                return RedirectToAction("Index");
            }

            ViewBag.Artists = _playlistDAL.GetArtists();
            return View(newSong);
        }

        // 4. TA BORT LÅT / DELETE (POST) - Radera en låt från databasen
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _playlistDAL.DeleteSong(id);
            return RedirectToAction("Index");
        }
    }
}