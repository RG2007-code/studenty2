using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studenty2
{
    public class Exam
    {
        public int Id { get; set; }
        public string Date { get; set; } = string.Empty;
        public int Code { get; set; }
        public int? RegNumber { get; set; }
        public int? TabNumber { get; set; }
        public string Auditorium { get; set; } = string.Empty;
        public int? Grade { get; set; }


        public virtual Student? Student { get; set; }
    }
}
