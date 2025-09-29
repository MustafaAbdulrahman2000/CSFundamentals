namespace Lecture_35;

public class TranslationAnalyzer : IAnalyzer
{
    public void Analyze(Paragraph paragraph)
    {
        if (paragraph is null)
            return;

        if (string.IsNullOrEmpty(paragraph.OriginalText))
            return;

        var trimmedText = paragraph.OriginalText.Trim();
        var lowerCaseText = trimmedText.ToLower();

        if (String.IsInterned(lowerCaseText) is not null)
        {
            var wordCount = lowerCaseText.Split(" ").Length;

            paragraph.WordCount = wordCount;

            paragraph.IsInterned = true;
        }
    }
}
