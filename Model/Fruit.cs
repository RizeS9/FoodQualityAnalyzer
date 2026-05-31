namespace Model;

public class Fruit : FoodProduct
{
    public double SugarLevel { get; set; }
    public double Ripeness { get; set; }

    public override string ProductCategory => "Фрукт";

    public override double GetQuality()
    {
        var quality = GetBaseQuality();
        var sugarBonus = SugarLevel >= 5 && SugarLevel <= 15 ? 4 : -2;
        var ripenessBonus = Ripeness >= 60 && Ripeness <= 90 ? 5 : -4;
        return Math.Clamp(quality + sugarBonus + ripenessBonus, 0, 100);
    }

    public override string ToString()
    {
        return GetFullDescription();
    }

    public override string GetFullDescription()
    {
        return base.GetFullDescription() +
               $" | Сахар: {SugarLevel}% | Спелость: {Ripeness}%";
    }
}
