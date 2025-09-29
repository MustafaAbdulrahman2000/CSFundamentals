namespace Lecture_032;

public interface IDataSerializer
{
    public void Serialize(object obj, string filePath);
    public T Deserialize<T>(string filePath);
}
