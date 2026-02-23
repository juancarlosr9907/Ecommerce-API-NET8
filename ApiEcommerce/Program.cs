using System.Text;
using ApiEcommerce.Constants;
using ApiEcommerce.Data;
using ApiEcommerce.Models;
using ApiEcommerce.Repository;
using ApiEcommerce.Repository.IRepository;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using System.IdentityModel.Tokens.Jwt;
using Mapster;


var builder = WebApplication.CreateBuilder(args);

JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

// Add services to the container.

// ── Configuración original: SQL Server 2022 via Docker ──────────────────────
// Requiere tener Docker Desktop corriendo con el contenedor SQL Server activo.
// Ver docker-compose.yaml en la raíz del proyecto para más detalles.
// var dbConnectionString = builder.Configuration.GetConnectionString("ConexionSql");
// builder.Services.AddDbContext<AplicationDbContext>(options =>
//     options.UseSqlServer(dbConnectionString));
// ─────────────────────────────────────────────────────────────────────────────

// Configuración actual: SQLite (sin dependencias externas)
// Cambiado para facilitar la ejecución del proyecto sin necesidad de Docker
// ni SQL Server. En producción se usaría SQL Server o PostgreSQL.
builder.Services.AddDbContext<AplicationDbContext>(options =>
    options.UseSqlite("Data Source=ecommerce.db")
);




builder.Services.AddResponseCaching(options =>
{
  options.MaximumBodySize = 1024*1024;
  options.UseCaseSensitivePaths = true;
});
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Registrar Mapster
ApiEcommerce.Mapping.UserProfile.RegisterMappings();
ApiEcommerce.Mapping.ProductProfile.RegisterMappings();
ApiEcommerce.Mapping.CategoryProfile.RegisterMappings();
builder.Services.AddMapster();


//configuracion de identity
builder.Services.AddIdentity<ApplicationUser,IdentityRole>()
.AddEntityFrameworkStores<AplicationDbContext>()
.AddDefaultTokenProviders();


var secretKey=builder.Configuration.GetValue<string>("ApiSettings:SecretKey");
if(string.IsNullOrEmpty(secretKey))
{
    throw new InvalidOperationException("Secret key no esta configurada");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme=JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme=JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options=>
{
    options.RequireHttpsMetadata=false;
    options.SaveToken=true;
    options.TokenValidationParameters=new TokenValidationParameters
    {
        ValidateIssuerSigningKey=true,
        IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ValidateIssuer=false,
        ValidateAudience=false,
        //busca directamente el claim "role" en el token para asignar los roles al usuario
        //esto es necesario porque por defecto, JwtSecurityTokenHandler mapea el claim "role" a "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
        RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
    
    };
})
;
builder.Services.AddControllers(option =>
{
  option.CacheProfiles.Add(CacheProfiles.Default10,CacheProfiles.Profile10);
  option.CacheProfiles.Add(CacheProfiles.Default20,CacheProfiles.Profile20);
}

);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(
    options =>
  {
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
      Description = "Nuestra API utiliza la Autenticación JWT usando el esquema Bearer. \n\r\n\r" +
                    "Ingresa la palabra a continuación el token generado en login.\n\r\n\r" +
                    "Ejemplo: \"12345abcdef\"",
      Name = "Authorization",
      In = ParameterLocation.Header,
      Type = SecuritySchemeType.Http,
      Scheme = "Bearer"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
      {
        new OpenApiSecurityScheme
        {
          Reference = new OpenApiReference
          {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
          },
          Scheme = "oauth2",
          Name = "Bearer",
          In = ParameterLocation.Header
        },
        new List<string>()
      }
    });
    options.SwaggerDoc("v1", new OpenApiInfo
    {
      Version = "v1",
      Title = "API Ecommerce",
      Description = "API para gestionar productos, categorias y usuarios en un ecommerce.",
      TermsOfService = new Uri("https://example.com/terms"),
      Contact=new OpenApiContact
      {
        Name="DevTalles",
        Url=new Uri("https://devtalles.com")
      },
      License=new OpenApiLicense
      {
        Name="Licencia de uso",
        Url=new Uri("https://example.com/license")
      }  
    });

    options.SwaggerDoc("v2", new OpenApiInfo
    {
      Version = "v2",
      Title = "API Ecommerce V2",
      Description = "API para gestionar productos, categorias y usuarios en un ecommerce.",
      TermsOfService = new Uri("https://example.com/terms"),
      Contact=new OpenApiContact
      {
        Name="DevTalles",
        Url=new Uri("https://devtalles.com")
      },
      License=new OpenApiLicense
      {
        Name="Licencia de uso",
        Url=new Uri("https://example.com/license")
      }  
    });


  }
);

var apiVersioningBuilder=builder.Services.AddApiVersioning(option =>
{

 option.AssumeDefaultVersionWhenUnspecified=true;
 option.DefaultApiVersion=new ApiVersion(1,0);
 option.ReportApiVersions=true;
 //option.ApiVersionReader=ApiVersionReader.Combine(new QueryStringApiVersionReader("api-version"));
});

apiVersioningBuilder.AddApiExplorer(option =>
{
 option.GroupNameFormat="'v'VVV";
 option.SubstituteApiVersionInUrl=true;

});

builder.Services.AddCors(options =>
    {
        options.AddPolicy(PolicyNames.AllowSpecificOrigins,
        builder =>
        {
            builder.WithOrigins("*")
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
    }
);

var app = builder.Build();

// Poblar la base de datos con datos de ejemplo si está vacía
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AplicationDbContext>();
    DataSeeder.SeeData(db);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
      options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
      options.SwaggerEndpoint("/swagger/v2/swagger.json", "v2");
    });
}

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseCors(PolicyNames.AllowSpecificOrigins);

app.UseResponseCaching();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
