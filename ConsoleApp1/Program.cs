using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

public class Game
{
    public readonly string Name;
    public readonly string Platform;
    public readonly int ReleaseYear;
    public readonly string Genre;
    public readonly string Publisher;
    public readonly double NASales;
    public readonly double EUSales;
    public readonly double JPSales;
    public readonly double OtherSales;
    //public readonly double GlobalSales;
    public readonly double CriticScore;
    public readonly int CriticCount;
    public readonly double UserScore;
    public readonly int UserCount;
    public readonly string Rating;

    private string NextValue(string csv, ref int index)
    {
        string result = "";
        if (index < csv.Length)
        {
            if (csv[index] == ',')
            {
                index++;
            }
            else if (csv[index] == '"')
            {
                int endIndex = csv.IndexOf('"', index + 1);
                result = csv.Substring(index + 1, endIndex - (index + 1));
                index = endIndex + 2;
            }
            else
            {
                int endIndex = csv.IndexOf(',', index);
                if (endIndex == -1)
                    result = csv.Substring(index);
                else
                    result = csv.Substring(index, endIndex - index);
                index = endIndex + 1;
            }
        }
        return result;
    }

    public Game(string csv)
    {
        int index = 0;
        Name = NextValue(csv, ref index);
        Platform = NextValue(csv, ref index);
        int.TryParse(NextValue(csv, ref index), out ReleaseYear);
        Genre = NextValue(csv, ref index);
        Publisher = NextValue(csv, ref index);
        double.TryParse(NextValue(csv, ref index), out NASales);
        double.TryParse(NextValue(csv, ref index), out EUSales);
        double.TryParse(NextValue(csv, ref index), out JPSales);
        double.TryParse(NextValue(csv, ref index), out OtherSales);
        NextValue(csv, ref index); //public readonly double GlobalSales;
        double.TryParse(NextValue(csv, ref index), out CriticScore);
        int.TryParse(NextValue(csv, ref index), out CriticCount);
        double.TryParse(NextValue(csv, ref index), out UserScore);
        int.TryParse(NextValue(csv, ref index), out UserCount);
        Rating = NextValue(csv, ref index);
    }
}

class Program
{
    static List<Game> Games = new List<Game>();

    static void BuildDB()
    {
        string input;
        while ((input = Console.ReadLine()) != "")
        {
            var game = new Game(input);
            Games.Add(game);
        }
    }

    static void BuildDBFromFile()
    {
        using (var reader = File.OpenText("Video Game Sales 2017.csv"))
        {
            string input = reader.ReadLine(); // Skip label row
            while ((input = reader.ReadLine()) != null)
            {
                var game = new Game(input);
                Games.Add(game);
            }
        }
    }

    static void Main(string[] args)
    {
        BuildDBFromFile();

        // Part 1
        {
            Console.WriteLine("\nPART 1 QUESTION:");
            Console.WriteLine("Which game had the highest North American sales in 2017?\n");

            var topNA =
                (from g in Games
                 orderby g.NASales descending
                 select g).FirstOrDefault();

            Console.WriteLine($"Top NA Game: {topNA.Name}");
            Console.WriteLine($"Platform: {topNA.Platform}");
            Console.WriteLine($"NA Sales: {topNA.NASales} million\n");
        }

        // Part 2
        {
            Console.WriteLine("\nPART 2 QUESTION:");
            Console.WriteLine("Which 5 publishers have the highest average critic score?\n");

            var topPublishers = Games
                .Where(g => g.CriticScore > 0)
                .GroupBy(g => g.Publisher)
                .Select(g => new
                {
                    Publisher = g.Key,
                    AvgScore = g.Average(x => x.CriticScore)
                })
                .OrderByDescending(x => x.AvgScore)
                .Take(5);

            foreach (var p in topPublishers)
            {
                Console.WriteLine($"{p.Publisher} — Avg Critic Score: {p.AvgScore:F2}");
            }
            Console.WriteLine();
        }

        // Part 3
        {
            Console.WriteLine("\nPART 3 QUESTION:");
            Console.WriteLine("How many games were released in each genre?\n");

            var genreCounts =
                from g in Games
                group g by g.Genre into genreGroup
                orderby genreGroup.Count() descending
                select new
                {
                    Genre = genreGroup.Key,
                    Count = genreGroup.Count()
                };

            foreach (var g in genreCounts)
            {
                Console.WriteLine($"{g.Genre}: {g.Count} games");
            }
            Console.WriteLine();
        }

        // Part 4
        {
            Console.WriteLine("\nPART 4 QUESTION:");
            Console.WriteLine("What is the total worldwide sales (NA + EU + JP + Other) for each platform?\n");

            var platformSales = Games
                .GroupBy(g => g.Platform)
                .Select(g => new
                {
                    Platform = g.Key,
                    TotalSales = g.Sum(x => x.NASales + x.EUSales + x.JPSales + x.OtherSales)
                })
                .OrderByDescending(x => x.TotalSales);

            foreach (var p in platformSales)
            {
                Console.WriteLine($"{p.Platform}: {p.TotalSales:F2} million");
            }
            Console.WriteLine();
        }

        // Part 5
        {
            Console.WriteLine("\nPART 5 QUESTION:");
            Console.WriteLine("What are the top 3 games by user score (minimum 100 user reviews)?\n");

            var topUserScore =
                (from g in Games
                 where g.UserCount >= 100
                 orderby g.UserScore descending
                 select g)
                 .Take(3)
                 .Select(g => new
                 {
                     g.Name,
                     g.Platform,
                     g.UserScore,
                     g.UserCount
                 });

            foreach (var game in topUserScore)
            {
                Console.WriteLine($"{game.Name} ({game.Platform}) — Score {game.UserScore}, Reviews {game.UserCount}");
            }
            Console.WriteLine();
        }
    }

}
}
