using Lecture_033;

var students = new List<Student>
{
    new ("S001", "Sara Youssef", "Computer Science"),
    new ("S002", "Omar Tarek", "Electrical Engineering"),
    new ("S003", "Mona Hany", "Computer Science")
};

var courses = new List<Course>
{
    new ()
    {
        Code = "CS101",
        Title = "Data Structures",
        Credits = 3
    },

    new ()
    {
        Code = "CS202",
        Title = "Operating Systems",
        Credits = 3
    }
};

var studentPerformances = new List<StudentPerformance>
{
    new ()
    {
        StudentId = "S001",
        PerformanceList = new List<Performance>
        {
            new ("CS101", 3.5, 1),
            new ("CS202", 3.8, 2)
        }
    },

    new ()
    {
        StudentId = "S002",
        PerformanceList = new List<Performance>
        {
            new ("CS101", 2.9, 1)
        }
    },

    new ()
    {
        StudentId = "S003",
        PerformanceList = new List<Performance>
        {
            new ("CS202", 3.6, 1)
        }
    }
    
};

var academicService = new AcademicService(students, courses, studentPerformances);


var csStudents = academicService.GetStudentsByMajor("Computer Science");

csStudents.Print("Computer science major students");

var firstStudentPerformances = academicService.GetPerformanceByStudent("S001");

firstStudentPerformances.Print("First student performance list");

var courseTitles = academicService.GetCourseTitles(courses);

courseTitles.Print("Course titles");

var updatedStudent = academicService.UpdateStudentMajor(students[2], "Business");

System.Console.WriteLine(updatedStudent);

var academicSummary = academicService.GenerateAcademicSummary("S001");

System.Console.WriteLine("================================");
System.Console.WriteLine();

System.Console.WriteLine(academicSummary);