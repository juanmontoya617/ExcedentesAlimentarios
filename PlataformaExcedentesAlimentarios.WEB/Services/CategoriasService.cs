
using System.Net;
using System.Net.Http.Json;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.WEB.Services
{
    public class CategoriasService
    {
        private readonly HttpClient _httpClient;

        public CategoriasService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<CategoriaAlimento>> GetAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<CategoriaAlimento>>(
                "api/Categorias"
            ) ?? new List<CategoriaAlimento>();
        }

        public async Task<CategoriaAlimento?> GetByIdAsync(int id)
        {
            var respuesta = await _httpClient.GetAsync(
                $"api/Categorias/{id}"
            );

            if (respuesta.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            respuesta.EnsureSuccessStatusCode();

            return await respuesta.Content.ReadFromJsonAsync<CategoriaAlimento>();
        }

        public async Task<HttpResponseMessage> PostAsync(
            CategoriaAlimento categoria)
        {
            return await _httpClient.PostAsJsonAsync(
                "api/Categorias",
                categoria
            );
        }

        public async Task<HttpResponseMessage> PutAsync(
            int id,
            CategoriaAlimento categoria)
        {
            return await _httpClient.PutAsJsonAsync(
                $"api/Categorias/{id}",
                categoria
            );
        }

        public async Task<HttpResponseMessage> DeleteAsync(int id)
        {
            return await _httpClient.DeleteAsync(
                $"api/Categorias/{id}"
            );
        }
    }
}
