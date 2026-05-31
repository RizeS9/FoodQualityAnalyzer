namespace Model;

public class Vegetable : FoodProduct
{
    public double StorageTemperature { get; set; }
    public double Humidity { get; set; }

    public override string ProductCategory => "Овощ";

    public override double GetQuality()
    {
        var quality = GetBaseQuality();
        var temperatureBonus = StorageTemperature <= 6 ? 5 : -5;
        var humidityBonus = Humidity >= 70 && Humidity <= 90 ? 3 : -3;
        return Math.Clamp(quality + temperatureBonus + humidityBonus, 0, 100);
    }

    public override string ToString()
    {
        return GetFullDescription();
    }

    public override string GetFullDescription()
    {
        return base.GetFullDescription() +
               $" | Температура хранения: {StorageTemperature}°C | Влажность: {Humidity}%";
    }
}
