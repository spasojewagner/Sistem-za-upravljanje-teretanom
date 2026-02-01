using WebApp.Components;
using BusinessLayer.Abstract;
using BusinessLayer.Impl;
using DAL.Abstract;
using DAL.Impl;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ===== REGISTRUJ DAL REPOSITORIES =====
builder.Services.AddScoped<IClanRepository, ClanRepository>();
builder.Services.AddScoped<ITrenerRepository, TrenerRepository>();
builder.Services.AddScoped<IClanarinaRepository, ClanarinaRepository>();
builder.Services.AddScoped<IDolazakRepository, DolazakRepository>();
builder.Services.AddScoped<IRadnikRepository, RadnikRepository>();
builder.Services.AddScoped<IZahtevZaUclanjenjeRepository, ZahtevZaUclanjenjeRepository>();
builder.Services.AddScoped<ITrenerClanRepository, TrenerClanRepository>();

// ===== REGISTRUJ BUSINESS LAYER SERVISE =====
builder.Services.AddScoped<IClanBusiness, ClanBusiness>();
builder.Services.AddScoped<ITrenerBusiness, TrenerBusiness>();
builder.Services.AddScoped<IClanarinarBusiness, ClanarinarBusiness>();
builder.Services.AddScoped<IDolazakBusiness, DolazakBusiness>();
builder.Services.AddScoped<IRadnikBusiness, RadnikBusiness>();
builder.Services.AddScoped<IZahtevZaUclanjenjeBusiness, ZahtevZaUclanjenjeBusiness>();
builder.Services.AddScoped<ITrenerClanBusiness, TrenerClanBusiness>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();