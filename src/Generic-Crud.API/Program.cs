using System.Text.Json;
using Generic_Crud.API.Middleware;
using Generic_Crud.API.Swagger;
using Generic_Crud.BusinessLogic.Extensions;
using Generic_Crud.DataAccess.Extensions;
using Generic_Crud.Entities.Metadata;

var builder = WebApplication.CreateBuilder(args);

// ── Capas de la aplicación ─────────────────────────────────────────
builder.Services.AddDataAccess(builder.Configuration); // DbContext + Repositories
builder.Services.AddBusinessLogic();     // GenericService

// ── Metadata Provider (singleton, es solo un diccionario) ──────────
builder.Services.AddSingleton<IEntityMetadataProvider, EntityMetadataProvider>();

// ── Controllers + JSON config ──────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// ── Swagger con schemas dinámicos ──────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Generic CRUD API",
        Version = "v1",
        Description = "API genérica para operaciones CRUD sobre entidades de dominio."
    });

    // El filtro recibe IEntityMetadataProvider vía DI del propio Swagger
    options.DocumentFilter<GenericEntityDocumentFilter>();
});

var app = builder.Build();

// ── Middleware ──────────────────────────────────────────────────────
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Generic CRUD API v1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
