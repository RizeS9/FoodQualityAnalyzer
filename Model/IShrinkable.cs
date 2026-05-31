namespace Model;

public interface IShrinkable
{
    void Delete(FoodProduct product);
    void Delete(int index);
    void Delete();
}
