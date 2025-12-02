class Program
{
    class CashierSales
    {
        public string CashierName { get; set; }
        public double Sales { get; set; }
    }

    class Applicant
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    class Music
    {
        public string Title { get; set; }
        public int DurationSec { get; set; }
    }

    static void Main(string[] args)
    {
        List<CashierSales> cashiers = new List<CashierSales>
        {
            new CashierSales { CashierName = "Kushal", Sales = 3000 },
            new CashierSales { CashierName = "sumina", Sales = 4200 },
            new CashierSales { CashierName = "Arjun", Sales = 2820 },
            new CashierSales { CashierName = "Prava", Sales = 5400 }
        };

        int totalCashiers = cashiers.Count();
        double totalSales = cashiers.Sum(c => c.Sales);
        double highest = cashiers.Max(c => c.Sales);
        double lowest = cashiers.Min(c => c.Sales);
        double average = cashiers.Average(c => c.Sales);

        Console.WriteLine("Total Cashiers: " + totalCashiers);
        Console.WriteLine("Total Sales: " + totalSales);
        Console.WriteLine("Highest: " + highest);
        Console.WriteLine("Lowest: " + lowest);
        Console.WriteLine("Average: " + average);


        List<Applicant> applicants = new List<Applicant>
        {
            new Applicant { Name = "Pradip", Age = 17 },
            new Applicant { Name = "nigam", Age = 19 },
            new Applicant { Name = "Kamala", Age = 20 },
            new Applicant { Name = "Saswat", Age = 16 }
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age >= 16);

        Console.WriteLine("\nAny applicant under 18: " + anyUnder18);
        Console.WriteLine("Are all applicants above 16: " + allAbove16);

        List<Music> songs = new List<Music>
        {
            new Music { Title = "Song 1", DurationSec = 120 },
            new Music { Title = "Song 2", DurationSec = 230 },
            new Music { Title = "Song 3", DurationSec = 410 },
            new Music { Title = "Song 4", DurationSec = 210 }
        };

        var firstSong = songs.First();
        var lastSong = songs.Last();

        var firstAbove4Min = songs.First(s => s.DurationSec > 240); 
        var longerThan10 = songs.FirstOrDefault(s => s.DurationSec > 600);

        Console.WriteLine("\nFirst Song: " + firstSong.Title);
        Console.WriteLine("Last Song: " + lastSong.Title);
        Console.WriteLine("First song longer than 4 min: " + firstAbove4Min.Title);

        if (longerThan10 != null)
            Console.WriteLine("Song longer than 10 min: " + longerThan10.Title);
        else
            Console.WriteLine("No song longer than 10 minutes");
    }
}
