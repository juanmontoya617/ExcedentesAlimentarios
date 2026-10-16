using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace PlataformaExcedentesAlimentarios.Shared.Entities;

public class User : IdentityUser<string>
{
    [Display(Name = "Nombres")]
    [MaxLength(50, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string FirstName { get; set; } = null!;

    [Display(Name = "Apellidos")]
    [MaxLength(50, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string LastName { get; set; } = null!;

    [Display(Name = "Foto")]
    public string? PhotoUrl { get; set; }

    [Display(Name = "Usuario")]
    public string FullName => $"{FirstName} {LastName}";

     public ICollection<Establecimiento>? Establecimientos { get; set; }
     public ICollection<Solicitud>? Solicitudes { get; set; }
}