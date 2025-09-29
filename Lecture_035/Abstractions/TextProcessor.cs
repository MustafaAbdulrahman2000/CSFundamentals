namespace Lecture_35;

public abstract class TextProcessor
{
    public Document? CurrentDocument { get; set; }
    public DateTime ProcessingStartTime { get; set; }
    public string? ProcessorName { get; set; }

    protected void InitializeProcessingState(string processorName)
    {
        ProcessingStartTime = DateTime.Now;
        ProcessorName = processorName;
    }

    protected void ValidateDocument(Document document)
    {
        if (document is not null && document.Content!.Length > 0 && document.Paragraphs!.Count > 0)
        {
            System.Console.WriteLine("Valid document.");
        }
        else
        {
            System.Console.WriteLine("Invalid document.");
        }
    }

    public abstract void ProcessParagraph(Paragraph paragraph);

    public abstract void ProcessDocument(Document document);

}
