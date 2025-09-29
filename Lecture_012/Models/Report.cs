namespace Lecture_012;

public class Report
{
    public delegate bool salesAmount(Employee employee);

    /*
    public void ProcessEmployeesWithSales60000Plus(Employee[] emps)
    {
        Console.WriteLine("Employees with sales $60,000+");
        Console.WriteLine("==============================================");

        foreach (var e in emps)
        {
            if (e.EmployeeTotalSales >= 60000m)
            Console.WriteLine($"{e.EmployeeId} | {e.EmployeeName} | {e.EmployeeGender} | {e.EmployeeTotalSales}");
        }

        Console.WriteLine("\n\n");
    }

    public void ProcessEmployeesWithSalesBetween30000And59999(Employee[] emps)
    {
        Console.WriteLine("Employees with sales between $30,000 and $59,999");
        Console.WriteLine("==============================================");

        foreach (var e in emps)
        {
            if (e.EmployeeTotalSales >= 30000m && e.EmployeeTotalSales < 60000m)
                Console.WriteLine($"{e.EmployeeId} | {e.EmployeeName} | {e.EmployeeGender} | {e.EmployeeTotalSales}");
        }

        Console.WriteLine("\n\n");
    }

    public void ProcessEmployeesWithSales30000Minus(Employee[] emps)
    {
        Console.WriteLine("Employees with sales $30,000-");
        Console.WriteLine("==============================================");

        foreach (var e in emps)
        {
            if (e.EmployeeTotalSales < 30000m)
                Console.WriteLine($"{e.EmployeeId} | {e.EmployeeName} | {e.EmployeeGender} | {e.EmployeeTotalSales}");
        }

        Console.WriteLine("\n\n");
    }
    */

     public void ProcessEmployees(Employee[] emps, string title, salesAmount sales)
    {
        Console.WriteLine(title);
        Console.WriteLine("=================================================");

        foreach (var e in emps)
        {
            if (sales(e))
            Console.WriteLine($"{e.EmployeeId} | {e.EmployeeName} | {e.EmployeeGender} | {e.EmployeeTotalSales}");
        }

        Console.WriteLine("\n\n");
    }


}
