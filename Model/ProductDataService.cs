using Newtonsoft.Json;

namespace Model;

public class ProductDataService
{
    private readonly string _filePath;

    public ProductDataService(string dataDirectory)
    {
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "products.json");
    }

    public List<FoodProduct> LoadOrCreate()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);

                if (string.IsNullOrWhiteSpace(json))
                    return CreateAndSaveDefaults();

                var products = JsonConvert.DeserializeObject<List<FoodProduct>>(json, GetSettings()) ?? new List<FoodProduct>();
                products = NormalizeProducts(products);

                if (products.Count == 0)
                    return CreateAndSaveDefaults();

                return products;
            }

            return CreateAndSaveDefaults();
        }
        catch (JsonException)
        {
            return CreateAndSaveDefaults();
        }
        catch (IOException)
        {
            return CreateDefaultProducts();
        }
    }

    public void Save(IEnumerable<FoodProduct> products)
    {
        try
        {
            var normalizedProducts = products.Select(product => (FoodProduct)product).ToList();
            var json = JsonConvert.SerializeObject(normalizedProducts, Formatting.Indented, GetSettings());
            File.WriteAllText(_filePath, json);
        }
        catch (IOException)
        {
            throw new InvalidOperationException("Не удалось сохранить данные о продуктах.");
        }
    }

    private static List<FoodProduct> NormalizeProducts(IEnumerable<FoodProduct> products)
    {
        var result = new List<FoodProduct>();

        foreach (var product in products)
        {
            FoodProduct baseProduct = (FoodProduct)product;
            result.Add(baseProduct);
        }

        return result;
    }

    private static JsonSerializerSettings GetSettings()
    {
        return new JsonSerializerSettings
        {
            Converters = { new FoodProductJsonConverter() }
        };
    }

    private List<FoodProduct> CreateAndSaveDefaults()
    {
        var defaultProducts = CreateDefaultProducts();
        Save(defaultProducts);
        return defaultProducts;
    }

    private static List<FoodProduct> CreateDefaultProducts()
    {
        return new List<FoodProduct>
        {
            new Vegetable { Name = "Морковь", DaysUntilExpiration = 5, MaxShelfLife = 14, StorageTemperature = 4, Humidity = 80 },
            new Vegetable { Name = "Капуста", DaysUntilExpiration = 10, MaxShelfLife = 21, StorageTemperature = 3, Humidity = 85 },
            new Vegetable { Name = "Огурец", DaysUntilExpiration = 3, MaxShelfLife = 7, StorageTemperature = 5, Humidity = 90 },
            new Vegetable { Name = "Картофель", DaysUntilExpiration = 20, MaxShelfLife = 30, StorageTemperature = 6, Humidity = 75 },

            new Fruit { Name = "Яблоко", DaysUntilExpiration = 7, MaxShelfLife = 14, SugarLevel = 10, Ripeness = 80 },
            new Fruit { Name = "Банан", DaysUntilExpiration = 4, MaxShelfLife = 10, SugarLevel = 12, Ripeness = 70 },
            new Fruit { Name = "Апельсин", DaysUntilExpiration = 12, MaxShelfLife = 20, SugarLevel = 9, Ripeness = 85 },
            new Fruit { Name = "Груша", DaysUntilExpiration = 6, MaxShelfLife = 12, SugarLevel = 11, Ripeness = 75 },

            new Meat { Name = "Говядина", DaysUntilExpiration = 2, MaxShelfLife = 5, FatContent = 15, StorageTemperature = 2 },
            new Meat { Name = "Свинина", DaysUntilExpiration = 3, MaxShelfLife = 6, FatContent = 20, StorageTemperature = 3 },
            new Meat { Name = "Курица", DaysUntilExpiration = 1, MaxShelfLife = 4, FatContent = 8, StorageTemperature = 2 },
            new Meat { Name = "Индейка", DaysUntilExpiration = 2, MaxShelfLife = 5, FatContent = 12, StorageTemperature = 2 },

            new Bakery { Name = "Батон", DaysUntilExpiration = 2, MaxShelfLife = 5, Moisture = 38, GlutenLevel = 10 },
            new Bakery { Name = "Булочка", DaysUntilExpiration = 1, MaxShelfLife = 3, Moisture = 35, GlutenLevel = 9 },
            new Bakery { Name = "Круассан", DaysUntilExpiration = 3, MaxShelfLife = 6, Moisture = 32, GlutenLevel = 11 }
        };
    }
}
