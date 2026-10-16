using System.ComponentModel.DataAnnotations;

namespace PlataformaExcedentesAlimentarios.Shared.Entities;

public class RegistroEntrega
{
    public int IdRegistroEntrega { get; set; }

    [Display(Name = "Fecha de entrega")]
    public DateTime FechaEntrega { get; set; } = DateTime.UtcNow;

    [Display(Name = "Nombre del receptor")]
    [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string ReceptorNombre { get; set; } = null!;

    [Display(Name = "Documento del receptor")]
    [MaxLength(20, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string ReceptorDocumento { get; set; } = null!;

    [Display(Name = "Código de verificación")]
    [MaxLength(50, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    public string? CodigoVerificacion { get; set; }

    [Display(Name = "Observaciones")]
    [MaxLength(500, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    public string? Observaciones { get; set; }

    public int IdSolicitud { get; set; }
    public Solicitud? Solicitud { get; set; }
}