using System.Net.Http.Json;
using System.Text.Json;
using GerenciadorEnderecos.Models;

namespace GerenciadorEnderecos.Services;

public class ViaCepService(HttpClient httpClient)
{
    public async Task<ViaCepResult> BuscarAsync(string? cep, CancellationToken cancellationToken = default)
    {
        var cepNumerico = new string((cep ?? string.Empty).Where(char.IsDigit).ToArray());
        if (cepNumerico.Length != 8)
        {
            return ViaCepResult.Falha("Informe um CEP válido com 8 dígitos.");
        }

        try
        {
            using var response = await httpClient.GetAsync($"ws/{cepNumerico}/json/", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return ViaCepResult.Falha("Não foi possível consultar o CEP no momento.");
            }

            var endereco = await response.Content.ReadFromJsonAsync<ViaCepResponse>(
                cancellationToken: cancellationToken);

            if (endereco is null)
            {
                return ViaCepResult.Falha("A consulta do CEP retornou uma resposta inválida.");
            }

            if (endereco.CepNaoEncontrado)
            {
                return ViaCepResult.Falha("CEP não encontrado.");
            }

            return ViaCepResult.Ok(endereco);
        }
        catch (HttpRequestException)
        {
            return ViaCepResult.Falha("Não foi possível conectar ao ViaCEP. Tente novamente.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return ViaCepResult.Falha("A consulta ao ViaCEP demorou mais que o esperado. Tente novamente.");
        }
        catch (JsonException)
        {
            return ViaCepResult.Falha("A consulta do CEP retornou uma resposta inválida.");
        }
    }
}

public record ViaCepResult(bool Sucesso, ViaCepResponse? Endereco, string? MensagemErro)
{
    public static ViaCepResult Ok(ViaCepResponse endereco) => new(true, endereco, null);
    public static ViaCepResult Falha(string mensagem) => new(false, null, mensagem);
}
