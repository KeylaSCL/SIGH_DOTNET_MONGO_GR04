using System.Security.Claims;
using ec.edu.monster.Dao;
using ec.edu.monster.Models;
using ec.edu.monster.Util;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace ec.edu.monster.Controllers;

public class LoginController(UsuarioDAO usuarioDAO, ILogger<LoginController> logger) : Controller
{
    // Confirmar este codigo con los estados reales de SIGHO.
    private const string EstadoActivo = "A";

    [HttpGet("/")]
    public IActionResult Index() => View(new LoginViewModel());

    [HttpPost("/")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IniciarSesion(LoginViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", modelo);
        }

        try
        {
            Usuario? usuario = await usuarioDAO.BuscarPorCodigoAsync(modelo.Codigo!.Trim());

            // Verificar credenciales y estado de la cuenta.
            if (usuario is null
                || !PasswordUtil.Verificar(modelo.Clave, usuario.ContrasenaAlmacenada)
                || usuario.CodigoEstado != EstadoActivo)
            {
                return MostrarError(modelo, "Credenciales incorrectas o cuenta no habilitada.");
            }

            var identidad = new ClaimsIdentity(
                [new Claim(ClaimTypes.Name, usuario.Codigo)],
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(new ClaimsPrincipal(identidad));

            return RedirectToAction("Index", "Inicio");
        }
        // El driver lanza TimeoutException cuando no encuentra el servidor.
        catch (Exception ex) when (ex is MongoException or TimeoutException)
        {
            logger.LogError(ex, "Error al consultar el usuario");
            return MostrarError(modelo, "No se pudo procesar el inicio de sesión.");
        }
    }

    [HttpPost("/salir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CerrarSesion()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Index));
    }

    private ViewResult MostrarError(LoginViewModel modelo, string mensaje)
    {
        ModelState.AddModelError(string.Empty, mensaje);
        return View("Index", modelo);
    }
}
