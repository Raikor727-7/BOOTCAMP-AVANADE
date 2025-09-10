using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace VendasService.Clients
{
    public class EstoqueClient
    {
        private readonly HttpClient _httpClient;

        public EstoqueClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
            // BaseAddress já configurado via AddHttpClient; pode redundar aqui:
            // _httpClient.BaseAddress = new Uri("http://localhost:5005/estoque/");
        }

        // Atualiza o produto no estoque via PUT /produtos/{id} com body { Quantidade = novaQuantidade }
        // bearerToken: aceite o header "Bearer abc..." (passe como recebido do cliente)
        public async Task<HttpResponseMessage> AtualizarEstoqueAsync(int produtoId, int novaQuantidade, string bearerToken = null)
        {
            var payload = new { Quantidade = novaQuantidade };

            var request = new HttpRequestMessage(HttpMethod.Put, $"produtos/{produtoId}/quantidade")
            {
                Content = JsonContent.Create(payload)
            };

            if (!string.IsNullOrEmpty(bearerToken))
            {
                // remove "Bearer " se tiver
                var tok = bearerToken.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                    ? bearerToken.Substring(7)
                    : bearerToken;
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tok);
            }

            var response = await _httpClient.SendAsync(request);
            return response;
        }
    }
}
