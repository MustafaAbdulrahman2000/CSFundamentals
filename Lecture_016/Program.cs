// Simple Enum

/*
using Lecture_016;

var monthName = Month.JUN;
var monthValue = (int)Month.JUN;

Console.WriteLine($"{monthName} is the {monthValue}th month in the year.");
*/

// Flag Enum

/*
using System;
using System.Collections.Generic;
using Lecture_016;

var someDays = (Day.MON| Day.TUE | Day.WED |Day.THU | Day.FRI);

if (someDays.HasFlag(Day.WEEKDAY))
{
    Console.WriteLine("Week days");
}
else 
{
    Console.WriteLine("Week end");
}
*/

// Enum parsing

/*
using System;
using Lecture_016;

var day = 2;

if (Enum.IsDefined(typeof(Day), day))
{
    System.Console.WriteLine((Day) day);
}
*/

// Looping over Enum

/*
using System;
using Lecture_016;

foreach (var month in Enum.GetValues(typeof(Month)))
{
    Console.WriteLine((int)month);
}
*/

