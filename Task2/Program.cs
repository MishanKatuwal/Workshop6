class Program
{
    static void Main(string[] args)
    {
        DelegateDemo d = new DelegateDemo();

        Calculate c1 = d.Add;
        Calculate c2 = d.Subtract;

        Console.WriteLine("Add: " + c1(15, 7));
        Console.WriteLine("Subtract: " + c2(15, 7));

        double price = 500;

        // Calling CalculateFinalPrice using all discount methods
        Console.WriteLine("Festival: " + d.CalculateFinalPrice(price, d.FestivalDiscount));
        Console.WriteLine("Seasonal: " + d.CalculateFinalPrice(price, d.SeasonalDiscount));
        Console.WriteLine("No Discount: " + d.CalculateFinalPrice(price, d.NoDiscount));

        Console.WriteLine("Lambda 30%: " +
            d.CalculateFinalPrice(price, p => p - (p * 0.30)));
    }
}
