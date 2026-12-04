using AutofixMantenimiento.Datos;
using AutofixMantenimiento.Negocio;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Inyección de dependencias: Capa de Datos
builder.Services.AddScoped<VehiculoRepositorio>();
builder.Services.AddScoped<TipoMantenimientoRepositorio>();
builder.Services.AddScoped<MantenimientoRepositorio>();

// Inyección de dependencias: Capa de Negocio
builder.Services.AddScoped<VehiculoServicio>();
builder.Services.AddScoped<MantenimientoServicio>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
