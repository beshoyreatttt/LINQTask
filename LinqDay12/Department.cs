using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqDay12
{
    internal class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Course> Courses { get; set; }

        public Department(int id, string name, List<Course> courses)
        {
            Id = id;
            Name = name;
            Courses = courses;
        }

    }
}
