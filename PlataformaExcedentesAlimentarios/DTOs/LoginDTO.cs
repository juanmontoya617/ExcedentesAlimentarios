using System.ComponentModel.DataAnnotations;

namespace PlataformaExcedentesAlimentarios.API.DTOs;

public class LoginDTO
{
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [EmailAddress(ErrorMessage = "Debes ingresar un correo electrónico válido.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [MinLength(6, ErrorMessage = "El campo {0} debe tener al menos {1} carácteres.")]
    public string Password { get; set; } = null!;
}