using System.Text;
using aspdotnetauth.Authorization;
using aspdotnetauth.Data;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using aspdotnetauth.Seed;
using aspdotnetauth.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        //policy.WithOrigins("https://10.0.2.2:7283", "https://localhost:7283", "http://localhost:8080")
        policy.WithOrigins("http://localhost:8080", "http://192.168.2.244:8080")
             .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Add services to the container.

// Auto-register services from multiple assemblies
var assemblies = new[]
{
    typeof(IAuthService).Assembly,
};

foreach (var assembly in assemblies)
{
    builder.Services.AddScopedServicesByConvention(assembly);
}
builder.Services.AddScoped<EditableProfileService>();


// Permission service is scoped
//builder.Services.AddScoped<IPermissionService, PermissionService>();

//// Authorization handler must also be scoped
//builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();


// Auto-register all services in the assembly of IAuthService
builder.Services.AddScopedServicesByConvention(typeof(IAuthService).Assembly);

// Custom policy provider can remain singleton
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();

// Enable authorization services
builder.Services.AddAuthorization();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<UserDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("UserDatabase")));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["AppSettings:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["AppSettings:Audience"], // fixed casing!
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["AppSettings:Token"]!)),
            ValidateIssuerSigningKey = true
        };
    });


builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProjectCodeService, ProjectCodeService>();



var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<UserDbContext>();
    await PermissionSeeder.SeedPermissionsAsync(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
