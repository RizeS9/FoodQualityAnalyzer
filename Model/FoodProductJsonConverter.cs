using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Model;

public class FoodProductJsonConverter : JsonConverter<FoodProduct>
{
    public override FoodProduct? ReadJson(JsonReader reader, Type objectType, FoodProduct? existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        var jsonObject = JObject.Load(reader);
        var type = jsonObject["Type"]?.ToString();

        FoodProduct product = type switch
        {
            "Vegetable" => new Vegetable(),
            "Fruit" => new Fruit(),
            "Meat" => new Meat(),
            "Bakery" => new Bakery(),
            _ => throw new JsonSerializationException($"Unknown product type: {type}")
        };

        serializer.Populate(jsonObject.CreateReader(), product);
        return (FoodProduct)product;
    }

    public override void WriteJson(JsonWriter writer, FoodProduct? value, JsonSerializer serializer)
    {
        if (value == null)
        {
            writer.WriteNull();
            return;
        }

        FoodProduct baseProduct = (FoodProduct)value;
        var jsonObject = JObject.FromObject(baseProduct);
        jsonObject["Type"] = baseProduct.GetType().Name;
        jsonObject.WriteTo(writer);
    }
}
