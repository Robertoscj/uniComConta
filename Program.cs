using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using FluentValidation;
using MediatR;
using uniComConta.Application.Interfaces;
using uniComConta.Application.Services;
using uniComConta.Application.Validators.Auth;
using uniComConta.Application.DTOs.Auth;
using uniComConta.Domain.Interfaces;
using uniComConta.Infrastructure.Data;
using uniComConta.Infrastructure.Services;
using uniComConta.Infrastructure.Repositories;
using uniComConta.Application.Mappings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configurar MediatR
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(uniComConta.Application.Commands.Cliente.CreateClienteCommand).Assembly);
});

// Configurar AutoMapper - todos os perfis
builder.Services.AddAutoMapper(typeof(AuthMappingProfile), 
                               typeof(uniComConta.Application.Mappings.ClienteMappingProfile),
                               typeof(uniComConta.Application.Mappings.ProdutoServicoMappingProfile),
                               typeof(uniComConta.Application.Mappings.FornecedorMappingProfile),
                               typeof(uniComConta.Application.Mappings.CategoriaFinanceiraMappingProfile),
                               typeof(uniComConta.Application.Mappings.CentroCustoMappingProfile),
                               typeof(uniComConta.Application.Mappings.ContaAPagarMappingProfile),
                               typeof(uniComConta.Application.Mappings.ContaAReceberMappingProfile),
                               typeof(uniComConta.Application.Mappings.VendaMappingProfile),
                               typeof(uniComConta.Application.Mappings.CompraMappingProfile),
                               typeof(uniComConta.Application.Mappings.EstoqueMappingProfile),
                               typeof(uniComConta.Application.Mappings.ContratoRecorrenteMappingProfile),
                               typeof(uniComConta.Application.Mappings.OrdemServicoMappingProfile));

// Configurar FluentValidation - Auth
builder.Services.AddScoped<IValidator<RegisterRequestDto>, RegisterRequestValidator>();
builder.Services.AddScoped<IValidator<LoginRequestDto>, LoginRequestValidator>();

// Configurar FluentValidation - Fase 2
builder.Services.AddValidatorsFromAssemblyContaining<uniComConta.Application.Validators.Cliente.CreateClienteCommandValidator>();

// Configurar dependências - Infrastructure
builder.Services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();

// Repositórios - Fase 1
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Repositórios - Fase 2
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IProdutoServicoRepository, ProdutoServicoRepository>();
builder.Services.AddScoped<IFornecedorRepository, FornecedorRepository>();
builder.Services.AddScoped<ICategoriaFinanceiraRepository, CategoriaFinanceiraRepository>();
builder.Services.AddScoped<ICentroCustoRepository, CentroCustoRepository>();

// Repositórios - Fase 3
builder.Services.AddScoped<IContaAPagarRepository, ContaAPagarRepository>();
builder.Services.AddScoped<IContaAReceberRepository, ContaAReceberRepository>();

// Repositórios - Fase 4
builder.Services.AddScoped<IVendaRepository, VendaRepository>();
builder.Services.AddScoped<ICompraRepository, CompraRepository>();
builder.Services.AddScoped<IEstoqueRepository, EstoqueRepository>();
builder.Services.AddScoped<IContratoRecorrenteRepository, ContratoRecorrenteRepository>();
builder.Services.AddScoped<IOrdemServicoRepository, OrdemServicoRepository>();
builder.Services.AddScoped<IItemVendaRepository, ItemVendaRepository>();
builder.Services.AddScoped<IItemCompraRepository, ItemCompraRepository>();

// Serviços - Infrastructure
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IJwtService, JwtService>();

// Serviços - Application
builder.Services.AddScoped<IAuthService, AuthService>();

// Serviços - Fase 3
builder.Services.AddScoped<IGerenciadorContasService, GerenciadorContasService>();

// Serviços - Fase 4
builder.Services.AddScoped<IEstoqueService, EstoqueService>();
builder.Services.AddScoped<IVendaService, VendaService>();
builder.Services.AddScoped<ICompraService, CompraService>();
builder.Services.AddScoped<IOrdemServicoService, OrdemServicoService>();
builder.Services.AddScoped<IContratoRecorrenteService, ContratoRecorrenteService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// Configurar JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];
var issuer = jwtSettings["Issuer"];
var audience = jwtSettings["Audience"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });

builder.Services.AddAuthorization();

// Configurar Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "uniComConta API", 
        Version = "v1",
        Description = "API do sistema de gestão financeira uniComConta"
    });

    // Configurar autenticação JWT no Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header usando o esquema Bearer. Exemplo: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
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

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
// Remover a verificação de ambiente para que o Swagger rode em todos os ambientes
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "uniComConta API v1");
    c.RoutePrefix = string.Empty; // Swagger na raiz
});

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
