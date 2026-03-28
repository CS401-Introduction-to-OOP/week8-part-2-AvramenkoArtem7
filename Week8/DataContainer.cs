using System.Collections.Generic;
namespace Week8P2;
public class DataContainer<T> where T : DataItem
{
private readonly List<T> _items = new();
public void AddItem(T item)
{
    _items.Add(item);
}
public long GetTotalSize()
{
    long totSize = 0;
    foreach (T item in _items)
        {
            totSize += item.GetSize();
        }
    return totSize;
}
}