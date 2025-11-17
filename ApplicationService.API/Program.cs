using Microsoft.EntityFrameworkCore;
using ApplicationService.Infrastructure.Data;
using ApplicationService.Domain.Interfaces;
using ApplicationService.Infrastructure.Repositories;
using ApplicationService.Application.Services;
using ApplicationService.Infrastructure.Messaging;
using ApplicationService.Infrastructure.Services;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// DbContext
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(config.GetConnectionString("DefaultConnection")));

// Repositories & UoW
builder.Services.AddScoped<IJobNotificationRepository, JobNotificationRepository>();
builder.Services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


// Application services
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IJobApplicationService, JobApplicationService>();

// Event publisher
builder.Services.AddScoped<IApplicationEventPublisher, EventPublisher>();

// MassTransit (consumers + publisher)
builder.Services.AddMassTransit(x =>
{
    // Add consumer for JobPosted (existing)
    x.AddConsumer<JobPostedEventConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(config["RabbitMQ:Host"] ?? "localhost", "/", h =>
        {
            h.Username(config["RabbitMQ:Username"] ?? "guest");
            h.Password(config["RabbitMQ:Password"] ?? "guest");
        });

        // consumer endpoint for job posted events
        cfg.ReceiveEndpoint("job_posted_queue", e =>
        {
            e.ConfigureConsumer<JobPostedEventConsumer>(context);
        });

        // We don't need a special endpoint to publish JobApplicationSubmittedEvent;
        // publishing uses exchange based on message type and any interested consumer will receive it.
    });
});

// JWT Authentication (must match EmployeeService config)
var jwtKey = config["Jwt:Key"] ?? throw new InvalidOperationException("JWT key missing");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = config["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = config["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true
        };
    });

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// auto-migrate (dev)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();
