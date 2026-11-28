using Microsoft.EntityFrameworkCore;
using Asistencia_DataAccessLayer.Data;
var builder = WebApplication.CreateBuilder(args);



//RECORRIDO:
// user posts / updates  (ej:  asistencia diaria update by preceptor)
//Browser  ->  Controller  ->  Service  ->  Repository  ->  DbContext  ->  PostgreSQL
//
//user makes request (ej get all chabones de 3er año)
//Browser  <-  (DTO)  <-  Controller  <-  Service  <---------------------PostgreSQL


//DAL -> BL -> PL.      NO SE TOCANNNNNNN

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
