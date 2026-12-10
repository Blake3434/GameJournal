using System.ComponentModel.DataAnnotations;

namespace GameJournal.Models
{
    // This is one game desribed 
    public class Game
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a title.")]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Please choose a genre.")]
        public string Genre { get; set; } = "";

        [Required(ErrorMessage = "Please enter a platform.")]
        public string Platform { get; set; } = "";

        // The number range staying one through ten to hold the basic rating system. 
        [Range(1, 10, ErrorMessage = "Rating must be between 1 and 10.")]
        public int Rating { get; set; }

        //Allows you to put your number of hours played 
        [Range(0, 10000, ErrorMessage = "Hours must be 0 or more.")]
        public int HoursPlayed { get; set; }

        // Allows you to write a short reveiw of the game and if you have completed it.
        public bool Completed { get; set; }

        [Required(ErrorMessage = "Please write a short review.")]
        public string Review { get; set; } = "";
    }
}