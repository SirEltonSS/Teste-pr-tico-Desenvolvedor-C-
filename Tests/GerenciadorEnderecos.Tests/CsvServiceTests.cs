using System.Text;
using GerenciadorEnderecos.Models;
using GerenciadorEnderecos.Services;

namespace GerenciadorEnderecos.Tests;

public class CsvServiceTests
{
    [Fact]
    public void GerarArquivo_DeveGerarCabecalhoEEscaparCamposEspeciais()
    {
        var endereco = new Endereco
        {
            Cep = "58000-000",
            Logradouro = "Rua; Principal",
            Complemento = "Apto \"2\"",
            Bairro = "Centro",
            Cidade = "João Pessoa",
            Uf = "PB",
            Numero = "10"
        };

        var arquivo = new CsvService().GerarArquivo([endereco]);
        var conteudo = Encoding.UTF8.GetString(arquivo);

        Assert.StartsWith("\uFEFFCep;Logradouro;Complemento;Bairro;Cidade;Uf;Numero", conteudo);
        Assert.Contains("\"Rua; Principal\"", conteudo);
        Assert.Contains("\"Apto \"\"2\"\"\"", conteudo);
    }
}

