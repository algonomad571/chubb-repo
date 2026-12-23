using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpAdvancedExercises
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int CourseId { get; set; }
    }

    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>
            {
                new Student { StudentId = 101, Name = "Rahul", CourseId = 1 },
                new Student { StudentId = 102, Name = "Priya", CourseId = 2 },
                new Student { StudentId = 103, Name = "Amit", CourseId = 1 },
                new Student { StudentId = 104, Name = "Sneha", CourseId = 3 },
                new Student { StudentId = 105, Name = "Kiran", CourseId = 5 }
            };

            List<Course> courses = new List<Course>
            {
                new Course { CourseId = 1, CourseName = "C#" },
                new Course { CourseId = 2, CourseName = "Angular" },
                new Course { CourseId = 3, CourseName = "SQL" },
                new Course { CourseId = 4, CourseName = "Python" }
            };

            // 1. Inner join to display student names and course names
            Console.WriteLine("1. Inner Join (Students with matching courses):");
            var innerJoin = from s in students
                            join c in courses on s.CourseId equals c.CourseId
                            select new { s.Name, c.CourseName };

            foreach (var item in innerJoin)
            {
                Console.WriteLine($"   {item.Name} - {item.CourseName}");
            }

            // 2 & 3. Left join to display all students, showing "Not Assigned" if no course matches
            Console.WriteLine("\n2 & 3. Left Join (All students):");
            var leftJoin = from s in students
                           join c in courses on s.CourseId equals c.CourseId into courseGroup
                           from c in courseGroup.DefaultIfEmpty()
                           select new
                           {
                               s.Name,
                               CourseName = c != null ? c.CourseName : "Not Assigned"
                           };

            foreach (var item in leftJoin)
            {
                Console.WriteLine($"   {item.Name} - {item.CourseName}");
            }

            // 4. Group students by CourseId and display the student count
            Console.WriteLine("\n4. Student count grouped by CourseId:");
            var groupedByCourse = students.GroupBy(s => s.CourseId);
            foreach (var group in groupedByCourse)
            {
                Console.WriteLine($"   CourseId {group.Key}: {group.Count()} student(s)");
            }
        }
    }
}