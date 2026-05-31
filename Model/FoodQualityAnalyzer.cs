namespace Model;

public partial class FoodQualityAnalyzer
{
    private readonly List<FoodProduct> _selectedProducts = new();

    public IReadOnlyList<FoodProduct> SelectedProducts => _selectedProducts;

    public void Select(FoodProduct product)
    {
        FoodProduct baseProduct = (FoodProduct)product;

        if (!_selectedProducts.Contains(baseProduct))
            _selectedProducts.Add(baseProduct);
    }

    public void Deselect(FoodProduct product)
    {
        FoodProduct baseProduct = (FoodProduct)product;
        _selectedProducts.Remove(baseProduct);
    }
}
