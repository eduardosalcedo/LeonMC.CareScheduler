using System.Text.Json.Serialization;
using LeonMC.CareScheduler.Api.Data;
using LeonMC.CareScheduler.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// NOTE (training exercise): EF Core's navigation fixup wires Appointment.Provider and
// Provider.Appointments to each other automatically, which creates a cycle for the JSON
// serializer (Appointment -> Provider -> Appointments -> Appointment -> ...).
// IgnoreCycles is the quick fix; a more production-ready approach is returning DTOs
// instead of EF entities directly from controllers -- a good candidate refactor task.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<CareSchedulerContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<ReportingService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CareSchedulerContext>();
    context.Database.EnsureCreated();
    SeedData.EnsureSeeded(context);
}

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Exposed for WebApplicationFactory-based integration tests.
public partial class Program { }
