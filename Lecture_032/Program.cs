using Lecture_032;

var data = new PlatformData
{
    Students = new List<Student>
    {
        new ()
        {
            Id = 101,
            Name = "Ahmad Zaki",
            Email = "ahmed@example.com",
            DateJoined = new DateTime(2024,01,10)
        },
        new ()
        {
            Id = 102,
            Name = "Laila Amin",
            Email = "laila@example.com",
            DateJoined = new DateTime(2024,03,05)
        }
    },

    Courses = new List<Course>
    {
        new()
        {
            Id = 1,
            Title = "C# Basics",
            Instructor = "Dr. Kamal",
            DurationHrs = 20
        },
        new()
        {
            Id = 2,
            Title = "Advanced C#",
            Instructor = "Dr. Nadia",
            DurationHrs = 30
        },
    },

    Enrollments = new List<Enrollment>
    {
        new()
        {
            EnrollmentId = 5001,
            Student = new Student()
            {
                Id = 101,
                Name = "Ahmad Zaki",
                Email = "ahmed@example.com",
                DateJoined = new DateTime(2024,01,10)
            },
            Course = new Course()
            {
                Id = 1,
                Title = "C# Basics",
                Instructor = "Dr. Kamal",
                DurationHrs = 20
            },
            Status = "Completed",
            EnrolledOn = new DateTime(2024,02,01)
        },

        new()
        {
            EnrollmentId = 5002,
            Student = new Student()
            {
                Id = 102,
                Name = "Laila Amin",
                Email = "laila@example.com",
                DateJoined = new DateTime(2024,03,05)
            },
            Course = new Course()
            {
                Id = 2,
                Title = "Advanced C#",
                Instructor = "Dr. Nadia",
                DurationHrs = 30
            },
            Status = "Active",
            EnrolledOn = new DateTime(2024,04,10)
        },
    }
};

var serializer1 = new XmlDataSerializer();
var serializer2 = new JosnDataSerializer();
//var serializer3 = new BinaryDataSerializer();

serializer1.Serialize(data, "xmlData.xml");
// serializer2.Serialize(data, "jsonData.json");
// serializer3.Serialize(data, "binaryData.txt");

var data1 = serializer1.Deserialize<PlatformData>("xmlData.xml");

System.Console.WriteLine(data1.Enrollments!.ElementAt(0).EnrollmentId);
