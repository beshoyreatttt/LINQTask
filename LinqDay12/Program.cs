using System.Xml.Linq;

namespace LinqDay12
{
    public class Program
    {
        public static void Main()
        {
            //1- Display all student names.
            //var StudentNames = SampleData.students.Select(x => x.Name);
            //foreach (var item in StudentNames)
            //{
            //    Console.WriteLine(item);
            //}
            //==========================

            //2- Find all students who belong to the specific department.
            //foreach (var item in SampleData.students)
            //{
            //    Console.WriteLine($"{item.Name} , {item.Department.Name}");
            //}
            //==========================

            //3-Find all students whose age is greater than 21.

            //var studentsMoreThan21 = SampleData.students.Where(x => x.Age > 21);
            //foreach (var item in studentsMoreThan21)
            //{
            //    Console.WriteLine($"name : {item.Name}\t age {item.Age}");
            //}
            //==========================

            //4-List each student with their department name.
            //var groups = SampleData.students.GroupBy(x => x.Department);
            //foreach (var items in groups) 
            //{
            //    foreach (var group in items)
            //    {
            //        Console.WriteLine($"student Name:{group.Name}\t@ Department {group.Department.Name}");
            //    }
            //    Console.WriteLine("=================");
            //}
            //===========================

            //5-Display all students sorted by Age ascending.
            //6-Then sort students by Department name, then Student name

            //var studentSorting = SampleData.students
            //    .OrderBy(x => x.Age)
            //    .ThenBy(x=> x.Department.Name)
            //    .ThenBy(x => x.Name);
            //foreach (var item in studentSorting)
            //{
            //    Console.WriteLine($"{item.Name} => {item.Age} => {item.Department.Name}");
            //}

            //===========================

            //7-Display student names with their ages in the format:
            //"Name: Ali, Age: 20".

            //var anonymousObj = SampleData.students.Select(x => new {Name = x.Name,Age = x.Age });
            //foreach (var item in anonymousObj)
            //{
            //    Console.WriteLine($"{item.Name} => {item.Age}");
            //}

            //============================

            //8-Find the average age of all students.

            //var studentsAvg = SampleData.students.Average(x => x.Age);
            //Console.WriteLine(studentsAvg);

            //============================

            //9-Count how many students are in each department.

            //var countEachStudInDept = SampleData.students
            //                           .GroupBy(x => x.Department.Name);
            //foreach (var item in countEachStudInDept)
            //{
            //    Console.WriteLine($"{item.Count()}");
            //}

            //============================
            //10- Group students by Department, and list the students in each group.

            //Group students by Department, and list the students in each group.
            //var groups = SampleData.students.GroupBy(x => x.Department);
            //foreach (var items in groups) 
            //{
            //    foreach (var group in items)
            //    {
            //        Console.WriteLine($"student Name:{group.Name}\t@ Department {group.Department.Name}");
            //    }
            //    Console.WriteLine("=================");
            //}

            //============================

            //11- Group students by Department, and list the students in each group.

            //var minAgeInDept = SampleData.students.GroupBy(x => x.Department)
            //    .Select(x => x.MinBy(x => x.Age));
            //foreach (var item in minAgeInDept)
            //{
            //    Console.WriteLine($"{item.Name} Age {item.Age} Dept {item.Department.Name}");
            //}

            //============================

            //12- Find the oldest student overall.

            //var OldestStudent = SampleData.students.MaxBy(x=> x.Age);
            //Console.WriteLine(OldestStudent.Age);

            //============================

            //13,14-List all courses offered in the department of each student.
            //var studentDeptCourse = SampleData.students
            //    .GroupJoin(SampleData.Courses,
            //    x => x.Department.Id,
            //    y => y.DeptId,
            //    (x, y) => new
            //    {
            //        name = x.Name,
            //        department = x.Department.Name,
            //        courses = y.ToList()
            //    }

            //    );
            //foreach (var groubs in studentDeptCourse)
            //{
            //    Console.WriteLine($"student name : {groubs.name}");
            //    Console.WriteLine($"student Department : {groubs.department}");
            //    Console.WriteLine($"number courses is : {groubs.courses.Count()}");
            //    Console.WriteLine($"courses : ");
            //    foreach (var item in groubs.courses)
            //    {
            //        Console.WriteLine($"-->{item.Name}");

            //    }
            //    Console.WriteLine("======================");
            //}
        }
    }
}