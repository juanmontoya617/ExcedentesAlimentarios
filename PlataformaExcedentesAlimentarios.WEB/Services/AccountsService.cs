using System.Net.Http.Json;
using PlataformaExcedentesAlimentarios.Shared.DTOs;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.WEB.Services
{
    public class AccountsService : IAccountsService
    {
        private readonly HttpClient _http;

        public AccountsService(HttpClient http)
        {
            _http = http;
        }

        public async Task<bool> LoginAsync(LoginDTO loginDTO)
        {
            var response = await _http.PostAsJsonAsync("api/Accounts/Login", loginDTO);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RegisterAsync(UserDTO userDTO)
        {
            var response = await _http.PostAsJsonAsync("api/Accounts/CreateUser", userDTO);
            return response.IsSuccessStatusCode;
        }

        public async Task<User?> GetProfileAsync()
        {
            return await _http.GetFromJsonAsync<User>("api/Accounts/my-profile");
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordDTO changePasswordDTO)
        {
            var response = await _http.PutAsJsonAsync("api/Accounts", changePasswordDTO);
            return response.IsSuccessStatusCode;
        }

        public Task LogoutAsync()
        {
            return Task.CompletedTask;
        }
    }
}