
using System;
using NestedType_Problem;

Course course = new Course(101,"ASP.Net Core MVC", "Issam A.");

var Lecture_001 = new Course.Lecture("Web development",new DateTime(2024,11,15));
Lecture_001.LectureReadings.Add("Views section");
Lecture_001.LectureReadings.Add("Controller section");

course.Lectures.Add(Lecture_001);

var Assignment_001 = new Course.Assignment("CRUD operation MVC project", new DateTime(2024, 11, 10), 20);
Assignment_001.AssignmentSubmittedStudents.Add("Mustafa Ahmad");
Assignment_001.AssignmentSubmittedStudents.Add("Gamal Samy");

course.Assignments.Add(Assignment_001);

var Exam_001 = new Course.Exam(new DateTime(2025, 1, 23), "Ain Shams University");
Exam_001.ExamQuestions.Add("1. What the main difference between view data and view bag ??");
Exam_001.ExamQuestions.Add("2. List the categories of the controller helper methods from the base controller class.");

course.Exams.Add(Exam_001);

Console.WriteLine($"- Course {course.CourseId} : {course.CourseName} is teached by the prof. {course.ProfessorName}.");
Console.WriteLine("=================================================================================================");

Console.WriteLine("Lectures Details");
foreach (var lec in course.Lectures)
{
    Console.WriteLine($"\t - Lecture : {lec.LectureTopic} on {lec.LectureDate}");
    Console.WriteLine($"\t\t - Readings : {String.Join(" , ", lec.LectureReadings)}");
}

Console.WriteLine("=================================================================================================");

Console.WriteLine("Assignment Details");
foreach (var assign in course.Assignments)
{
    Console.WriteLine($"\t - Assignment : {assign.AssignmentTitle} on {assign.AssignmentDueDate} has {assign.AssignmentMaxPoints} maximum points.");
    Console.WriteLine($"\t\t - Submitted students : {String.Join(" , ", assign.AssignmentSubmittedStudents)}");
}

Console.WriteLine("=================================================================================================");

Console.WriteLine("Exam Details");
foreach (var exam in course.Exams)
{
    Console.WriteLine($"\t - Exam on {exam.ExamDate} in {exam.ExamLocation}.");
    Console.WriteLine($"\t\t - Exam questions : {String.Join("\n\t\t\t\t    ", exam.ExamQuestions)}");
}