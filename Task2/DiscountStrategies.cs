public delegate double DiscountStrategy(double price);

public class DiscountStrategies
{
    public static double FestivalDiscount(double price)
    {
        return price * 0.80;   // 20% off
    }

    public static double SeasonalDiscount(double price)
    {
        return price * 0.90;   // 10% off
    }

    public static double NoDiscount(double price)
    {
        return price;          // No discount
    }
}