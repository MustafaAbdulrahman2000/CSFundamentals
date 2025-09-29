namespace Lecture_35;

public class Document
{
    public string? Content { get; set; }
    public EncodingType EncodingUsed { get; set; }
    public List<Paragraph>? Paragraphs { get; set; }
    public string? Language { get; set; }
}
