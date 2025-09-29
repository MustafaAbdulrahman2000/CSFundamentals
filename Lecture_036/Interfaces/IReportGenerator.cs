namespace Lecture_036;

public interface IReportGenerator
{
    Tuple<string, int> GetTopProduct();
    (int received, int shipped) TrackChanges(int productId);
}
