using Microsoft.AspNetCore.Mvc;
using MusicManager.Models;
using MusicManager.Data; 



namespace MusicManager.Controllers
{
 
  public class MusicController : Controller
  {
        private readonly ArtistDAL _artistDAL;

    public MusicController(ArtistDAL artistDAL)
    {
        _artistDAL = artistDAL;
    }

     public async Task<IActionResult> Index()
        {
            var artists = await _artistDAL.GetAllArtistsAsync();
            ViewBag.Message = "Välkommen till Music Manager!";
            ViewData["ArtistCount"] = artists.Count;
            ViewBag.FavoriteArtistId = HttpContext.Session.GetInt32("FavoriteArtistId");
            return View(artists);
        }

        public async Task<IActionResult> Details(int id, bool edit = false)
        {
            var artist = await _artistDAL.GetArtistByIdAsync(id);
            if (artist == null)
            return NotFound();

            ViewBag.IsEditing = edit;

            return View(artist);
        }

        [HttpGet]
        public IActionResult AddArtist()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddArtist(Artist artist)
        {
            if (!ModelState.IsValid)
            {
                return View(artist);
            }

            await _artistDAL.AddArtistAsync(artist);
            return RedirectToAction("Index");
        }



        [HttpPost]
        public IActionResult SetFavorite(int id, bool isFavorite)
        {
            if (isFavorite) {
                HttpContext.Session.SetInt32("FavoriteArtistId", id);
            }
            else
            {
                HttpContext.Session.Remove("FavoriteArtistId");
            }

            return RedirectToAction("Details", new {id = id});
        }



        [HttpPost]
        public async Task<IActionResult> EditArtist(Artist artist)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.IsEditing = true;
                return View("Details", artist);
            }

            await _artistDAL.UpdateArtistAsync(artist);
            return RedirectToAction("Details", new { id = artist.Id });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteArtist(int id)
        {
            await _artistDAL.DeleteArtistAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ArtistsAndSongs(string searchTerm, string country, string sortOrder = "name_asc")
        {
            var artists = await _artistDAL.GetArtistsAndSongsAsync(searchTerm ?? "", country ?? "", sortOrder);
            ViewBag.SearchTerm = searchTerm;
            ViewBag.Country = country;
            ViewBag.Countries = await _artistDAL.GetAllCountriesAsync();
            ViewBag.SortOrder = sortOrder;

            ViewBag.Songs = await _artistDAL.GetAllSongsAsync();
            return View(artists); 
        } 


        [HttpPost]
public async Task<IActionResult> AddSongToArtist(int artistId, int songId)
{
    await _artistDAL.AddSongToArtistAsync(artistId, songId);

    return RedirectToAction("ArtistsAndSongs");
}

        public async Task<IActionResult> Statistics()
{
    var statistics = await _artistDAL.GetArtistSongCountsAsync();


    return View(statistics);
}


 
    
    }


}