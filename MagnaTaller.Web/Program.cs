using MagnaTaller.Web.Datos.Repositorios;
using MagnaTaller.Web.Negocio.Interfaces;
using MagnaTaller.Web.Negocio.Servicios;

var builder = WebApplication.CreateBuilder(args);

// EVITAR ERROR DE PERMISOS EN WINDOWS EVENTLOG AL REGISTRAR EXCEPCIONES
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// REGISTRO DE CONTROLADORES Y VISTAS RAZOR
builder.Services.AddControllersWithViews();

// INYECCIÓN DE DEPENDENCIAS: CAPA DE DATOS (ADO.NET)
builder.Services.AddScoped<CatalogoRepositorio>();
builder.Services.AddScoped<MantenimientoRepositorio>();

// INYECCIÓN DE DEPENDENCIAS: CAPA DE NEGOCIO (SERVICIOS)
builder.Services.AddScoped<IMantenimientoService, MantenimientoService>();

var app = builder.Build();

// PIPELINE HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

// RUTA PRINCIPAL APUNTANDO AL MÓDULO DE MANTENIMIENTOS
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Mantenimientos}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
