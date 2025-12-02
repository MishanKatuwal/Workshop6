class Program
{
    static void Main(string[] args)
    {
        Rectangle r = new Rectangle();
        r.Length = 12.5;
        r.Breadth = 7.3;

        Console.WriteLine(r.ShowDetails());
        Console.WriteLine("Area: " + r.GetArea());
        Console.WriteLine("Perimeter: " + r.GetPerimeter());
    }
}
