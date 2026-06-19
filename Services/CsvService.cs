using System.Text;
using GerenciadorEnderecos.Models;

namespace GerenciadorEnderecos.Services;

public class CsvService
{
    public byte[] GerarArquivo(IEnumerable<Endereco> enderecos)
    {
        var csv = new StringBuilder();
        csv.AppendLine("Cep;Logradouro;Complemento;Bairro;Cidade;Uf;Numero");

        foreach (var endereco in enderecos)
        {
            var campos = new[]
            {
                endereco.Cep,
                endereco.Logradouro,
                endereco.Complemento ?? string.Empty,
                endereco.Bairro,
                endereco.Cidade,
                endereco.Uf,
                endereco.Numero
            };

            csv.AppendLine(string.Join(";", campos.Select(EscaparCampo)));
        }

        return Encoding.UTF8.GetBytes('\uFEFF' + csv.ToString());
    }

    private static string EscaparCampo(string valor)
    {
        if (!valor.Contains(';') && !valor.Contains('"') &&
            !valor.Contains('\r') && !valor.Contains('\n'))
        {
            return valor;
        }

        return $"\"{valor.Replace("\"", "\"\"")}\"";
    }
}

