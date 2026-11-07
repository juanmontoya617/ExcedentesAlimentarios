using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace PlataformaExcedentesAlimentarios.WEB.Services;

public class CustomAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly IJSRuntime _jsRuntime;
    private const string TokenKey = "authToken";

    public CustomAuthenticationStateProvider(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var token = await _jsRuntime.InvokeAsync<string?>(
                "localStorage.getItem", TokenKey);

            return CrearEstadoAutenticacion(token);
        }
        catch
        {
            return EstadoAnonimo();
        }
    }

    public void NotificarAutenticacion(string token)
    {
        var estado = CrearEstadoAutenticacion(token);
        NotifyAuthenticationStateChanged(Task.FromResult(estado));
    }

    public void NotificarCierreSesion()
    {
        NotifyAuthenticationStateChanged(
            Task.FromResult(EstadoAnonimo()));
    }

    private static AuthenticationState CrearEstadoAutenticacion(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return EstadoAnonimo();

        try
        {
            var partes = token.Split('.');
            if (partes.Length != 3)
                return EstadoAnonimo();

            var payload = partes[1]
                .Replace('-', '+')
                .Replace('_', '/');

            payload = payload.PadRight(
                payload.Length + (4 - payload.Length % 4) % 4, '=');

            var json = Encoding.UTF8.GetString(
                Convert.FromBase64String(payload));

            using var documento = JsonDocument.Parse(json);
            var raiz = documento.RootElement;

            if (raiz.TryGetProperty("exp", out var expiracion) &&
                expiracion.TryGetInt64(out var segundos) &&
                DateTimeOffset.FromUnixTimeSeconds(segundos) <= DateTimeOffset.UtcNow)
            {
                return EstadoAnonimo();
            }

            var claims = new List<Claim>();

            AgregarClaim(raiz, claims, ClaimTypes.NameIdentifier,
                ClaimTypes.NameIdentifier, "sub");

            AgregarClaim(raiz, claims, ClaimTypes.Name,
                ClaimTypes.Name, "unique_name");

            AgregarClaim(raiz, claims, ClaimTypes.Email,
                ClaimTypes.Email, "email");

            AgregarClaim(raiz, claims, ClaimTypes.Role,
                ClaimTypes.Role, "role", "roles");

            var identidad = new ClaimsIdentity(
                claims, "jwt", ClaimTypes.Name, ClaimTypes.Role);

            return new AuthenticationState(new ClaimsPrincipal(identidad));
        }
        catch
        {
            return EstadoAnonimo();
        }
    }

    private static void AgregarClaim(
        JsonElement raiz,
        List<Claim> claims,
        string tipo,
        params string[] nombres)
    {
        foreach (var nombre in nombres)
        {
            if (!raiz.TryGetProperty(nombre, out var valor))
                continue;

            if (valor.ValueKind == JsonValueKind.Array)
            {
                foreach (var elemento in valor.EnumerateArray())
                {
                    if (elemento.ValueKind == JsonValueKind.String)
                        claims.Add(new Claim(tipo, elemento.GetString()!));
                }
            }
            else if (valor.ValueKind == JsonValueKind.String)
            {
                claims.Add(new Claim(tipo, valor.GetString()!));
            }

            if (tipo == ClaimTypes.Role && claims.Any(c => c.Type == tipo))
                return;
        }
    }

    private static AuthenticationState EstadoAnonimo()
    {
        return new AuthenticationState(
            new ClaimsPrincipal(new ClaimsIdentity()));
    }
}
