using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studenty2
{
    public class Department
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int? FacultyId { get; set; }

        public virtual Faculty? Faculty { get; set; }
        public virtual ICollection<Employee>? Employees { get; set; }
    }

}
