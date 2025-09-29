namespace Lecture_35;

public static class MemoryOptimizer
{
    public static void InternStrings(Document document)
    {
        if (document.Paragraphs is null)
            return;

        foreach (var paragraph in document.Paragraphs)
        {
            var temp = string.Intern(paragraph.OriginalText!);
            
            paragraph.IsInterned = true;
        }
    }
}
