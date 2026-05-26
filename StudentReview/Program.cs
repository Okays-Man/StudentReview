using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using StackExchange.Redis;
using StudentReview.Caching;
using StudentReview.Data;
using StudentReview.Middlewares;
using StudentReview.Repositories.Implementation;
using StudentReview.Repositories.Interface;
using StudentReview.Services;
using StudentReview.Services.Implementation;
using StudentReview.Settings;
using System.Threading.RateLimiting;

const string logTemplate = "[{Timestamp:HH:mm:ss} {Level:u3}] [{CorrelationId}] {Message:lj}{NewLine}{Exception}";

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: logTemplate)
    .WriteTo.File("logs/startup-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 2, outputTemplate: logTemplate)
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console(outputTemplate: logTemplate)
        .WriteTo.File("logs/info-.txt",
            restrictedToMinimumLevel: LogEventLevel.Information,
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 2,
            outputTemplate: logTemplate)
        .WriteTo.File("logs/warning-.txt",
            restrictedToMinimumLevel: LogEventLevel.Warning,
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 7,
            outputTemplate: logTemplate)
        .WriteTo.File("logs/error-.txt",
            restrictedToMinimumLevel: LogEventLevel.Error,
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 90,
            outputTemplate: logTemplate),
        preserveStaticLogger: builder.Environment.IsEnvironment("Testing"));

    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Required database connection string 'DefaultConnection' is missing from configuration.");

    var redisConnectionString = builder.Configuration.GetConnectionString("RedisCache")
        ?? throw new InvalidOperationException("Required Redis connection string 'RedisCache' is missing from configuration.");

    if (builder.Environment.IsEnvironment("Testing"))
    {
        builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
    }
    else
    {
        builder.Services.AddDbContextPool<AppDbContext>(options => options.UseSqlServer(connectionString));
    }

    builder.Services.AddStackExchangeRedisCache(options => { options.Configuration = redisConnectionString; });

    builder.Services.AddSingleton<Lazy<IConnectionMultiplexer>>(sp =>
    {
        return new Lazy<IConnectionMultiplexer>(() =>
        {
            var options = ConfigurationOptions.Parse(redisConnectionString);
            options.AbortOnConnectFail = false;
            options.ConnectTimeout = 3000;
            return ConnectionMultiplexer.Connect(options);
        });
    });

    builder.Services.AddSingleton<ICacheService, RedisCacheService>();
    builder.Services.Configure<LLMStudioSettings>(builder.Configuration.GetSection("LLMStudioSettings"));

    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        options.KnownNetworks.Clear();
        options.KnownProxies.Clear();
    });

    builder.Services.AddRateLimiter(options =>
    {
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        {
            var clientIp = context.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                           ?? context.Connection.RemoteIpAddress?.ToString()
                           ?? "unknown";

            return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: clientIp,
                factory: partition => new FixedWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = 100,
                    Window = TimeSpan.FromMinutes(1)
                });
        });

        options.OnRejected = async (context, token) =>
        {
            context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.HttpContext.Response.ContentType = "text/plain";
            await context.HttpContext.Response.WriteAsync("Too many requests. Please try again later.", token);
        };
    });

    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
    builder.Services.AddScoped<IStudentRepository, StudentRepository>();
    builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
    builder.Services.AddScoped<IResultRepository, ResultRepository>();
    builder.Services.AddScoped<IClassRepository, ClassRepository>();
    builder.Services.AddScoped<ITermRepository, TermRepository>();

    builder.Services.AddScoped<IStudentService, StudentService>();
    builder.Services.AddScoped<ISubjectService, SubjectService>();
    builder.Services.AddScoped<IDashboardService, DashboardService>();
    builder.Services.AddScoped<IResultService, ResultService>();
    builder.Services.AddScoped<IClassService, ClassService>();
    builder.Services.AddScoped<ITermService, TermService>();

    builder.Services.AddHttpClient<IAIService, LLMStudioAIService>();

    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    builder.Services.AddControllersWithViews();

    var app = builder.Build();

    app.UseMiddleware<CorrelationIdMiddleware>();

    app.UseExceptionHandler("/Home/Error");
    app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");
    if (!app.Environment.IsDevelopment())
    {
        app.UseHsts();
    }

    app.UseForwardedHeaders();

    app.UseHttpsRedirection();
    app.UseStaticFiles();

    app.UseRouting();

    app.UseRateLimiter();

    app.MapDefaultControllerRoute();

    app.Run();
}
catch (Exception ex) when (
    ex is not OperationCanceledException &&
    ex.GetType().Name != "HostAbortedException" &&
    ex.GetType().Name != "StopTheHostException") 
{
    Log.Fatal(ex, "Host terminated unexpectedly.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }