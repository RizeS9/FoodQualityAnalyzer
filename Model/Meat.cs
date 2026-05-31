namespace Model;

public class Meat : FoodProduct
{
    public double FatContent { get; set; }
    public double StorageTemperature { get; set; }

    public override string ProductCategory => "Мясо";

    public override double GetQuality()
    {
        var quality = GetBaseQuality();
        var fatBonus = FatContent >= 10 && FatContent <= 25 ? 3 : -2;
        var temperatureBonus = StorageTemperature <= 4 ? 6 : -8;
        return Math.Clamp(quality + fatBonus + temperatureBonus, 0, 100);
    }

    public override string ToString()
    {
        return GetFullDescription();
    }

    public override string GetFullDescription()
    {
        return base.GetFullDescription() +
               $" | Жирность: {FatContent}% | Температура хранения: {StorageTemperature}°C";
    }
}
