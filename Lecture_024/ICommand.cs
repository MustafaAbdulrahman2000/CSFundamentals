namespace Lecture_024;

public interface ICommand
{
    public string? Name { get; }
    public string? Description { get;}
    public void Execute(Dictionary<string, object> parameters);
}
