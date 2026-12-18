using System.Text;
using Asistencia_BusinessLayer;
using Asistencia_BusinessLayer.Services;
using Asistencia_DataAccessLayer.Data;
using Asistencia_DataAccessLayer.Repositories;
using Asistencia_PresentationLayer.Seed;
using Asistencia_PresentationLayer.Swagger;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Asistencia_DataAccessLayer.Models;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;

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
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddHealthChecks();

string[] frontendOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
if (frontendOrigins.Length == 0)
{
    throw new InvalidOperationException("Configure Cors:AllowedOrigins con los orígenes permitidos del frontend.");
}

string? cookieSameSiteValue = builder.Configuration["Auth:CookieSameSite"];
if (!Enum.TryParse(cookieSameSiteValue, ignoreCase: true, out SameSiteMode cookieSameSite)
    || cookieSameSite is not SameSiteMode.Lax and not SameSiteMode.None)
{
    throw new InvalidOperationException("Configure Auth:CookieSameSite como Lax o None.");
}

builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
    policy.WithOrigins(frontendOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

builder.Services.AddOpenApi(options => {
  options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});  //para el coso de Auth


// coso base de datos
var connectionString = builder.Configuration.GetConnectionString("Asistencia");
var dbPassword = builder.Configuration["DB_PASSWORD"];
if (!string.IsNullOrWhiteSpace(dbPassword))
{
    var connectionBuilder = new Npgsql.NpgsqlConnectionStringBuilder(connectionString)
    {
        Password = dbPassword
    };
    connectionString = connectionBuilder.ConnectionString;
}

builder.Services.AddDbContext<AsistenciaDbContext>(options =>
    options.UseNpgsql(connectionString)
    );

builder.Services.AddIdentity<Usuario, RolIdentity>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
})
    .AddEntityFrameworkStores<AsistenciaDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddScoped<IPasswordHasher<Usuario>, MigratingPasswordHasher>();

//config token (viene de secrets) y si tan secreto es pq esta aca?
string? jwtKey = builder.Configuration["Jwt:Key"];
string? jwtIssuer = builder.Configuration["Jwt:Issuer"];
string? jwtAudience = builder.Configuration["Jwt:Audience"];
string? jwtHoras = builder.Configuration["Jwt:HorasValidez"];

if (jwtKey == null || jwtIssuer == null || jwtAudience == null || jwtHoras == null) {
  throw new InvalidOperationException("Faltan los datos de la sección Jwt en los secretos.");
}

JwtSettings jwtSettings = new JwtSettings();
jwtSettings.Key = jwtKey;
jwtSettings.Issuer = jwtIssuer;
jwtSettings.Audience = jwtAudience;
jwtSettings.HorasValidez = int.Parse(jwtHoras);

builder.Services.AddSingleton(jwtSettings);

// Autenticación con JWT (toooooodo el choclo)
byte[] claveBytes = Encoding.UTF8.GetBytes(jwtSettings.Key);
SymmetricSecurityKey claveFirma = new SymmetricSecurityKey(claveBytes);

builder.Services.AddAuthentication(options =>
    {
      options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
      options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
      options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options => {
      options.MapInboundClaims = false;
      options.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = claveFirma,
        ClockSkew = TimeSpan.Zero,
        NameClaimType = "sub",
        RoleClaimType = "role"
      };
      options.Events = new JwtBearerEvents
      {
        OnMessageReceived = context =>
        {
          if (string.IsNullOrEmpty(context.Request.Headers.Authorization)
              && context.Request.Cookies.TryGetValue("access_token", out string? cookieToken))
          {
            context.Token = cookieToken;
          }

          return Task.CompletedTask;
        }
      };
    });

builder.Services.AddAuthorization();









// MAPA DE DEPENDENCIAS 
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
//conecto la interfaz con la clase implementada en sí (y todos los referentes usan la interfaz)


builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddScoped<IDocenteRepository, DocenteRepository>();
builder.Services.AddScoped<IDocenteService, DocenteService>();

