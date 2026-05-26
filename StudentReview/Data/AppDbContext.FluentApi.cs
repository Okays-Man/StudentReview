using Microsoft.EntityFrameworkCore;
using StudentReview.Models.Entities;

namespace StudentReview.Data
{
    public static class AppDbContextFluentApi
    {
        public static void ApplyApplicationConfigurations(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Class>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<Term>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
                entity.Property(e => e.RollNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.GuardianName).IsRequired().HasMaxLength(150);


                entity.Metadata.FindNavigation(nameof(Student.Results))
                      ?.SetPropertyAccessMode(PropertyAccessMode.Field);

                entity.HasOne(e => e.Class)
                    .WithMany(c => c.Students)
                    .HasForeignKey(e => e.ClassId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Subject>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.FullMarks).HasPrecision(5, 2);
                entity.Property(e => e.PassMarks).HasPrecision(5, 2);

                entity.Metadata.FindNavigation(nameof(Subject.SubjectMarks))
                      ?.SetPropertyAccessMode(PropertyAccessMode.Field);
            });

            modelBuilder.Entity<Result>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ExamType).IsRequired().HasConversion<string>().HasMaxLength(20);
                entity.Property(e => e.TotalMarksObtained).HasPrecision(6, 2);
                entity.Property(e => e.Percentage).HasPrecision(5, 2);
                entity.Property(e => e.OverallRemarks).HasMaxLength(1000);


                entity.Metadata.FindNavigation(nameof(Result.SubjectMarks))
                      ?.SetPropertyAccessMode(PropertyAccessMode.Field);

                entity.HasOne(e => e.Student)
                    .WithMany(s => s.Results)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Term)
                    .WithMany(t => t.Results)
                    .HasForeignKey(e => e.TermId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ResultSubjectMarks>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MarksObtained).HasPrecision(5, 2);
                entity.Property(e => e.SubjectRemarks).HasMaxLength(500);

                entity.HasOne(e => e.Result)
                    .WithMany(r => r.SubjectMarks)
                    .HasForeignKey(e => e.ResultId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Subject)
                    .WithMany(s => s.SubjectMarks)
                    .HasForeignKey(e => e.SubjectId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Result>().Property(e => e.RowVersion).IsRowVersion();
            modelBuilder.Entity<Student>().Property(e => e.RowVersion).IsRowVersion();
            modelBuilder.Entity<Class>().Property(e => e.RowVersion).IsRowVersion();
            modelBuilder.Entity<Term>().Property(e => e.RowVersion).IsRowVersion();
            modelBuilder.Entity<Subject>().Property(e => e.RowVersion).IsRowVersion();
        }
    }
}