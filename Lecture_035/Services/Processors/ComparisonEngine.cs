namespace Lecture_35;

public class ComparisonEngine : TextProcessor
{

    public StringComparisonResult CompareStrings(string text1, string text2)
    {
        var referenceEquality = text1 == text2;
        var valueEquality = text1.Equals(text2);
        var cultureAwareComparison = string.Compare(text1, text1, StringComparison.CurrentCulture);
        var ordinalComparison = string.Compare(text1, text2, StringComparison.Ordinal);

        return new StringComparisonResult(referenceEquality, valueEquality, cultureAwareComparison == 0, ordinalComparison == 0);
    }
    public override void ProcessDocument(Document document)
    {
        if (document is null)
            return;

        
        foreach (var paragraph in document.Paragraphs!)
        {
            ProcessParagraph(paragraph);
        }
    }
    public override void ProcessParagraph(Paragraph paragraph)
    {
        var result = CompareStrings(paragraph.OriginalText!, paragraph.TranslatedText!);

        System.Console.WriteLine(result);

    }
}
