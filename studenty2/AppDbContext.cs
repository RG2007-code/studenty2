using Microsoft.EntityFrameworkCore;

namespace studenty2
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Discipline> Disciplines { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Rank> Ranks { get; set; }
        public DbSet<Degree> Degrees { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Exam> Exams { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=WIN-DMNI44G11QU\\SQLEXPRESS;Database=bd_uchebnaiya2;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
        }
    }
}