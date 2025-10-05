using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqDay12
{
    internal class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int DeptId { get; set; }
        public Course(int id, string name, int deptId)
        {
            Id = id;
            Name = name;
            DeptId = deptId;
        }
    }
}
