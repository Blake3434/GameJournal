namespace GameJournal.Models
{
    //Stores a list of games to appear on site before filling out form. 
    public static class GameData
    {
        private static List<Game> allGames = new List<Game>()
        {
            //each game here has a form and special id number i can fill out here to appear on website. 
            new Game
            {
                Id = 1,
                Title = "The last of us",
                Genre = "Adventure, horror",
                Platform = "Ps5",
                Rating = 10,
                HoursPlayed = 120,
                Completed = true,
                Review = "The best story game made to this day, amazing graphics and gunplay."
            },
            new Game
            {
                Id = 2,
                Title = "Minecraft",
                Genre = "Sandbox",
                Platform = "PC",
                Rating = 10,
                HoursPlayed = 1000,
                Completed = false,
                Review = "A open world sandbox that has limitless possibilites."
            },
            new Game
            {
                Id = 3,
                Title = "GTA 6",
                Genre = "Shooter",
                Platform = "PS5",
                Rating = 9,
                HoursPlayed = 80,
                Completed = false,
                Review = "Detailed with an engaging sotry and fun missions."
            }
        };

        public static List<Game> AllGames { get => allGames; set => allGames = value; }

        // This method will find the highest Id in the list of games and return the next available Id.
        public static int GetNextId()
        {
            int highest = 0;

            foreach (Game g in AllGames)
            {
                if (g.Id > highest)
                {
                    highest = g.Id;
                }
            }

            return highest + 1;
        }
    }
}