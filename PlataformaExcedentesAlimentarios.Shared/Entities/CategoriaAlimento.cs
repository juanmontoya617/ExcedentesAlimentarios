using System.ComponentModel.DataAnnotations;

namespace PlataformaExcedentesAlimentarios.Shared.Entities;

public class CategoriaAlimento
{
    public int IdCategoriaAlimento { get; set; }

    [Display(Name = "Categoría")]
    [MaxLength(50, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string NombreCategoria { get; set; } = null!;

    [Display(Name = "Condición de conservación")]
    [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string CondicionConservacion { get; set; } = null!;

    public ICollection<ExcedenteAlimentario>? ExcedentesAlimentarios { get; set; }
}