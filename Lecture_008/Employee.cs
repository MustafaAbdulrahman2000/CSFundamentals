namespace Lecture_008;

public class Employee
{
    public static decimal tax = 0.03m;
    public string? firstName;
    public string? lastName;
    public decimal wage;
    public decimal loggedHours;

    private decimal Calculate() => wage * loggedHours;
    private decimal CalculateTax() => Calculate() * tax;
    private decimal CalculateNetSalary() => Calculate() - CalculateTax(); 

    public string PrintSlip() 
    {
        return $"=======================================\n" +
               $"- First name : {firstName}.\n" + 
               $"- Last name : {lastName}.\n" + 
               $"- Wage : ${wage}.\n" + 
               $"- Logged hours : {loggedHours} hrs.\n" + 
               
               $"- Tax percent : {tax} %.\n" + 
               $"- Tax amount : ${CalculateTax()}.\n" + 
               $"- Net salary : ${CalculateNetSalary()}.\n";
    }
}
