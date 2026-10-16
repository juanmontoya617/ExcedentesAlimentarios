using System.ComponentModel.DataAnnotations;

namespace PlataformaExcedentesAlimentarios.Shared.Entities;

public class Establecimiento
{
    public int IdEstablecimiento { get; set; }

    [Display(Name = "Establecimiento")]
    [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string Nombre { get; set; } = null!;

    [Display(Name = "NIT")]
    [MaxLength(20, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string Nit { get; set; } = null!;

    [Display(Name = "Código de sede")]
    [MaxLength(20, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    public string? CodigoSede { get; set; }

    [Display(Name = "Dirección")]
    [MaxLength(150, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string Direccion { get; set; } = null!;

    [Display(Name = "Teléfono")]
    [MaxLength(20, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string Telefono { get; set; } = null!;

    [Display(Name = "Ciudad")]
    [MaxLength(50, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string Ciudad { get; set; } = null!;

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string UserId { get; set; } = null!;
    public User? User { get; set; }

    public ICollection<ExcedenteAlimentario>? ExcedentesAlimentarios { get; set; }
}