using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Asistencia_DataAccessLayer.Data;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AsistenciaDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Asistencia"))
    );




// Add services to the container.
//inyec de dependencias
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
  app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
