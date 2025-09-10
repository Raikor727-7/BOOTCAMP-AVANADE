using System.Text.Json.Serialization;

namespace VendasService.Models
{
    public class CreatePedidoDto
    {
        [JsonPropertyName("produtoId")]
        public int ProdutoId { get; set; }

        [JsonPropertyName("produto")]
        public string Produto { get; set; }

        [JsonPropertyName("quantidade")]
        public int Quantidade { get; set; }
    }
}