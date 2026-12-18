using ec.edu.monster.Dao;
using ec.edu.monster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace ec.edu.monster.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[AutoValidateAntiforgeryToken]
[Route("departamentos")]
public class DepartamentosController(
    DepartamentoDAO departamentoDAO,
    ILogger<DepartamentosController> logger) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? editar)
    {
        var modelo = new DepartamentosViewModel();

        if (editar is not null)
        {
            try
            {
                Departamento? departamento = await departamentoDAO.BuscarPorCodigoAsync(editar);

                if (departamento is null)
                {
                    ModelState.AddModelError(string.Empty, "No se encontró el departamento.");
                }
                else
                {
                    modelo.Edicion = new DepartamentoForm
                    {
                        Codigo = departamento.Codigo,
                        Descripcion = departamento.Descripcion
                    };
                }
            }
            catch (Exception ex) when (EsErrorDeBase(ex))
            {
                RegistrarError(ex, "No se pudo cargar el departamento.");
            }
        }

        return await MostrarAsync(modelo);
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([Bind(Prefix = "Nuevo")] DepartamentoForm formulario)
    {
        if (ModelState.IsValid)
        {
            try
            {
                if (await departamentoDAO.InsertarAsync(CrearDepartamento(formulario)))
                {
                    return Volver($"Departamento {formulario.Codigo} registrado correctamente.");
                }

                ModelState.AddModelError(string.Empty,
                    $"Ya existe un departamento con el código {formulario.Codigo}.");
            }
            catch (Exception ex) when (EsErrorDeBase(ex))
            {
                RegistrarError(ex, "No se pudo registrar el departamento.");
            }
        }

        return await MostrarAsync(new DepartamentosViewModel { Nuevo = formulario });
    }

    [HttpPost("actualizar")]
    public async Task<IActionResult> Actualizar([Bind(Prefix = "Edicion")] DepartamentoForm formulario)
    {
        if (ModelState.IsValid)
        {
            try
            {
                if (await departamentoDAO.ActualizarAsync(CrearDepartamento(formulario)))
                {
                    return Volver($"Departamento {formulario.Codigo} actualizado correctamente.");
                }

                ModelState.AddModelError(string.Empty, "No se encontró el departamento.");
            }
            catch (Exception ex) when (EsErrorDeBase(ex))
            {
                RegistrarError(ex, "No se pudo actualizar el departamento.");
            }
        }

        return await MostrarAsync(new DepartamentosViewModel { Edicion = formulario });
    }

    [HttpPost("eliminar")]
    public async Task<IActionResult> Eliminar(string codigo)
    {
        try
        {
            if (await departamentoDAO.EliminarAsync(codigo ?? ""))
            {
                return Volver($"Departamento {codigo} eliminado correctamente.");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "El departamento ya no existe.");
            }
        }
        catch (Exception ex) when (EsErrorDeBase(ex))
        {
            RegistrarError(ex, "No se pudo eliminar el departamento.");
        }

        return await MostrarAsync(new DepartamentosViewModel());
    }

    private async Task<ViewResult> MostrarAsync(DepartamentosViewModel modelo)
    {
        try
        {
            modelo.Departamentos = await departamentoDAO.ListarAsync();
        }
        catch (Exception ex) when (EsErrorDeBase(ex))
        {
            RegistrarError(ex, "No se pudo cargar la lista de departamentos.");
        }

        return View("Index", modelo);
    }

    // Redirigir tras guardar evita que al recargar se repita la operación.
    private RedirectToActionResult Volver(string mensaje)
    {
        TempData["Mensaje"] = mensaje;
        return RedirectToAction(nameof(Index));
    }

    private void RegistrarError(Exception ex, string mensaje)
    {
        logger.LogError(ex, "{Mensaje}", mensaje);
        ModelState.AddModelError(string.Empty, mensaje);
    }

    private static bool EsErrorDeBase(Exception ex) => ex is MongoException or TimeoutException;

    private static Departamento CrearDepartamento(DepartamentoForm formulario) => new()
    {
        Codigo = formulario.Codigo!,
        Descripcion = formulario.Descripcion!
    };
}
