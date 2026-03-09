using System;
using System.Xml.Linq;

namespace WorkingWithLINQ2
{
    internal class Program
    {
        public class Student
        {
            public int StudentID { get; set; }
            public string StudentName { get; set; }
            public int Age { get; set; }
            public string Major { get; set; }
            public double Tuition { get; set; }
        }
        public class StudentClubs
        {
            public int StudentID { get; set; }
            public string ClubName { get; set; }
        }
        public class StudentGPA
        {
            public int StudentID { get; set; }
            public double GPA { get; set; }
        }
        static void Main(string[] args)
        {

            // Student collection
            IList<Student> studentList = new List<Student>() {
                new Student() { StudentID = 1, StudentName = "Frank Furter", Age = 55, Major="Hospitality", Tuition=3500.00} ,
                new Student() { StudentID = 2, StudentName = "Gina Host", Age = 21, Major="Hospitality", Tuition=4500.00 } ,
                new Student() { StudentID = 3, StudentName = "Cookie Crumb",  Age = 21, Major="CIT", Tuition=2500.00 } ,
                new Student() { StudentID = 4, StudentName = "Ima Script",  Age = 48, Major="CIT", Tuition=5500.00 } ,
                new Student() { StudentID = 5, StudentName = "Cora Coder",  Age = 35, Major="CIT", Tuition=1500.00 } ,
                new Student() { StudentID = 6, StudentName = "Ura Goodchild" , Age = 40, Major="Marketing", Tuition=500.00} ,
                new Student() { StudentID = 7, StudentName = "Take Mewith" , Age = 29, Major="Aerospace Engineering", Tuition=5500.00 }
        };
            // Student GPA Collection
            IList<StudentGPA> studentGPAList = new List<StudentGPA>() {
                new StudentGPA() { StudentID = 1,  GPA=4.0} ,
                new StudentGPA() { StudentID = 2,  GPA=3.5} ,
                new StudentGPA() { StudentID = 3,  GPA=2.0 } ,
                new StudentGPA() { StudentID = 4,  GPA=1.5 } ,
                new StudentGPA() { StudentID = 5,  GPA=4.0 } ,
                new StudentGPA() { StudentID = 6,  GPA=2.5} ,
                new StudentGPA() { StudentID = 7,  GPA=1.0 }
            };
            // Club collection
            IList<StudentClubs> studentClubList = new List<StudentClubs>() {
            new StudentClubs() {StudentID=1, ClubName="Photography" },
            new StudentClubs() {StudentID=1, ClubName="Game" },
            new StudentClubs() {StudentID=2, ClubName="Game" },
            new StudentClubs() {StudentID=5, ClubName="Photography" },
            new StudentClubs() {StudentID=6, ClubName="Game" },
            new StudentClubs() {StudentID=7, ClubName="Photography" },
            new StudentClubs() {StudentID=3, ClubName="PTK" },
        };
            var groupByGPA = studentGPAList
                .OrderBy(g => g.GPA)
                .GroupBy(g => g.GPA)
                .ToList();
            Console.ForegroundColor = ConsoleColor.Gray; //Color Foreground changes for visual clarity between queries.
            foreach (var group in groupByGPA)
            {
                Console.WriteLine($"GPA: {group.Key}");
                Console.WriteLine("Student IDs: " + string.Join(", ", group.Select(s => s.StudentID)));
                Console.WriteLine();
            }
            Console.WriteLine();
            var groupByClub = studentClubList
                .OrderBy(c => c.ClubName)
                .GroupBy(c => c.ClubName)
                .ToList();
            Console.ForegroundColor = ConsoleColor.Blue;
            foreach (var group in groupByClub)
            {
                Console.WriteLine($"Club: {group.Key}");
                Console.WriteLine("Student IDs: " + string.Join(", ", group.Select(s => s.StudentID)));
                Console.WriteLine();
            }

            Console.WriteLine();

            var studentGradeRangeCount = studentGPAList.Count(g => g.GPA >= 2.5 && g.GPA <= 4.0);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Number of students with GPA between 2.5 and 4.0: {studentGradeRangeCount}");
            Console.WriteLine();

            double averageTuition = studentList.Average(s => s.Tuition);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Average tuition of all students: {averageTuition:C}");
            Console.WriteLine();

            
            double maxTuition = studentList.Max(s => s.Tuition);
            Console.ForegroundColor = ConsoleColor.Red;
            foreach (var student in studentList)
            {
                if (student.Tuition == maxTuition)
                {
                    Console.WriteLine($"Student Name: {student.StudentName}");
                    Console.WriteLine($"Major: {student.Major}");
                    Console.WriteLine($"Tuition: {student.Tuition:C}");
                    Console.WriteLine();
                }
            }
            Console.WriteLine();

            var studentWithGPA = studentList
            .Join(studentGPAList,                   
          student => student.StudentID,     
          gpa => gpa.StudentID,             
          (student, gpa) => new             
          {
              student.StudentName,
              student.Major,
              gpa.GPA
          });
            Console.ForegroundColor = ConsoleColor.Magenta;
            foreach (var s in studentWithGPA)
            {
                Console.WriteLine($"Name: {s.StudentName}, Major: {s.Major}, GPA: {s.GPA}");
            }

            var gameClubStudents = studentList
            .Join(studentClubList,                   
          student => student.StudentID,     
          club => club.StudentID,           
          (student, club) => new
          {
              student.StudentName,
              club.ClubName
          })
            .Where(x => x.ClubName == "Game")      
            .Select(x => x.StudentName);
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            foreach (var name in gameClubStudents)
            {
                Console.WriteLine($"{name} is in the Game club.");
            }
            Console.ForegroundColor = ConsoleColor.Gray;
        }
    }
}