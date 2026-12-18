using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ec.edu.monster.Controllers;

[Authorize]
// Evita que el navegador muestre la página desde caché después de cerrar sesión.
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class InicioController : Controller
{
    [HttpGet("/inicio")]
    public IActionResult Index() => View();
}
