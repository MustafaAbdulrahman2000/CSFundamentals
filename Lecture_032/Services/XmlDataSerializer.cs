using System.Xml;
using System.Xml.Serialization;

namespace Lecture_032;

public class XmlDataSerializer : IDataSerializer
{
    public T Deserialize<T>(string filePath)
    {
        T data;

        var xmlSerializer = new XmlSerializer(typeof(T));
        var content = File.ReadAllText(filePath);

        using (TextReader reader = new StringReader(content))
        {
            data = (T)xmlSerializer.Deserialize(reader)!;
            
            return data;
        }
    }

    public void Serialize(object obj, string filePath)
    {
        var result = "";
        var serializedType = obj as PlatformData;

        var xmlSerializer = new XmlSerializer(serializedType!.GetType());

        using (var strWriter = new StringWriter())
        {
            using (var writer = XmlWriter.Create(strWriter, new XmlWriterSettings { Indent = true}))
            {
                xmlSerializer.Serialize(writer, serializedType);
                File.WriteAllText(filePath, strWriter.ToString());
            }
        }

    }
}
