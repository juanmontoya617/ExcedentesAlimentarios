using System.ComponentModel.DataAnnotations;
using PlataformaExcedentesAlimentarios.Shared.Enums;

namespace PlataformaExcedentesAlimentarios.Shared.Entities;

public class Solicitud
{
    public int IdSolicitud { get; set; }

    [Display(Name = "Código")]
    [MaxLength(20, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    public string CodigoSolicitud { get; set; } = Guid.NewGuid().ToString()[..8].ToUpper();

    [Display(Name = "Fecha de solicitud")]
    public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;

    [Display(Name = "Justificación")]
    [MaxLength(300, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string Justificacion { get; set; } = null!;

    [Display(Name = "Estado")]
    public EstadoSolicitud EstadoSolicitud { get; set; } = EstadoSolicitud.Pendiente;

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string UserId { get; set; } = null!;
    public User? User { get; set; }

    public ICollection<DetalleSolicitud>? DetallesSolicitud { get; set; }
    public RegistroEntrega? RegistroEntrega { get; set; }
}