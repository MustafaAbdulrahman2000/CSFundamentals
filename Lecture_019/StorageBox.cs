namespace Lecture_019;

public class StorageBox<T>
{
    private  T? _item;

    public void StoreItem(T item)
    {
        _item = item;
    }

    public T RetrieveItem()
    {
        return _item;
    }
}
