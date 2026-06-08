using CrudAdo.Repositories;

// El template arranca con 'var'; en el curso escribimos tipos explicitos.
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Registramos el repositorio para inyectarlo por constructor en el controller.
builder.Services.AddScoped<AnimalRepository>();

WebApplication app = builder.Build();

// Al arrancar, dejamos la base SQLite lista: crea la tabla si no existe y
// siembra datos de ejemplo la primera vez. (En produccion esto se hace con
// migraciones, no con codigo de arranque; aca lo simplificamos a proposito.)
using (IServiceScope scope = app.Services.CreateScope())
{
    AnimalRepository repositorio = scope.ServiceProvider.GetRequiredService<AnimalRepository>();
    repositorio.InicializarBaseSiHaceFalta();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// La pantalla de entrada del proyecto es el CRUD de animales.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Animales}/{action=Index}/{id?}");

app.Run();
