using BusinessLayer.Abstract;
using BusinessLayer.Impl;
using DAL.Abstract;
using DAL.Impl;
using Entities.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --- CORS za React ---
builder.Services.AddCors(options => {
    options.AddPolicy("ReactApp", policy => {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// --- JwtSettings registracija ---
var jwtSettings = new JwtSettings
{
    Secret = builder.Configuration["Jwt:Key"]!,
    Issuer = builder.Configuration["Jwt:Issuer"]!,
    Audience = builder.Configuration["Jwt:Audience"]!,
    AccessTokenExpirationMinutes = int.Parse(builder.Configuration["Jwt:ExpireMinutes"]!),
    RefreshTokenExpirationDays = 7
};
builder.Services.AddSingleton(jwtSettings);

// --- JWT Authentication ---
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.Secret))
        };
    });

builder.Services.AddAuthorization();

// --- Registracija DAL Repository-ja ---
builder.Services.AddScoped<IKorisnikRepository, KorisnikRepository>();
builder.Services.AddScoped<IClanRepository, ClanRepository>();
builder.Services.AddScoped<ITrenerRepository, TrenerRepository>();
builder.Services.AddScoped<IClanarinaRepository, ClanarinaRepository>();
builder.Services.AddScoped<IDolazakRepository, DolazakRepository>();
builder.Services.AddScoped<IRadnikRepository, RadnikRepository>();
builder.Services.AddScoped<ITrenerClanRepository, TrenerClanRepository>();
builder.Services.AddScoped<IZahtevZaUclanjenjeRepository, ZahtevZaUclanjenjeRepository>();

// --- Registracija BusinessLayer servisa ---
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IClanBusiness, ClanBusiness>();
builder.Services.AddScoped<ITrenerBusiness, TrenerBusiness>();
builder.Services.AddScoped<IClanarinarBusiness, ClanarinarBusiness>();
builder.Services.AddScoped<IDolazakBusiness, DolazakBusiness>();
builder.Services.AddScoped<IRadnikBusiness, RadnikBusiness>();
builder.Services.AddScoped<ITrenerClanBusiness, TrenerClanBusiness>();
builder.Services.AddScoped<IZahtevZaUclanjenjeBusiness, ZahtevZaUclanjenjeBusiness>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("ReactApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();