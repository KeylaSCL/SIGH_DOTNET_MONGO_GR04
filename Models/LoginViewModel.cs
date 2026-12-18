using System.ComponentModel.DataAnnotations;

namespace ec.edu.monster.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Ingrese su usuario.")]
    public string? Codigo { get; set; }

    [Required(ErrorMessage = "Ingrese su contraseña.")]
    [DataType(DataType.Password)]
    public string? Clave { get; set; }
}
