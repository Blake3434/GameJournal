using GameJournal.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameJournal.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Calculate some fun stats for the home page
            int totalGames = GameData.AllGames.Count;
            int totalHours = 0;

            //adds up total hours for all games played
            foreach (Game g in GameData.AllGames)
            {
                totalHours = totalHours + g.HoursPlayed;
            }

            ViewBag.TotalGames = totalGames;
            ViewBag.TotalHours = totalHours;

            return View();
        }
        //Shows the all about me section. 
        public IActionResult About()
        {
            return View();
        }
    }
}