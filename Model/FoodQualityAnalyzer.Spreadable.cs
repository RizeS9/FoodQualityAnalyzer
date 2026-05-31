namespace Model;

public partial class FoodQualityAnalyzer : ISpreadable
{
    private readonly List<FoodProduct> _products = new();

    public IReadOnlyList<FoodProduct> Products => _products;

    public void Add(FoodProduct product)
    {
        _products.Add(product);
    }

    public void Add(FoodProduct product, bool selectImmediately)
    {
        Add(product);

        if (selectImmediately)
            Select(product);
    }

    public void AddRange(IEnumerable<FoodProduct> products)
    {
        _products.AddRange(products);
    }
}
