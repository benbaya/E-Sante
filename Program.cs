using E_Sante.Data;
using E_Sante.Repositories;
using E_Sante.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
//using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ===== Configuration DbContext =====
builder.Services.AddDbContext<E_SanteContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("E_SanteContext")
        ?? throw new InvalidOperationException("Connection string 'E_SanteContext' not found.")));

// ===== Ajouter les services MVC =====
builder.Services.AddControllersWithViews();

// ===== Enregistrement des services et repositories =====
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IPatientService, PatientService>();

// ===== AutoMapper =====
builder.Services.AddAutoMapper(typeof(Program));

// ===== Swagger =====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "E-Santé API",
        Version = "v1",
        Description = "API pour la gestion de l'application E-Santé"
    });
});

var app = builder.Build();

// ===== Pipeline HTTP =====
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Swagger activé
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "E-Santé API V1");
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// ===== Routes =====
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();

app.Run();
