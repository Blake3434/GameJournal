using GameJournal.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameJournal.Controllers
{
    public class GamesController : Controller
    {
        // Handles the game requests and returns the appropriate view with the list of games, filtered by genre if specified.
        // Shows list of games, genre vaulue is optional, if not specified, all games will be shown       
        public IActionResult Index(string? genre)
        {
            //makes an emoty list of games to show, then loops through all the games in GameData.AllGames and adds them to the list if they match the genre specified (or if no genre is specified).
            List<Game> gamesToShow = new List<Game>();
            //looks for all games in our data 
            foreach (Game g in GameData.AllGames)
            {
              
                if (string.IsNullOrEmpty(genre) || g.Genre == genre)
                {
                    gamesToShow.Add(g);
                }
            }

            
            ViewBag.SelectedGenre = genre;

            return View(gamesToShow);
        }

        // The Id number comes from the url
        public IActionResult Details(int id)
        {
            //Starts with null
            Game? foundGame = null;
            //Searches for matching ids 
            foreach (Game g in GameData.AllGames)
            {
                if (g.Id == id)
                {
                    foundGame = g;
                }
            }

            //This is for if no matches are found , it will return a 404 error page
            if (foundGame == null)
            {
                return NotFound();
            }

            return View(foundGame);
        }

        
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        public IActionResult Create(Game newGame)
        {
            if (!ModelState.IsValid)
            {
                return View(newGame);
            }

            newGame.Id = GameData.GetNextId();
            GameData.AllGames.Add(newGame);

          
            return RedirectToAction("Index");
        }
    }
}