namespace Lecture_026;

public class Member
{
    public int MemberId { get; set; }
    public string? Name { get; set; }
    public List<Book> BorrowedBooks { get; set; } = [];
}
