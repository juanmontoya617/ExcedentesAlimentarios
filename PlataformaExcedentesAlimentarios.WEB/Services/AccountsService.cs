
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using PlataformaExcedentesAlimentarios.Shared.DTOs;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.WEB.Services
{
    public class AccountsService : IAccountsService
    {
        private readonly HttpClient _http;
        private readonly IJSRuntime _jsRuntime;
        private readonly CustomAuthenticationStateProvider _authenticationStateProvider;

        private const string TokenKey = "authToken";

        public AccountsService(
            HttpClient http,
            IJSRuntime jsRuntime,
            AuthenticationStateProvider authenticationStateProvider)
        {
            _http = http;
            _jsRuntime = jsRuntime;
            _authenticationStateProvider =
                (CustomAuthenticationStateProvider)authenticationStateProvider;
        }

        public async Task<bool> LoginAsync(LoginDTO loginDTO)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/Accounts/Login", loginDTO);

                if (!response.IsSuccessStatusCode)
                {
                    return false;
                }

                var resultado = await response.Content.ReadFromJsonAsync<TokenResponse>();

                if (resultado == null || string.IsNullOrWhiteSpace(resultado.Token))
                {
                    return false;
                }

                await GuardarTokenAsync(resultado.Token);
                return true;
            }
            catch (HttpRequestException)
            {
                return false;
            }
            catch (System.Text.Json.JsonException)
            {
                return false;
            }
        }

        public async Task<bool> RegisterAsync(UserDTO userDTO)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/Accounts/CreateUser", userDTO);

                if (!response.IsSuccessStatusCode)
                {
                    return false;
                }

                var resultado = await response.Content.ReadFromJsonAsync<TokenResponse>();

                if (resultado != null && !string.IsNullOrWhiteSpace(resultado.Token))
                {
                    await GuardarTokenAsync(resultado.Token);
                }

                return true;
            }
            catch (HttpRequestException)
            {
                return false;
            }
            catch (System.Text.Json.JsonException)
            {
                return false;
            }
        }

        public async Task<User?> GetProfileAsync()
        {
            await CargarTokenAsync();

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
            await CargarTokenAsync();

            var response = await _http.PutAsJsonAsync("api/Accounts", changePasswordDTO);

            return response.IsSuccessStatusCode;
        }

        public async Task LogoutAsync()
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
            ConfigurarToken(null);
            _authenticationStateProvider.NotificarCierreSesion();
        }

        // Recupera el token antes de realizar operaciones protegidas.
        public async Task PrepararAutorizacionAsync()
        {
            await CargarTokenAsync();
        }

        private async Task GuardarTokenAsync(string token)
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, token);
            ConfigurarToken(token);
            _authenticationStateProvider.NotificarAutenticacion(token);
        }

        private async Task CargarTokenAsync()
        {
            var token = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", TokenKey);
            ConfigurarToken(token);
        }

        private void ConfigurarToken(string? token)
        {
            _http.DefaultRequestHeaders.Authorization = null;

            if (!string.IsNullOrWhiteSpace(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        private sealed class TokenResponse
        {
            [JsonPropertyName("token")]
            public string Token { get; set; } = string.Empty;

            [JsonPropertyName("expiration")]
            public DateTime Expiration { get; set; }
        }
    }
}
