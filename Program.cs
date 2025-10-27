using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ProyectoSuma API",
        Version = "v1",
        Description = "API de ejemplo que suma dos números."
    });
});

// JSON: propiedades insensibles a mayúsc/minúsc
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.PropertyNameCaseInsensitive = true;
});

var app = builder.Build();

// Middleware Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ProyectoSuma API v1");
});

// Health
app.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));
app.MapGet("/readyz", () => Results.Ok(new { ready = true }));

// Endpoint principal
app.MapPost("/api/operacion", (OperacionRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Operacion))
        return Results.BadRequest(new { error = "Falta 'operacion'." });

    switch (req.Operacion.Trim().ToLowerInvariant())
    {
        case "suma":
            var r = req.Numero1 + req.Numero2;
            return Results.Ok(new
            {
                respuesta = "sumadedosnumeros",
                resultado = r,
                detalle = $"{req.Numero1} + {req.Numero2}"
            });

        default:
            return Results.BadRequest(new { error = "Operacion no soportada. Use 'suma'." });
    }
})
.WithName("ProcesarOperacion")
.WithOpenApi();

app.Run();

// ----- Tipos (deben ir DESPUÉS de los top-level statements) -----
public sealed record OperacionRequest(
    [property: System.Text.Json.Serialization.JsonPropertyName("operacion")] string Operacion,
    [property: System.Text.Json.Serialization.JsonPropertyName("numero1")]  decimal Numero1,
    [property: System.Text.Json.Serialization.JsonPropertyName("numero2")]  decimal Numero2
);