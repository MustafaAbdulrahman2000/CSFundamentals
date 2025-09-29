using Newtonsoft.Json;

namespace Lecture_032;

public class JosnDataSerializer : IDataSerializer
{
    public T Deserialize<T>(string filePath)
    {
        T data;
        var content = File.ReadAllText(filePath);

        data = JsonConvert.DeserializeObject<T>(content);

        return data;
    }

    public void Serialize(object obj, string filePath)
    {
        var result = "";
        var data = obj as PlatformData;

        result = JsonConvert.SerializeObject(data);

        File.WriteAllText(filePath, result);
    }
}
