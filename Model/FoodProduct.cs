namespace Model;

public abstract class FoodProduct
{
    public string Name { get; set; } = string.Empty;
    public int DaysUntilExpiration { get; set; }
    public int MaxShelfLife { get; set; }

    public virtual string ProductCategory => "Продукт";

    public abstract double GetQuality();

    public double GetQuality(int decimalPlaces)
    {
        return Math.Round(GetQuality(), decimalPlaces);
    }

    public override string ToString()
    {
        return GetFullDescription();
    }

    public virtual string GetFullDescription()
    {
        return $"Название: {Name} | Тип: {ProductCategory} | " +
               $"Дней до истечения: {DaysUntilExpiration} | Макс. срок: {MaxShelfLife} | " +
               $"Качество: {GetQuality(1)}";
    }

    protected double GetBaseQuality()
    {
        if (MaxShelfLife <= 0)
            return 0;

        var quality = (DaysUntilExpiration / (double)MaxShelfLife) * 100;
        return Math.Clamp(quality, 0, 100);
    }
}
