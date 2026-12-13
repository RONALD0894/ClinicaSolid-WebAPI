using ClinicaSolid_WebAPI.Core.Interfaces;
using ClinicaSolid_WebAPI.Infraestructure.Repositorys;
using ClinicaSolid_WebAPI.Core.Services;
using Microsoft.EntityFrameworkCore;
using ClinicaSolid_WebAPI.Infraestructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens; //para el JWT
using Microsoft.OpenApi.Models;//para el Swagger

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//Configuracion de Swagger con JWT para Swashbuckle
builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml"; //incluir descripciones de los controladores y modelos en Swagger
    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile)); //1. Cargar el archivo XML generado por la documentación de comentarios
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ClinicaSolid_WebAPI", Version = "v1", Description = "API para la gestión de citas médicas" });
    //Definir el esquema de seguridad para JWT en Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Ingresa 'Bearer' [espacio] y luego tu token JWT en el encabezado de autorización usando el esquema Bearer.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    //Aplicar el esquema de seguridad a todas las operaciones de la API
    c.AddSecurityRequirement(new OpenApiSecurityRequirement { 
    {
        new OpenApiSecurityScheme{
        Reference = new OpenApiReference{
          Type= ReferenceType.SecurityScheme,
          Id= "Bearer"
        }
        },
            new string[] {}
        }
    });
});

/*servicio para la BD */
builder.Services.AddDbContext<ApllicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// SOLID - DIP: el contenedor registra abstracciones con sus implementaciones concretas.
// SOLID - SRP: este punto configura dependencias y no contiene lógica de negocio.
// SOLID - OCP/LSP: para sustituir un repositorio, se puede cambiar su mapeo aquí si mantiene la interfaz.
builder.Services.AddScoped<ICitaRepository, CitaRepository>();
builder.Services.AddScoped<ICitaService, CitaService>();
builder.Services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
builder.Services.AddScoped<IMedicoRepository, MedicoRepository>();
builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

/*En program ponemos el constructor de autenticación usando JWT*/
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true, //verifica que el emisor del token sea válido
            ValidateAudience = true,//verifica que el destinatario del token sea válido
            ValidateLifetime = true, //rechaza tokens caducados
            ValidateIssuerSigningKey = true, // Verifica que nadie falsificó la firma
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"], //Emisor del token
            ValidAudience = builder.Configuration["JwtSettings:Audience"], //Destinatario del token
            IssuerSigningKey = new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!))//llave secreta para firmar el token
        };
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
//En el pipeline de la aplicación, agregamos la autenticación y autorización para que se apliquen a todas las rutas.
app.UseAuthentication(); // 1.Verifica que el usuario esté autenticado
app.UseAuthorization(); // 2.Verifica que tengas permisos para acceder a la ruta

app.MapControllers();

app.Run();
