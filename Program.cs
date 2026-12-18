using ec.edu.monster.Dao;
using Microsoft.AspNetCore.Authentication.Cookies;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Conexión a MongoDB: un solo cliente para toda la aplicación.
builder.Services.AddSingleton<IMongoClient>(
    _ => new MongoClient(builder.Configuration["MongoDB:Url"]));
builder.Services.AddSingleton(sp => sp.GetRequiredService<IMongoClient>()
    .GetDatabase(builder.Configuration["MongoDB:Base"]));
builder.Services.AddSingleton<UsuarioDAO>();
builder.Services.AddSingleton<DepartamentoDAO>();

// Sesión autenticada con cookie: expira tras 30 minutos de inactividad.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.LoginPath = "/";
        opciones.ReturnUrlParameter = "volver";
        opciones.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        opciones.SlidingExpiration = true;
    });

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute("default", "{controller=Login}/{action=Index}");

app.Run();
