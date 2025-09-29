namespace Lecture_35;

public class DocumentProcessor
{
    public async Task<Document> LoadDocument(string filePath)
    { 
        try 
        {
            var content = await File.ReadAllTextAsync(filePath);
            var paragraphs = content.Split(".");
            var paragraphList = new List<Paragraph>();

            foreach (var paragraph in paragraphs)
            {
                var temp = new Paragraph
                {
                    OriginalText = paragraph,
                };
                paragraphList.Add(temp);
            }

            return await Task.FromResult(new Document
            {
                EncodingUsed = EncodingType.ASCII,
                Language = "English",
                Paragraphs = paragraphList
            });
        }   
        catch
        {
            System.Console.WriteLine("File doesn't exist.");
        }

        return await Task.FromResult(new Document());
    }
}
