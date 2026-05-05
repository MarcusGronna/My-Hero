using System.Collections.Generic;

public class Shop<T>
{
    public List<T> inventory = new List<T>();

    public void AddItem(T item)
    {
        inventory.Add(item);
    }
}
