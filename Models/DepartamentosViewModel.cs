using System.ComponentModel.DataAnnotations;

namespace ec.edu.monster.Models;

public class DepartamentoForm
{
    private string? _codigo;
    private string? _descripcion;

    [Required(ErrorMessage = "Ingrese el código del departamento.")]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "El código debe tener exactamente 3 caracteres.")]
    public string? Codigo
    {
        get => _codigo;
        set => _codigo = value?.Trim().ToUpperInvariant();
    }

    [Required(ErrorMessage = "Ingrese la descripción del departamento.")]
    [StringLength(50, ErrorMessage = "La descripción no puede superar 50 caracteres.")]
    public string? Descripcion
    {
        get => _descripcion;
        set => _descripcion = value?.Trim();
    }
}

public class DepartamentosViewModel
{
    public List<Departamento> Departamentos { get; set; } = [];

    public DepartamentoForm Nuevo { get; set; } = new();

    // Solo tiene valor cuando la ventana de modificación está abierta.
    public DepartamentoForm? Edicion { get; set; }
}
