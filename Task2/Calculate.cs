public delegate int Calculate(int a, int b);
public delegate double DiscountStrategy(double price);

public class DelegateDemo
{
    public int Add(int x, int y)
    {
        return x + y;
    }

    public int Subtract(int x, int y)
    {
        return x - y;
    }

    // Discount methods
    public double FestivalDiscount(double price)
    {
        return price - (price * 0.20);
    }

    public double SeasonalDiscount(double price)
    {
        return price - (price * 0.10);
    }

    public double NoDiscount(double price)
    {
        return price;
    }

    public double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
    {
        return strategy(originalPrice);
    }
}