builder.Services.AddScoped<IAlumnoRepository, AlumnoRepository>();
builder.Services.AddScoped<IAlumnoService, AlumnoService>();

builder.Services.AddScoped<IMateriaService, MateriaService>();

builder.Services.AddScoped<IAsignacionMateriaRepository, AsignacionMateriaRepository>();
builder.Services.AddScoped<IAsignacionMateriaService, AsignacionMateriaService>();





//presentacion usa Negocio.  Negocio usa Datos. Dto es contrato entre controller y service (traductor de BL y PL) y service hace DTO usando REPO (DAL)




builder.Services.AddScoped<IAsistenciaRepository, AsistenciaRepository>();
builder.Services.AddScoped<IAsistenciaService, AsistenciaService>();
builder.Services.AddScoped<IRelojService, RelojService>();
builder.Services.AddScoped<IReportesService, ReportesService>();
var app = builder.Build();

if (string.Equals(app.Configuration["Database:MigrateOnStartup"], "true", StringComparison.OrdinalIgnoreCase))
{
  using var scope = app.Services.CreateScope();
  scope.ServiceProvider.GetRequiredService<AsistenciaDbContext>().Database.Migrate();
}

await UsuariosIniciales.CrearAsync(app.Services, app.Configuration);
//init users superiores, solo si no están hechos ya


// Configure the HTTP request pipeline.
var forwardedHeadersOptions = new ForwardedHeadersOptions
{
  ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedHeadersOptions.KnownIPNetworks.Clear();
forwardedHeadersOptions.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedHeadersOptions);

app.UseExceptionHandler(errorApp => errorApp.Run(async context => {
  Exception? exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
  app.Logger.LogError(exception, "Unhandled exception while processing {Method} {Path}", context.Request.Method, context.Request.Path);

  await Results.Problem(
      statusCode: StatusCodes.Status500InternalServerError,
      title: "An unexpected error occurred.",
      detail: app.Environment.IsDevelopment() ? exception?.Message : "An unexpected error occurred.")
    .ExecuteAsync(context);
}));

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
  OnPrepareResponse = context =>
  {
    string fileName = Path.GetFileName(context.File.Name);
    if (fileName.Equals("index.html", StringComparison.OrdinalIgnoreCase)
        || fileName.Equals("sw.js", StringComparison.OrdinalIgnoreCase))
    {
      context.Context.Response.Headers.CacheControl = "no-cache";
    }
  }
});

app.MapOpenApi();

app.UseSwaggerUI(options =>
{
  options.SwaggerEndpoint("/openapi/v1.json", "Asistencia API v1");
});

var allowedOrigins = new HashSet<string>(frontendOrigins, StringComparer.OrdinalIgnoreCase);
app.Use(async (context, next) =>
{
  string method = context.Request.Method;
  if ((HttpMethods.IsPost(method) || HttpMethods.IsPut(method) || HttpMethods.IsPatch(method) || HttpMethods.IsDelete(method))
      && context.Request.Headers.TryGetValue("Origin", out var originHeader))
  {
    string originValue = originHeader.ToString();
    bool sameOrigin = Uri.TryCreate(originValue, UriKind.Absolute, out Uri? originUri)
        && string.Equals(originUri.Scheme, context.Request.Scheme, StringComparison.OrdinalIgnoreCase)
        && string.Equals(originUri.Host, context.Request.Host.Host, StringComparison.OrdinalIgnoreCase)
        && originUri.Port == (context.Request.Host.Port ?? (context.Request.IsHttps ? 443 : 80));

    if (!sameOrigin && !allowedOrigins.Contains(originValue))
    {
      app.Logger.LogWarning(
          "Rejected cross-origin write request from {Origin} to {Method} {Path}",
          originValue,
          method,
          context.Request.Path);
      context.Response.StatusCode = StatusCodes.Status403Forbidden;
      return;
    }
  }

  await next();
});

app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Text("ok")).AllowAnonymous();
app.MapFallback("/api/{**path}", () => Results.Problem(statusCode: StatusCodes.Status404NotFound));
app.MapFallbackToFile("index.html");

app.Run();
