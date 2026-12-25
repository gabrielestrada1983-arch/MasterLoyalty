using MasterLoyalty.Data.Context;
using Microsoft.EntityFrameworkCore;
using MasterLoyalty.Business.Interfaces;
using MasterLoyalty.Business.Services;
using MasterLoyalty.Business.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Configuración de la base de datos
builder.Services.AddDbContext<MasterLoyaltyDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MasterLoyaltyConnection")
    )
);

builder.Services.AddScoped<ITiendaService, TiendaService>();
builder.Services.AddScoped<IArticuloService, ArticuloService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRegistroService, RegistroService>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<IVentaService, VentaService>();

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
   options.AddPolicy("Angular", policy =>
   {
      policy
           .WithOrigins("http://localhost:4200")
           .AllowAnyHeader()
           .AllowAnyMethod();
   });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
   options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
   {
      Name = "Authorization",
      Type = SecuritySchemeType.Http,
      Scheme = "bearer",
      BearerFormat = "JWT",
      In = ParameterLocation.Header,
      Description = "Introduce el token JWT."
   });

   options.AddSecurityRequirement(document =>
    new OpenApiSecurityRequirement
    {
       [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<JwtSettings>();

if (jwtSettings == null || string.IsNullOrWhiteSpace(jwtSettings.SecretKey))
{
   throw new InvalidOperationException(
       "La configuración JWT no está definida correctamente."
   );
}

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings")
);

builder.Services
    .AddAuthentication(options =>
    {
       options.DefaultAuthenticateScheme =
           JwtBearerDefaults.AuthenticationScheme;

       options.DefaultChallengeScheme =
           JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
       options.TokenValidationParameters = new TokenValidationParameters
       {
          ValidateIssuer = true,
          ValidateAudience = true,
          ValidateLifetime = true,
          ValidateIssuerSigningKey = true,
          ValidIssuer = jwtSettings.Issuer,
          ValidAudience = jwtSettings.Audience,
          IssuerSigningKey = new SymmetricSecurityKey(
               Encoding.UTF8.GetBytes(jwtSettings.SecretKey)
           ),
          ClockSkew = TimeSpan.Zero
       };
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
   app.UseSwagger();
   app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("Angular");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();