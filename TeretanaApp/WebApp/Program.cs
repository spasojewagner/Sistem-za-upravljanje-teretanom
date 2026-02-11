using Blazored.LocalStorage;
using BusinessLayer.Abstract;
using BusinessLayer.Impl;
using DAL.Abstract;
using DAL.Impl;
using Entities.Configuration;
using Microsoft.AspNetCore.Components.Authorization;
using WebApp.Authentication;
using WebApp.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// LocalStorage za čuvanje JWT tokena
builder.Services.AddBlazoredLocalStorage();

// Učitaj JwtSettings iz appsettings.json
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
builder.Services.AddSingleton(jwtSettings!);

// Authorization (bez JWT middleware-a jer koristimo Blazor Server)
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// Registruj custom AuthenticationStateProvider
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();

// Registruj DAL repositories
builder.Services.AddScoped<IClanRepository, ClanRepository>();
builder.Services.AddScoped<ITrenerRepository, TrenerRepository>();
builder.Services.AddScoped<IClanarinaRepository, ClanarinaRepository>();
builder.Services.AddScoped<IDolazakRepository, DolazakRepository>();
builder.Services.AddScoped<IRadnikRepository, RadnikRepository>();
builder.Services.AddScoped<IZahtevZaUclanjenjeRepository, ZahtevZaUclanjenjeRepository>();
builder.Services.AddScoped<ITrenerClanRepository, TrenerClanRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IKorisnikRepository, KorisnikRepository>();

// Registruj Business Layer servise
builder.Services.AddScoped<IClanBusiness, ClanBusiness>();
builder.Services.AddScoped<ITrenerBusiness, TrenerBusiness>();
builder.Services.AddScoped<IClanarinarBusiness, ClanarinarBusiness>();
builder.Services.AddScoped<IDolazakBusiness, DolazakBusiness>();
builder.Services.AddScoped<IRadnikBusiness, RadnikBusiness>();
builder.Services.AddScoped<IZahtevZaUclanjenjeBusiness, ZahtevZaUclanjenjeBusiness>();
builder.Services.AddScoped<ITrenerClanBusiness, TrenerClanBusiness>();

// Auth servisi
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();