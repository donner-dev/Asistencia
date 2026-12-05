using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Asistencia_PresentationLayer.Swagger;

public class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer {
  public Task TransformAsync(
      OpenApiDocument document,
      OpenApiDocumentTransformerContext context,
      CancellationToken cancellationToken) {
    OpenApiSecurityScheme esquemaBearer = new OpenApiSecurityScheme();
    esquemaBearer.Type = SecuritySchemeType.Http;
    esquemaBearer.Scheme = "bearer";
    esquemaBearer.BearerFormat = "JWT";
    esquemaBearer.In = ParameterLocation.Header;
    esquemaBearer.Description = "Pegá solo el token. Swagger agrega el prefijo Bearer.";

    if (document.Components == null) {
      document.Components = new OpenApiComponents();
    }

    Dictionary<string, IOpenApiSecurityScheme> esquemas = new Dictionary<string, IOpenApiSecurityScheme>();
    esquemas["Bearer"] = esquemaBearer;
    document.Components.SecuritySchemes = esquemas;

    OpenApiSecurityRequirement requisito = new OpenApiSecurityRequirement();
    requisito[new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>();

    document.Security = new List<OpenApiSecurityRequirement>();
    document.Security.Add(requisito);

    return Task.CompletedTask;
  }
}