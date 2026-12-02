using SarTike.Database;
using SarTike.Database.Entities;
using SarTike.Domain;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddDomain();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseCors("DevCors");

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Use EnsureCreated() for the demo because SQLite has limited ALTER TABLE migration support.
    // If the schema changes (e.g. adding TblAuditLog.Sequence), delete any stale *.db file first.
    db.Database.EnsureCreated();

    if (!db.People.Any())
    {
        db.People.AddRange(
            new TblPerson { Id = IdGenerator.NewId(), Name = "ဦးမောင်မောင်", MobileNo = "09-111-222-001" },
            new TblPerson { Id = IdGenerator.NewId(), Name = "မမေ", MobileNo = "09-111-222-002" },
            new TblPerson { Id = IdGenerator.NewId(), Name = "ကိုအောင်ကျော်", MobileNo = "09-111-222-003" },
            new TblPerson { Id = IdGenerator.NewId(), Name = "မအေးအေး", MobileNo = "09-111-222-004" });
        db.SaveChanges();
    }
}

app.MapControllers();

app.Run();

public partial class Program;
