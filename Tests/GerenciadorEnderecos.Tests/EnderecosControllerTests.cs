using System.Security.Claims;
using GerenciadorEnderecos.Controllers;
using GerenciadorEnderecos.Data;
using GerenciadorEnderecos.Models;
using GerenciadorEnderecos.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorEnderecos.Tests;

public class EnderecosControllerTests
{
    [Fact]
    public async Task Index_DeveListarSomenteEnderecosDoUsuarioLogado()
    {
        await using var context = CriarContext();
        context.Enderecos.AddRange(
            CriarEndereco(1, "Rua do Usuário"),
            CriarEndereco(2, "Rua de Outro Usuário"));
        await context.SaveChangesAsync();
        var controller = CriarController(context, 1);

        var resultado = Assert.IsType<ViewResult>(await controller.Index());
        var enderecos = Assert.IsAssignableFrom<IReadOnlyCollection<Endereco>>(resultado.Model);

        var endereco = Assert.Single(enderecos);
        Assert.Equal("Rua do Usuário", endereco.Logradouro);
    }

    [Fact]
    public async Task Details_NaoDeveExporEnderecoDeOutroUsuario()
    {
        await using var context = CriarContext();
        var endereco = CriarEndereco(2, "Rua de Outro Usuário");
        context.Enderecos.Add(endereco);
        await context.SaveChangesAsync();
        var controller = CriarController(context, 1);

        var resultado = await controller.Details(endereco.Id);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    public async Task Edit_NaoDeveAlterarEnderecoDeOutroUsuario()
    {
        await using var context = CriarContext();
        var endereco = CriarEndereco(2, "Rua Protegida");
        context.Enderecos.Add(endereco);
        await context.SaveChangesAsync();
        var controller = CriarController(context, 1);
        var alteracao = CriarEndereco(1, "Rua Alterada");
        alteracao.Id = endereco.Id;

        var resultado = await controller.Edit(endereco.Id, alteracao);

        Assert.IsType<NotFoundResult>(resultado);
        Assert.Equal("Rua Protegida", (await context.Enderecos.FindAsync(endereco.Id))!.Logradouro);
    }

    [Fact]
    public async Task Delete_NaoDeveExcluirEnderecoDeOutroUsuario()
    {
        await using var context = CriarContext();
        var endereco = CriarEndereco(2, "Rua Protegida");
        context.Enderecos.Add(endereco);
        await context.SaveChangesAsync();
        var controller = CriarController(context, 1);

        var resultado = await controller.DeleteConfirmed(endereco.Id);

        Assert.IsType<NotFoundResult>(resultado);
        Assert.NotNull(await context.Enderecos.FindAsync(endereco.Id));
    }

    [Fact]
    public async Task Create_DeveVincularEnderecoAoUsuarioLogado()
    {
        await using var context = CriarContext();
        var controller = CriarController(context, 7);
        var endereco = CriarEndereco(999, "  Rua Nova  ");
        endereco.Cep = "58000000";
        endereco.Uf = "pb";

        var resultado = await controller.Create(endereco);

        Assert.IsType<RedirectToActionResult>(resultado);
        var salvo = await context.Enderecos.SingleAsync();
        Assert.Equal(7, salvo.UsuarioId);
        Assert.Equal("58000-000", salvo.Cep);
        Assert.Equal("PB", salvo.Uf);
        Assert.Equal("Rua Nova", salvo.Logradouro);
    }

    [Fact]
    public async Task ExportCsv_DeveConterSomenteEnderecosDoUsuarioLogado()
    {
        await using var context = CriarContext();
        context.Enderecos.AddRange(
            CriarEndereco(1, "Rua Permitida"),
            CriarEndereco(2, "Rua Protegida"));
        await context.SaveChangesAsync();
        var controller = CriarController(context, 1);

        var resultado = Assert.IsType<FileContentResult>(await controller.ExportCsv());
        var conteudo = System.Text.Encoding.UTF8.GetString(resultado.FileContents);

        Assert.Equal("enderecos.csv", resultado.FileDownloadName);
        Assert.Contains("Rua Permitida", conteudo);
        Assert.DoesNotContain("Rua Protegida", conteudo);
    }

    private static AppDbContext CriarContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static EnderecosController CriarController(AppDbContext context, int usuarioId)
    {
        var httpClient = new HttpClient { BaseAddress = new Uri("https://viacep.com.br/") };
        var controller = new EnderecosController(context, new ViaCepService(httpClient), new CsvService());
        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, usuarioId.ToString())],
                "Test"))
        };

        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        controller.TempData = new TempDataDictionary(httpContext, new TestTempDataProvider());
        return controller;
    }

    private static Endereco CriarEndereco(int usuarioId, string logradouro) => new()
    {
        Cep = "58000-000",
        Logradouro = logradouro,
        Bairro = "Centro",
        Cidade = "João Pessoa",
        Uf = "PB",
        Numero = "10",
        UsuarioId = usuarioId
    };

    private sealed class TestTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) =>
            new Dictionary<string, object>();

        public void SaveTempData(HttpContext context, IDictionary<string, object> values)
        {
        }
    }
}
