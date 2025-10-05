using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqDay12
{
    internal class SampleData
    {
        public static List<Course> Courses = new List<Course>
        {
                new Course(1, "Programming Fundamentals",1),
                new Course(2, "Data Structures",1),
                new Course(3, "Algorithms",1),
                new Course(4, "Database Systems",1),
                new Course(5, "Networking Basics", 2),
                new Course(6, "System Administration", 2),
                new Course(7, "Information Security", 2),
                new Course(8, "Calculus I", 3),
                new Course(9, "Linear Algebra", 3),
                new Course(10, "Statistics", 3)

        };
        public static List<Course> csCourses = new List<Course>
            {
                new Course(1, "Programming Fundamentals",1),
                new Course(2, "Data Structures",1),
                new Course(3, "Algorithms",1),
                new Course(4, "Database Systems",1)
            };

        public static List<Course> itCourses = new List<Course>
            {
                new Course(5, "Networking Basics", 2),
                new Course(6, "System Administration", 2),
                new Course(7, "Information Security", 2)
            };

        public static List<Course> mathCourses = new List<Course>
            {
                new Course(8, "Calculus I", 3),
                new Course(9, "Linear Algebra", 3),
                new Course(10, "Statistics", 3)
            };

        public static Department csDept = new Department(1, "Computer Science", csCourses);
        public static Department itDept = new Department(2, "Information Technology", itCourses);
        public static Department mathDept = new Department(3, "Mathematics", mathCourses);

        public static List<Student> students = new List<Student>
            {
                new Student(1, "Ali", 20, csDept),
                new Student(2, "Sara", 22, csDept),
                new Student(3, "Mina", 19, itDept),
                new Student(4, "Omar", 23, itDept),
                new Student(5, "Laila", 21, mathDept),
                new Student(6, "Ahmed", 24, mathDept),
                new Student(7, "Noor", 20, csDept),
                new Student(8, "Youssef", 25, itDept),
                new Student(9, "Hanan", 22, mathDept)
            };
    }
}
