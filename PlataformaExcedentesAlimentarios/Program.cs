using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using PlataformaExcedentesAlimentarios.API.Data;
using PlataformaExcedentesAlimentarios.API.Helpers;
using PlataformaExcedentesAlimentarios.Shared.Entities;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// CONFIGURACIÓN CORS
// ==========================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("WebAssemblyPolicy", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5108",
                "https://localhost:7237"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ==========================================
// SERVICIOS
// ==========================================

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IAzureBlobHelper, AzureBlobHelper>();

builder.Services.AddEndpointsApiExplorer();

// ==========================================
// CONFIGURACIÓN SWAGGER
// ==========================================

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PlataformaExcedentesAlimentarios.API",
        Version = "v1"
    });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Autenticación JWT usando el esquema Bearer. Escribe: Bearer {token}",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    };

    c.AddSecurityDefinition("Bearer", securityScheme);

    c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", doc),
            new List<string>()
        }
    });
});

// ==========================================
// CONFIGURACIÓN BASE DE DATOS
// ==========================================

builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ==========================================
// CONFIGURACIÓN IDENTITY
// ==========================================

builder.Services.AddIdentity<User, IdentityRole<string>>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<DataContext>()
.AddDefaultTokenProviders();

// ==========================================
// CONFIGURACIÓN AUTENTICACIÓN JWT
// ==========================================

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                builder.Configuration["Jwt:Key"]!)),

        ClockSkew = TimeSpan.Zero
    };
});

// ==========================================
// SEED DATABASE
// ==========================================

builder.Services.AddTransient<SeedDb>();

// ==========================================
// CONSTRUCCIÓN DE LA APLICACIÓN
// ==========================================

var app = builder.Build();

// ==========================================
// MIGRACIONES Y DATOS INICIALES
// ==========================================

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var context = services.GetRequiredService<DataContext>();

    context.Database.Migrate();

    var seeder = services.GetRequiredService<SeedDb>();

    await seeder.SeedAsync();
}

// ==========================================
// MIDDLEWARES
// ==========================================

app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "PlataformaExcedentesAlimentarios.API v1");
});

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCors("WebAssemblyPolicy");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

// ==========================================
// EJECUCIÓN
// ==========================================

app.Run();