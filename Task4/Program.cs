class Program
{
    class Book
    {
        public string Title { get; set; }
        public double Price { get; set; }
    }

    class Student
    {
        public string Name { get; set; }
    }

    static void Main(string[] args)
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

        var squared = numbers.Select(n => n * n);

        Console.WriteLine("Squared Numbers:");
        foreach (var n in squared)
        {
            Console.WriteLine(n);
        }


        List<Book> books = new List<Book>
        {
            new Book { Title = "Application Development", Price = 750 },
            new Book { Title = "AI", Price = 1200 },
            new Book { Title = "Data and Web Development", Price = 2100 },
            new Book { Title = "Story Book", Price = 450 }
        };

        var premiumBooks = books.Where(b => b.Price > 1000);

        Console.WriteLine("\nPremium Books Price above 1000:");
        foreach (var b in premiumBooks)
        {
            Console.WriteLine(b.Title + " - " + b.Price);
        }


        List<Student> students = new List<Student>
        {
            new Student { Name = "Nigam" },
            new Student { Name = "Amit" },
            new Student { Name = "Elson" },
            new Student { Name = "Bibek" },
            new Student { Name = "Bebish" },
            new Student { Name = "Nabin" },
            new Student { Name = "Manish" },
            new Student { Name = "Raja" },
            new Student { Name = "Mishan" },
            new Student { Name = "Aryan" }
        };

        var sortedStudents = students.OrderBy(s => s.Name);

        Console.WriteLine("\nSorted Students (Alphabetical):");
        foreach (var s in sortedStudents)
        {
            Console.WriteLine(s.Name);
        }
    }
}
