using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PlataformaExcedentesAlimentarios.Shared.Enums;

namespace PlataformaExcedentesAlimentarios.Shared.Entities;

public class ExcedenteAlimentario
{
    public int IdExcedente { get; set; }

    [Display(Name = "Título")]
    [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string Titulo { get; set; } = null!;

    [Display(Name = "Descripción")]
    [MaxLength(500, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    public string? Descripcion { get; set; }

    [Display(Name = "Cantidad publicada")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
    public decimal CantidadPublicada { get; set; }

    [Display(Name = "Cantidad reservada")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal CantidadReservada { get; set; }

    [Display(Name = "Cantidad entregada")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal CantidadEntregada { get; set; }

    [Display(Name = "Cantidad disponible")]
    [NotMapped]
    public decimal CantidadDisponible => CantidadPublicada - CantidadReservada - CantidadEntregada;

    [Display(Name = "Unidad de medida")]
    [MaxLength(20, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string UnidadMedida { get; set; } = "kg";

    [Display(Name = "Fecha de publicación")]
    public DateTime FechaPublicacion { get; set; } = DateTime.UtcNow;

    [Display(Name = "Fecha límite de consumo")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public DateTime FechaLimiteConsumo { get; set; }

    [Display(Name = "Estado")]
    public EstadoExcedente EstadoExcedente { get; set; } = EstadoExcedente.Disponible;

    public int IdEstablecimiento { get; set; }
    public Establecimiento? Establecimiento { get; set; }

    public int IdCategoriaAlimento { get; set; }
    public CategoriaAlimento? CategoriaAlimento { get; set; }

    public ICollection<DetalleSolicitud>? DetallesSolicitud { get; set; }
}