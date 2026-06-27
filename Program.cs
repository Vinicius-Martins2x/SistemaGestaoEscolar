using Microsoft.EntityFrameworkCore;
using GestaoEscolar.API.Data;
using Scalar.AspNetCore; // Pacote do Scalar para interface visual

var builder = WebApplication.CreateBuilder(args);

// 1. Configura o Entity Framework Core com o PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Adiciona o suporte para Controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Ignora ciclos de referência e evita que o JSON fique quebrado/gigante
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true; // Deixa o JSON formatado bonito
    });

// Adiciona suporte ao OpenAPI (Swagger)
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // app.MapOpenApi();
    
    // Configura a interface visual do Scalar para testar a API no navegador
    app.MapScalarApiReference(); 
}

app.UseHttpsRedirection();

app.UseAuthorization();

// 3. Mapeia as rotas dos futuros Controllers
app.MapControllers();

app.Run();