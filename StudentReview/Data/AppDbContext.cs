using Microsoft.EntityFrameworkCore;
using StudentReview.Models.Entities;

namespace StudentReview.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<Result> Results => Set<Result>();
        public DbSet<ResultSubjectMarks> ResultSubjectMarks => Set<ResultSubjectMarks>();
        public DbSet<Class> Classes => Set<Class>();
        public DbSet<Term> Terms => Set<Term>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyApplicationConfigurations();
            modelBuilder.ApplySeedData();
        }
    }
}