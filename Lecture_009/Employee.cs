namespace Lecture_009;

public class Employee
{
    public int EmployeeId;
    public string? FirstName;
    public string? LastName;

    private Employee()
    {
        
    }

    public static Employee CreateInstance(int id, string fName, string lName)
    {
        return new Employee
        {
            EmployeeId = id,
            FirstName = fName,
            LastName = lName
        };
    }
}
