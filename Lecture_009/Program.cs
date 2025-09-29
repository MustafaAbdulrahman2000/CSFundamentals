// Scenario before constructor

/*

using Lecture_009;

Date date = new Date();

date.Day = 5;
date.Month = 6;
date.Year = 2000;

Console.WriteLine(date.GetDate());

*/

// Scenario after constructor

/*
using Lecture_009;

Date date = new (29,2,2001);
Console.WriteLine(date.GetDate());
*/

// Object initializer
// Factory method

/*
using Lecture_009;

Employee emp2 = Employee.CreateInstance(1000,"Mustafa","Ahmad");

Console.WriteLine($"Id : {emp2.EmployeeId}.\nFull Name : {emp2.FirstName} {emp2.LastName}.\n");
*/
