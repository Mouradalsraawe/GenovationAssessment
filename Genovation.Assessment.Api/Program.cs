using System.Text;
using Genovation.Assessment.Infrastructure;
using Genovation.Assessment.Infrastructure.Entities;
using Genovation.Assessment.Infrastructure.Repositories;
using Genovation.Assessment.Application.Interfaces;
using Genovation.Assessment.Application.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Genovation.Assessment.Api;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(configuration.GetConnectionString("DefaultConnection") ?? "Data Source=assessment.db"));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddControllers();
builder.Services.AddAutoMapper(
    typeof(Program).Assembly,                     
    typeof(ProductService).Assembly, 
    typeof(AppDbContext).Assembly         
);
builder.Services.AddEndpointsApiExplorer();

builder.Services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
var jwtSection = configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSection["Key"] ?? "change-this-secret-in-production");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidAudience = jwtSection["Audience"],
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuerSigningKey = true
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
});

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Genovation Assessment API",
        Version = "v1"
    });

    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Bearer token"
    };

    c.AddSecurityDefinition("Bearer", jwtSecurityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            },
            Array.Empty<string>()
        }
    });
});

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

using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    ctx.Database.Migrate();

    if (!ctx.Users.Any())
    {
        void CreateHash(string password, out byte[] h, out byte[] s)
        {
            using var hmac = new System.Security.Cryptography.HMACSHA512();
            s = hmac.Key;
            h = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }

        CreateHash("Admin123!", out var ah, out var asalt);
        ctx.Users.Add(new User { Username = "admin", Email = "admin@example.com", PasswordHash = ah, PasswordSalt = asalt, Role = "Admin" });

        CreateHash("User123!", out var uh, out var usalt);
        ctx.Users.Add(new User { Username = "user", Email = "user@example.com", PasswordHash = uh, PasswordSalt = usalt, Role = "User" });

        ctx.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors("AllowAll");
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Genovation Assessment API v1");
    c.RoutePrefix = string.Empty; 
});

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

try
{
    app.MapControllers();
    app.Run();

}
catch (ReflectionTypeLoadException ex)
{
    
    var logger = LoggerFactory.Create(lb => lb.AddConsole()).CreateLogger("ReflectionLoader");
    logger.LogError("ReflectionTypeLoadException caught while mapping controllers. LoaderExceptions:");

    foreach (var le in ex.LoaderExceptions)
    {
        if (le is System.IO.FileNotFoundException fnf)
        {
            logger.LogError("FileNotFoundException: {Message}  FileName: {FileName}", fnf.Message, fnf.FileName);
        }
        else if (le is BadImageFormatException bife)
        {
            logger.LogError("BadImageFormatException: {Message}", bife.Message);
        }
        else
        {
            logger.LogError("{ExceptionType}: {Message}", le.GetType().Name, le.Message);
        }

        if (le.InnerException != null)
            logger.LogError(" → InnerException: {Inner}", le.InnerException.Message);
    }

    logger.LogInformation("Loaded assemblies:");
    foreach (var a in AppDomain.CurrentDomain.GetAssemblies().OrderBy(a => a.FullName))
    {
        logger.LogInformation(" - {Name}  (Location: {Location})", a.GetName().Name, a.Location);
    }

    throw;
}

