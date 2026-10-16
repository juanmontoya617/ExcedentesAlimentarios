using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlataformaExcedentesAlimentarios.Shared.Entities;

public class DetalleSolicitud
{
    public int IdDetalleSolicitud { get; set; }

    public int IdSolicitud { get; set; }
    public Solicitud? Solicitud { get; set; }

    public int IdExcedente { get; set; }
    public ExcedenteAlimentario? ExcedenteAlimentario { get; set; }

    [Display(Name = "Cantidad solicitada")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad solicitada debe ser mayor a 0.")]
    public decimal CantidadSolicitada { get; set; }
}