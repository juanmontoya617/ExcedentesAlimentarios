
using PlataformaExcedentesAlimentarios.Shared.DTOs;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.WEB.Services
{
    public interface IAccountsService
    {
        Task<bool> LoginAsync(LoginDTO loginDTO);
        Task<bool> RegisterAsync(UserDTO userDTO);
        Task<User?> GetProfileAsync();
        Task<bool> ChangePasswordAsync(ChangePasswordDTO changePasswordDTO);
        Task LogoutAsync();

        // Prepara el token JWT para las solicitudes protegidas de la API.
        Task PrepararAutorizacionAsync();
    }
}
