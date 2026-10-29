using System.ComponentModel.DataAnnotations;

namespace PlataformaExcedentesAlimentarios.Shared.DTOs;

public class UserDTO
{
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [EmailAddress(ErrorMessage = "Debes ingresar un correo electrónico válido.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [MaxLength(50, ErrorMessage = "El campo {0} no puede tener más de {1} carácteres.")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [MaxLength(50, ErrorMessage = "El campo {0} no puede tener más de {1} carácteres.")]
    public string LastName { get; set; } = null!;

    public string? PhotoUrl { get; set; }

    [DataType(DataType.Password)]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(20, MinimumLength = 6, ErrorMessage = "El campo {0} debe tener entre {2} y {1} carácteres.")]
    public string Password { get; set; } = null!;

    [Compare("Password", ErrorMessage = "La contraseña y la confirmación no coinciden.")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string PasswordConfirm { get; set; } = null!;
}