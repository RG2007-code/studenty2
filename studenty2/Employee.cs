using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studenty2
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int? PositionId { get; set; }
        public decimal Salary { get; set; }
        public int? ExperienceId { get; set; }
        public int? RankId { get; set; }
        public int? DegreeId { get; set; }
        public int? DepartmentId { get; set; }

        public virtual Position? Position { get; set; }
        public virtual Experience? Experience { get; set; }
        public virtual Rank? Rank { get; set; }
        public virtual Degree? Degree { get; set; }
        public virtual Department? Department { get; set; }
    }
}
