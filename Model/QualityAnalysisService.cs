namespace Model;

public class QualityAnalysisService
{
    public double AnalyzeQuality(FoodProduct product)
    {
        FoodProduct baseProduct = (FoodProduct)product;
        return baseProduct.GetQuality();
    }

    public void AddToCollection(ISpreadable spreadable, FoodProduct product)
    {
        ISpreadable target = (ISpreadable)spreadable;
        target.Add((FoodProduct)product);
    }

    public void AddManyToCollection(ISpreadable spreadable, IEnumerable<FoodProduct> products)
    {
        ISpreadable target = (ISpreadable)spreadable;
        target.AddRange(products.Select(p => (FoodProduct)p));
    }

    public void RemoveFromCollection(IShrinkable shrinkable, FoodProduct product)
    {
        IShrinkable target = (IShrinkable)shrinkable;
        target.Delete((FoodProduct)product);
    }

    public void RemoveByIndex(IShrinkable shrinkable, int index)
    {
        IShrinkable target = (IShrinkable)shrinkable;
        target.Delete(index);
    }

    public void RemoveLast(IShrinkable shrinkable)
    {
        IShrinkable target = (IShrinkable)shrinkable;
        target.Delete();
    }

    public List<ReportEntry> BuildReportEntries(IEnumerable<FoodProduct> products)
    {
        var entries = new List<ReportEntry>();

        foreach (var product in products)
        {
            FoodProduct item = (FoodProduct)product;
            entries.Add(new ReportEntry
            {
                Name = item.Name,
                Quality = item.GetQuality(1)
            });
        }

        return entries;
    }
}
