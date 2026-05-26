using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentReview.Data;
using StudentReview.Models.Entities;
using StudentReview.Repositories.Implementation;
using Testcontainers.MsSql;
using Xunit;
using FluentAssertions;

namespace StudentReview.Tests.Repositories
{
    public class SqlServerFixture : IAsyncLifetime
    {
        public MsSqlContainer Container { get; } = new MsSqlBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .Build();

        public async Task InitializeAsync() => await Container.StartAsync();
        public async Task DisposeAsync() => await Container.DisposeAsync();
    }

    public class StudentRepositoryTests : IClassFixture<SqlServerFixture>
    {
        private readonly SqlServerFixture _fixture;
        private readonly DbContextOptions<AppDbContext> _options;

        public StudentRepositoryTests(SqlServerFixture fixture)
        {
            _fixture = fixture;
            var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(_fixture.Container.GetConnectionString())
            {
                InitialCatalog = "StudentReviewRepoTestDb"
            };

            _options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(csb.ConnectionString)
                .Options;
        }

        [Fact]
        public async Task AddAsync_ShouldAddStudentToDatabase()
        {
            using var context = new AppDbContext(_options);
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            var repository = new StudentRepository(context);
            var classId = Guid.NewGuid();

            var testClass = new Class(classId, "Grade 10");
            context.Classes.Add(testClass);
            await context.SaveChangesAsync(default);
            var student = new Student(Guid.NewGuid(), "Aashish Neupane", "S100", classId, "Test Guardian");
            await repository.AddAsync(student, default);
            await context.SaveChangesAsync(default);

            using var assertContext = new AppDbContext(_options);
            var savedStudent = await assertContext.Students.FindAsync(new object[] { student.Id }, default);

            savedStudent.Should().NotBeNull();
            savedStudent!.Name.Should().Be("Aashish Neupane");
            savedStudent.RollNumber.Should().Be("S100");
            savedStudent.ClassId.Should().Be(classId);
            savedStudent.RowVersion.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllRegisteredStudents()
        {
            using var context = new AppDbContext(_options);
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            var classId = Guid.NewGuid();
            var testClass = new Class(classId, "Grade 10");
            context.Classes.Add(testClass);

            context.Students.AddRange(
                new Student(Guid.NewGuid(), "Aarav Sharma", "S001", classId, "Test Guardian"),
                new Student(Guid.NewGuid(), "Bipana Thapa", "S002", classId, "Test Guardian")
            );
            await context.SaveChangesAsync(default);

            var repository = new StudentRepository(context);
            var result = await repository.GetAllAsync(default);

            result.Should().HaveCount(7);
            result.Should().Contain(s => s.Name == "Aarav Sharma");
        }
    }
}