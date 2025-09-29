using System.Collections.Generic;

namespace NestedType_Problem;

public class Course
{
    public int CourseId { get; set; }
    public string CourseName { get; set; }
    public string ProfessorName { get; set; }
    public List<Lecture> Lectures { get; set;} = new List<Lecture>();
    public List<Assignment> Assignments { get; set;} = new List<Assignment>();
    public List<Exam> Exams { get; set;} = new List<Exam>();

    public Course(int courseId, string courseName, string professorName)
    {
        CourseId = courseId;
        CourseName = courseName;
        ProfessorName = professorName;
    }

    public class Lecture
    {
        public string LectureTopic { get; set; }
        public DateTime LectureDate { get; set; }
        public List<string> LectureReadings { get; set; } = new List<string>();

        public Lecture(string lectureTopic, DateTime lectureDate)
        {
            LectureTopic = lectureTopic;
            LectureDate = lectureDate;
        }

    }
    public class Assignment
    {
        public string AssignmentTitle { get; set; }
        public DateTime AssignmentDueDate { get; set; }
        public int AssignmentMaxPoints { get; set; }
        public List<string> AssignmentSubmittedStudents { get; set; } = new List<string>();

        public Assignment(string assignmentTitle, DateTime assignmentDueDate, int assignmentMaxPoints)
        {
            AssignmentTitle = assignmentTitle;
            AssignmentDueDate = assignmentDueDate;
            AssignmentMaxPoints = assignmentMaxPoints;
        }
    }
    public class Exam
    {
        public DateTime ExamDate { get; set; }
        public string ExamLocation { get; set; }
        public List<string> ExamQuestions { get; set; } = new List<string>();

        public Exam(DateTime examDate, string examLocation)
        {
            ExamDate = examDate;
            ExamLocation = examLocation;
        }

    }

}
