namespace Model;

public partial class FoodQualityAnalyzer : IShrinkable
{
    public void Delete(FoodProduct product)
    {
        FoodProduct item = (FoodProduct)product;
        _products.Remove(item);
        _selectedProducts.Remove(item);
    }

    public void Delete(int index)
    {
        if (index < 0 || index >= _products.Count)
            return;

        var product = _products[index];
        _products.RemoveAt(index);
        _selectedProducts.Remove(product);
    }

    public void Delete()
    {
        if (_products.Count == 0)
            return;

        var product = _products[^1];
        _products.RemoveAt(_products.Count - 1);
        _selectedProducts.Remove(product);
    }
}
