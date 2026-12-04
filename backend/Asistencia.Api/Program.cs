using Asistencia_BusinessLayer.Services;
using Asistencia_DataAccessLayer.Data;
using Asistencia_DataAccessLayer.Repositories;
using Asistencia_PresentationLayer.Seed;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);



//RECORRIDO:
// user posts / updates  (ej:  asistencia diaria update by preceptor)
//Browser  ->  Controller  ->  Service  ->  Repository  ->  DbContext  ->  PostgreSQL
//
//user makes request (ej get all chabones de 3er año)
//Browser  <-  (DTO)  <-  Controller  <-  Service  <---------------------PostgreSQL


//DAL -> BL -> PL.      NO SE TOCANNNNNNN

// Add services to the container.
//inyec de dependencias
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// coso base de datos
builder.Services.AddDbContext<AsistenciaDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Asistencia"))
    );






// MAPA DE DEPENDENCIAS 
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
//conecto la interfaz con la clase implementada en sí (y todos los referentes usan la interfaz)
builder.Services.AddScoped<IMateriaService, MateriaService>();

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

builder.Services.AddScoped<IPasswordService, PasswordService>();





//presentacion usa Negocio.  Negocio usa Datos. Dto es contrato entre controller y service (traductor de BL y PL) y service hace DTO usando REPO (DAL)




var app = builder.Build();
UsuariosIniciales.Crear(app.Services, app.Configuration);
//init users superiores, solo si no están hechos ya


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
  app.MapOpenApi();

  app.UseSwaggerUI(options =>
  {
    options.SwaggerEndpoint("/openapi/v1.json", "Asistencia API v1");
  });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
