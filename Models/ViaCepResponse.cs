using System.Text.Json;
using System.Text.Json.Serialization;

namespace GerenciadorEnderecos.Models;

public class ViaCepResponse
{
    [JsonPropertyName("cep")]
    public string Cep { get; set; } = string.Empty;

    [JsonPropertyName("logradouro")]
    public string Logradouro { get; set; } = string.Empty;

    [JsonPropertyName("complemento")]
    public string Complemento { get; set; } = string.Empty;

    [JsonPropertyName("bairro")]
    public string Bairro { get; set; } = string.Empty;

    [JsonPropertyName("localidade")]
    public string Localidade { get; set; } = string.Empty;

    [JsonPropertyName("uf")]
    public string Uf { get; set; } = string.Empty;

    [JsonPropertyName("erro")]
    public JsonElement Erro { get; set; }

    [JsonIgnore]
    public bool CepNaoEncontrado => Erro.ValueKind == JsonValueKind.True ||
        (Erro.ValueKind == JsonValueKind.String &&
         bool.TryParse(Erro.GetString(), out var possuiErro) && possuiErro);
}
