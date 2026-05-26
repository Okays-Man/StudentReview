using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentReview.Data;
using StudentReview.Models.Entities;
using StudentReview.Tests.Integration; 
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace StudentReview.Tests.Integrations
{
    public class ConcurrencyTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public ConcurrencyTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task SavingConcurrently_OnSameStudentEntity_ThrowsDbUpdateConcurrencyException()
        {
            Guid studentId = Guid.NewGuid();
            Guid classId = Guid.Parse("c1c1c1c1-c1c1-c1c1-c1c1-c1c1c1c1c111");

            using (var setupScope = _factory.Services.CreateScope())
            {
                var dbContext = setupScope.ServiceProvider.GetRequiredService<AppDbContext>();
                await dbContext.Database.EnsureCreatedAsync();

                var newStudent = new Student(studentId, "Original Name", "S999", classId, "Test Guardian");
                dbContext.Students.Add(newStudent);
                await dbContext.SaveChangesAsync();
            }

            using var scope1 = _factory.Services.CreateScope();
            using var scope2 = _factory.Services.CreateScope();

            var db1 = scope1.ServiceProvider.GetRequiredService<AppDbContext>();
            var db2 = scope2.ServiceProvider.GetRequiredService<AppDbContext>();

            var studentSnapshot1 = await db1.Students.FindAsync(studentId);
            var studentSnapshot2 = await db2.Students.FindAsync(studentId);

            studentSnapshot1.Should().NotBeNull();
            studentSnapshot2.Should().NotBeNull();

            studentSnapshot1!.UpdateDetails("Name By Admin One", "S999", classId, "Guardian By Admin One");
            await db1.SaveChangesAsync();
            studentSnapshot2!.UpdateDetails("Name By Admin Two", "S999", classId, "Guardian By Admin Two");
            Func<Task> act = async () => await db2.SaveChangesAsync();
            await act.Should().ThrowAsync<DbUpdateConcurrencyException>();
        }
    }
}