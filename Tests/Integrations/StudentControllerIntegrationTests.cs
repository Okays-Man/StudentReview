// ===== StudentReview/Tests/Integrations/StudentControllerIntegrationTests.cs =====
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using StudentReview.Data;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Testcontainers.MsSql;
using System;

namespace StudentReview.Tests.Integration
{
    public class StudentControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public StudentControllerIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task StudentIndex_ReturnsSuccessStatusCode_AndHtmlContent()
        {
            using (var scope = _factory.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await dbContext.Database.EnsureCreatedAsync();
            }

            var client = _factory.CreateClient();
            var response = await client.GetAsync("/Student/Index");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("Student Registry");
        }
    }

    public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private readonly MsSqlContainer _dbContainer = new MsSqlBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .Build();

        public async Task InitializeAsync() => await _dbContainer.StartAsync();

        public new async Task DisposeAsync() => await _dbContainer.DisposeAsync();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureTestServices(services =>
            {
                var descriptorsToRemove = services.Where(d =>
                    d.ServiceType == typeof(AppDbContext) ||
                    d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                    d.ServiceType == typeof(DbContextOptions)).ToList();

                foreach (var descriptor in descriptorsToRemove) services.Remove(descriptor);

                services.AddDbContext<AppDbContext>(options =>
                {
                    var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(_dbContainer.GetConnectionString())
                    {
                        InitialCatalog = "StudentReviewIntegrationTestDb"
                    };
                    options.UseSqlServer(csb.ConnectionString);
                });

                var redisDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(Lazy<IConnectionMultiplexer>));
                if (redisDescriptor != null) services.Remove(redisDescriptor);

                var cacheDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IDistributedCache));
                if (cacheDescriptor != null) services.Remove(cacheDescriptor);

                services.AddDistributedMemoryCache();
            });
        }
    }
}