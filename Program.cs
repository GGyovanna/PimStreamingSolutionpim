using Microsoft.EntityFrameworkCore;
using PimStreaming.Data;
using PimStreaming.Interfaces;
using PimStreaming.Repositories;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// 1. Adicionar Serviços ao Contêiner

// Configuração do DbContext
// Usando um banco em memória para facilitar a execução sem um DB real.
// Para produção, mude para UseSqlServer, UseNpgsql, etc., com a ConnectionString.
builder.Services.AddDbContext<StreamingDbContext>(options =>
    options.UseInMemoryDatabase("StreamingDb"));

// Injeção de Dependência: Registra a interface e sua implementação concreta
builder.Services.AddScoped<IPlaylistRepository, PlaylistRepository>();
// (Aqui registrariamos outros repositórios, ex: IUsuarioRepository, IConteudoRepository)

// Adiciona suporte a Controllers e ignora ciclos de referência do EF ao serializar JSON
builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
    );

// 2. Configuração do Swagger (Para documentação da API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API Streaming PIM", Version = "v1" });

    // Configuração para o Swagger UI suportar o envio de Token JWT (Bearer)
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira 'Bearer' [espaço] e então seu token no campo abaixo.\n\nExemplo: \"Bearer 12345abcdef\""
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// 3. Configuração de Autenticação e Autorização (JWT)
// (A chave deve ser armazenada de forma segura, ex: appsettings.json)
var chaveSecreta = Encoding.ASCII.GetBytes("SUA_CHAVE_SECRETA_MUITO_LONGA_E_SEGURA_AQUI_PIM2024");

builder.Services.AddAuthentication(auth =>
{
    auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(jwt =>
{
    jwt.RequireHttpsMetadata = false; // Em dev. Mudar para true em produção.
    jwt.SaveToken = true;
    jwt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(chaveSecreta),
        ValidateIssuer = false, // Não estamos validando quem emitiu
        ValidateAudience = false // Não estamos validando para quem foi emitido
    };
});

builder.Services.AddAuthorization();


// --- Construção do App ---
var app = builder.Build();

// 4. Configuração do Pipeline HTTP

// Habilita Swagger e Swagger UI em ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        // Define o Swagger UI como a página inicial (rota "/")
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Streaming PIM V1");
        c.RoutePrefix = string.Empty; 
    });
}

app.UseHttpsRedirection();

// Adiciona os middlewares de Autenticação e Autorização (ESSENCIAL)
app.UseAuthentication();
app.UseAuthorization();

// Mapeia os controllers
app.MapControllers();

app.Run();

