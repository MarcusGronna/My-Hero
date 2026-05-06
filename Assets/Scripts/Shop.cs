using System.Collections.Generic;

public class Shop<T>
{
    public List<T> inventory = new List<T>();

    public void AddItem(T item)
    {
        inventory.Add(item);
    }

    public int GetStockCount<U>()
    {
        var stock = 0;

        foreach (var item in inventory)
        {
            if (item is U)
            {
                stock++;
            }
        }

        return stock;
    }
}
