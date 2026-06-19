using System.Net;
using System.Text;
using GerenciadorEnderecos.Services;

namespace GerenciadorEnderecos.Tests;

public class ViaCepServiceTests
{
    [Fact]
    public async Task BuscarAsync_DeveRejeitarCepInvalidoSemChamarApi()
    {
        var handler = new StubHttpMessageHandler(_ => throw new InvalidOperationException());
        var service = CriarService(handler);

        var resultado = await service.BuscarAsync("123");

        Assert.False(resultado.Sucesso);
        Assert.Equal("Informe um CEP válido com 8 dígitos.", resultado.MensagemErro);
        Assert.Equal(0, handler.TotalRequisicoes);
    }

    [Fact]
    public async Task BuscarAsync_DeveMapearEnderecoExistente()
    {
        const string json = """
            {"cep":"58000-000","logradouro":"Rua Principal","complemento":"","bairro":"Centro","localidade":"João Pessoa","uf":"PB"}
            """;
        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
        var service = CriarService(handler);

        var resultado = await service.BuscarAsync("58000000");

        Assert.True(resultado.Sucesso);
        Assert.Equal("João Pessoa", resultado.Endereco!.Localidade);
        Assert.Equal("PB", resultado.Endereco.Uf);
    }

    [Fact]
    public async Task BuscarAsync_DeveInformarQuandoCepNaoExiste()
    {
        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"erro\":\"true\"}", Encoding.UTF8, "application/json")
        });
        var service = CriarService(handler);

        var resultado = await service.BuscarAsync("00000000");

        Assert.False(resultado.Sucesso);
        Assert.Equal("CEP não encontrado.", resultado.MensagemErro);
    }

    [Fact]
    public async Task BuscarAsync_DeveTratarFalhaDeConexao()
    {
        var handler = new StubHttpMessageHandler(_ => throw new HttpRequestException());
        var service = CriarService(handler);

        var resultado = await service.BuscarAsync("58000000");

        Assert.False(resultado.Sucesso);
        Assert.Equal("Não foi possível conectar ao ViaCEP. Tente novamente.", resultado.MensagemErro);
    }

    [Fact]
    public async Task BuscarAsync_DeveTratarRespostaInvalida()
    {
        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("conteúdo inválido", Encoding.UTF8, "application/json")
        });
        var service = CriarService(handler);

        var resultado = await service.BuscarAsync("58000000");

        Assert.False(resultado.Sucesso);
        Assert.Equal("A consulta do CEP retornou uma resposta inválida.", resultado.MensagemErro);
    }

    private static ViaCepService CriarService(HttpMessageHandler handler)
    {
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://viacep.com.br/") };
        return new ViaCepService(client);
    }

    private sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        public int TotalRequisicoes { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            TotalRequisicoes++;
            return Task.FromResult(responseFactory(request));
        }
    }
}
