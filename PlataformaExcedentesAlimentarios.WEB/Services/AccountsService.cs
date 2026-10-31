using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.JSInterop;
using PlataformaExcedentesAlimentarios.Shared.DTOs;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.WEB.Services
{
    public class AccountsService : IAccountsService
    {
        private readonly HttpClient _http;
        private readonly IJSRuntime _js;
        private const string TokenKey = "token";

        public AccountsService(HttpClient http, IJSRuntime js)
        {
            _http = http;
            _js = js;
        }

        public async Task<bool> LoginAsync(LoginDTO loginDTO)
        {
            var response = await _http.PostAsJsonAsync("api/Accounts/Login", loginDTO);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var tokenDto = await response.Content.ReadFromJsonAsync<TokenDTO>();
            if (tokenDto == null || string.IsNullOrWhiteSpace(tokenDto.Token))
            {
                return false;
            }

            // Guarda el token en el navegador
            await _js.InvokeVoidAsync("localStorage.setItem", TokenKey, tokenDto.Token);

            // Asigna el token al HttpClient para las siguientes peticiones
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenDto.Token);

            return true;
        }

        public async Task<bool> RegisterAsync(UserDTO userDTO)
        {
            var response = await _http.PostAsJsonAsync("api/Accounts/CreateUser", userDTO);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var tokenDto = await response.Content.ReadFromJsonAsync<TokenDTO>();
            if (tokenDto != null && !string.IsNullOrWhiteSpace(tokenDto.Token))
            {
                await _js.InvokeVoidAsync("localStorage.setItem", TokenKey, tokenDto.Token);
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenDto.Token);
            }

            return true;
        }

        public async Task<User?> GetProfileAsync()
        {
            // Si el header no está configurado, intenta recuperarlo del LocalStorage
            if (_http.DefaultRequestHeaders.Authorization == null)
            {
                var token = await _js.InvokeAsync<string>("localStorage.getItem", TokenKey);
                if (!string.IsNullOrWhiteSpace(token))
                {
                    _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }

            try
            {
                return await _http.GetFromJsonAsync<User>("api/Accounts/my-profile");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordDTO changePasswordDTO)
        {
            var response = await _http.PutAsJsonAsync("api/Accounts", changePasswordDTO);
            return response.IsSuccessStatusCode;
        }

        public async Task LogoutAsync()
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }
}