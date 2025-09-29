using Lecture_031;

// 1) Initialization.
var students = new List<Student>
{
    new()
    {
        Id = 1,
        Name = "Ali",
        Subjects = new List<SubjectMark>
        {
            new ()
            {
                Subject = "Math",
                Score = 90,
                Weight = 0.3d
            },
            new ()
            {
                Subject = "CS",
                Score = 80,
                Weight = 0.5d
            },
            new()
            {
                Subject = "Eng",
                Score = 70,
                Weight = 0.2d
            },
        }
    },

    new()
    {
        Id = 2,
        Name = "Fatima",
        Subjects = new List<SubjectMark>
        {
            new ()
            {
                Subject = "Math",
                Score = 60,
                Weight = 0.3d
            },
            new ()
            {
                Subject = "CS",
                Score = 55,
                Weight = 0.5d
            },
            new()
            {
                Subject = "Eng",
                Score = 40,
                Weight = 0.2d
            },
        }
    },

    new()
    {
        Id = 3,
        Name = "Omar",
        Subjects = new List<SubjectMark>
        {
            new ()
            {
                Subject = "Math",
                Score = 100,
                Weight = 0.3d
            },
            new ()
            {
                Subject = "CS",
                Score = 100,
                Weight = 0.5d
            },
            new()
            {
                Subject = "Eng",
                Score = 100,
                Weight = 0.2
            },
        }
    },

    new()
    {
        Id = 4,
        Name = "Sara",
        Subjects = new List<SubjectMark>
        {
            new ()
            {
                Subject = "Math",
                Score = 20,
                Weight = 0.3d
            },
            new ()
            {
                Subject = "CS",
                Score = 30,
                Weight = 0.5d
            },
            new()
            {
                Subject = "Eng",
                Score = 25,
                Weight = 0.2d
            },
        }
    },

    new()
    {
        Id = 5,
        Name = "Lina",
        Subjects = new List<SubjectMark>
        {
            new ()
            {
                Subject = "Math",
                Score = 75,
                Weight = 0.3d
            },
            new ()
            {
                Subject = "CS",
                Score = 85,
                Weight = 0.5d
            },
            new()
            {
                Subject = "Eng",
                Score = 80,
                Weight = 0.2d
            },
        }
    },
};

var cancellationTokenSource = new CancellationTokenSource();
var overallProgress = new Progress<double>(p => Console.WriteLine($"Overall Progress: {p:F1}%"));

var studentService = new StudentProcessingService();
var batchService = new BatchProcessingService(studentService);

// 2) Processing batch of students.
await batchService.StartProcessingAsync(students, cancellationTokenSource.Token, overallProgress);
