using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studenty2
{
    public class Student
    {
        public int Id { get; set; }
        public int RegNumber { get; set; }
        public string Number { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public virtual ICollection<Exam>? Exams { get; set; }
    }
}
