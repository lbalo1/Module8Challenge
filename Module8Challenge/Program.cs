using System;
using System.Collections.Generic;
using System.Linq;

namespace VideoGames
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // To create a list of video games
            List<VideoGame> games = new List<VideoGame>();

            // Adding five games to the list
            games.Add(new VideoGame { Name = "Super Mario Bros.", Genre = "Platform", Rating = 4.5 });
            games.Add(new VideoGame { Name = "Call of Duty", Genre = "Shooter", Rating = 2.5 });
            games.Add(new VideoGame { Name = "Grand Theft Auto V", Genre = "Action", Rating = 4.9 });
            games.Add(new VideoGame { Name = "NBA 2K24", Genre = "Sports", Rating = 4.0 });
            games.Add(new VideoGame { Name = "Fortnite", Genre = "Battle Royale", Rating = 3.0 });

            // Using LINQ to create a new list that contains only the games with a rating of 4 or higher
            var topRatedGames = (from game in games
                     where game.Rating >= 4
                     select game).ToList();

            // Using orderby to sort the topRatedGames list by name
           var sortedGames = (from game in topRatedGames
                   orderby game.Name
                   select game).ToList();

            // Print out the names of the sorted games
            foreach (var game in sortedGames)
            {
                Console.WriteLine(game.Name);
            }
        }
    }
}