class Program
{
    static void Main(string[] args)
    {
        List<Booking> tours = new List<Booking>
        {
            new Booking { CustomerName = "Nigam", Destination = "USA", Price = 16000, DurationInDay = 5, IsInternational = true },
            new Booking { CustomerName = "Elson", Destination = "Biratnagar", Price = 4500, DurationInDay = 3, IsInternational = false },
            new Booking { CustomerName = "Arjun", Destination = "London", Price = 18001, DurationInDay = 6, IsInternational = true },
            new Booking { CustomerName = "Manish", Destination = "Itahari", Price = 2520, DurationInDay = 2, IsInternational = false },
            new Booking { CustomerName = "Kamal", Destination = "Thailand", Price = 21050, DurationInDay = 4, IsInternational = true }
        };

        var filtered = tours
            .Where(t => t.Price > 10000)
            .Where(t => t.DurationInDay > 4);

        var projected = filtered
            .Select(t => new
            {
                t.CustomerName,
                t.Destination,
                Category = t.IsInternational ? "International" : "Domestic",
                t.Price
            });

        var sorted = projected
            .OrderBy(t => t.Category)
            .ThenBy(t => t.Price);    

        Console.WriteLine("Tour Summary Report");

        foreach (var t in sorted)
        {
            Console.WriteLine("Customer: " + t.CustomerName);
            Console.WriteLine("Destination: " + t.Destination);
            Console.WriteLine("Category: " + t.Category);
            Console.WriteLine("Price: Rs." + t.Price);
        }
    }
}
