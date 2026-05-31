namespace Model;

public class Bakery : FoodProduct
{
    public double Moisture { get; set; }
    public double GlutenLevel { get; set; }

    public override string ProductCategory => "Выпечка";

    public override double GetQuality()
    {
        var quality = GetBaseQuality();
        var moistureBonus = Moisture >= 30 && Moisture <= 45 ? 4 : -3;
        var glutenBonus = GlutenLevel >= 8 && GlutenLevel <= 14 ? 3 : -2;
        return Math.Clamp(quality + moistureBonus + glutenBonus, 0, 100);
    }

    public override string ToString()
    {
        return GetFullDescription();
    }

    public override string GetFullDescription()
    {
        return base.GetFullDescription() +
               $" | Влажность: {Moisture}% | Глютен: {GlutenLevel}%";
    }
}
