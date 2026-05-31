namespace Model;

public interface ISpreadable
{
    IReadOnlyList<FoodProduct> Products { get; }
    void Add(FoodProduct product);
    void AddRange(IEnumerable<FoodProduct> products);
}
