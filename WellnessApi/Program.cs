using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;
using WellnessApi.Data;
using WellnessApi.Models;
using WellnessApi.Services;
using Microsoft.AspNetCore.Authentication;
using System.Text;
using Serilog;
using WellnessApi.Interface;
using Microsoft.AspNetCore.Identity;
using WellnessApi.Dtos;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

// Validate JWT configuration keys
var validAudience = builder.Configuration["JWT:ValidAudience"];
var validIssuer = builder.Configuration["JWT:ValidIssuer"];
var secretKey = builder.Configuration["JWT:Secret"];

if (string.IsNullOrEmpty(validAudience))
    throw new Exception("JWT:ValidAudience is missing from configuration.");

if (string.IsNullOrEmpty(validIssuer))
    throw new Exception("JWT:ValidIssuer is missing from configuration.");

if (string.IsNullOrEmpty(secretKey))
    throw new Exception("JWT:Secret is missing from configuration.");

// Presentation Layer
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);
// Data Access Layer
builder.Services.AddDbContext<WellnessDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
    .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

builder.Services.AddIdentity<User, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<WellnessDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IChallengeService, ChallengeService>();

// Application Layer
builder.Services.AddStackExchangeRedisCache(options => { options.Configuration = "localhost:6379"; });

builder.Services.AddSingleton<IConnection>(provider =>
{
    var factory = new ConnectionFactory
    {
        HostName = "localhost",
        Port = 5672,
        UserName = "guest",
        Password = "guest",
        AutomaticRecoveryEnabled = true
    };

    int maxRetries = 5;
    int retryDelayMs = 10000;

    for (int retry = 0; retry < maxRetries; retry++)
    {
        try
        {
            Console.WriteLine($"Attempting to connect to RabbitMQ (Attempt {retry + 1}/{maxRetries})...");
            var connection = factory.CreateConnection();
            Console.WriteLine("Successfully connected to RabbitMQ.");
            return connection;
        }
        catch (BrokerUnreachableException ex)
        {
            Console.WriteLine($"RabbitMQ connection failed (Attempt {retry + 1}/{maxRetries}): {ex.Message}");
            Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
            if (retry == maxRetries - 1) throw;
            Thread.Sleep(retryDelayMs);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error connecting to RabbitMQ (Attempt {retry + 1}/{maxRetries}): {ex.Message}");
            if (retry == maxRetries - 1) throw;
            Thread.Sleep(retryDelayMs);
        }
    }

    throw new Exception("Failed to connect to RabbitMQ after maximum retries.");
});

builder.Services.AddHostedService<ProgressBackgroundService>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidAudience = validAudience,
        ValidIssuer = validIssuer,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization();

// Development Tools
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

/*using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<WellnessDbContext>();

    // Seed Challenges if not exists
    if (!context.Challenges.Any(c => c.ChallengeId == Guid.Parse("01997a89-578d-7527-9526-f3c3ed34cd67")))
    {
        context.Challenges.Add(new Challenges
        {
            ChallengeId = Guid.Parse("01997a89-578d-7527-9526-f3c3ed34cd67"),
            Name = "Test Challenge",
            StartDate = DateTime.UtcNow.AddDays(-1),
            EndDate = DateTime.UtcNow.AddDays(1),
            Goal = ""
        });
    }

    // Seed Participants if not exists
    if (!context.Participants.Any(p => p.ParticipantId == Guid.Parse("550e8400-e29b-41d4-a716-446655440000")))
    {
        context.Participants.Add(new Participants
        {
            ParticipantId = Guid.Parse("550e8400-e29b-41d4-a716-446655440000"),
            Username = "testuser",
            FirstName = "Test",
            LastName = "User"
        });
    }

    context.SaveChanges();
}*/

//if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
// app.UseHttpsRedirection(); // Uncomment if using HTTPS

app.MapControllers();

app.Run();
