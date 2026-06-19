using System.Security.Claims;
using GerenciadorEnderecos.Data;
using GerenciadorEnderecos.Models;
using GerenciadorEnderecos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorEnderecos.Controllers;

[Authorize]
public class EnderecosController(
    AppDbContext context,
    ViaCepService viaCepService,
    CsvService csvService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var usuarioId = GetUsuarioId();
        var enderecos = await context.Enderecos
            .AsNoTracking()
            .Where(endereco => endereco.UsuarioId == usuarioId)
            .OrderBy(endereco => endereco.Cidade)
            .ThenBy(endereco => endereco.Logradouro)
            .ToListAsync();

        return View(enderecos);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var endereco = await BuscarEnderecoDoUsuarioAsync(id);
        return endereco is null ? NotFound() : View(endereco);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Endereco());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Cep,Logradouro,Complemento,Bairro,Cidade,Uf,Numero")] Endereco endereco)
    {
        if (!ModelState.IsValid)
        {
            return View(endereco);
        }

        NormalizarEndereco(endereco);
        endereco.UsuarioId = GetUsuarioId();

        context.Enderecos.Add(endereco);
        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Endereço cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var endereco = await BuscarEnderecoDoUsuarioAsync(id);
        return endereco is null ? NotFound() : View(endereco);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Cep,Logradouro,Complemento,Bairro,Cidade,Uf,Numero")] Endereco dadosAlterados)
    {
        if (id != dadosAlterados.Id)
        {
            return NotFound();
        }

        var endereco = await BuscarEnderecoDoUsuarioAsync(id);
        if (endereco is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(dadosAlterados);
        }

        NormalizarEndereco(dadosAlterados);
        endereco.Cep = dadosAlterados.Cep;
        endereco.Logradouro = dadosAlterados.Logradouro;
        endereco.Complemento = dadosAlterados.Complemento;
        endereco.Bairro = dadosAlterados.Bairro;
        endereco.Cidade = dadosAlterados.Cidade;
        endereco.Uf = dadosAlterados.Uf;
        endereco.Numero = dadosAlterados.Numero;

        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Endereço atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var endereco = await BuscarEnderecoDoUsuarioAsync(id);
        return endereco is null ? NotFound() : View(endereco);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var endereco = await BuscarEnderecoDoUsuarioAsync(id);
        if (endereco is null)
        {
            return NotFound();
        }

        context.Enderecos.Remove(endereco);
        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Endereço excluído com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> BuscarCep(string cep, CancellationToken cancellationToken)
    {
        var resultado = await viaCepService.BuscarAsync(cep, cancellationToken);
        if (!resultado.Sucesso)
        {
            return BadRequest(new { message = resultado.MensagemErro });
        }

        var endereco = resultado.Endereco!;
        return Ok(new
        {
            endereco.Cep,
            endereco.Logradouro,
            endereco.Complemento,
            endereco.Bairro,
            cidade = endereco.Localidade,
            endereco.Uf
        });
    }

    [HttpGet]
    public async Task<IActionResult> ExportCsv()
    {
        var usuarioId = GetUsuarioId();
        var enderecos = await context.Enderecos
            .AsNoTracking()
            .Where(endereco => endereco.UsuarioId == usuarioId)
            .OrderBy(endereco => endereco.Id)
            .ToListAsync();

        var arquivo = csvService.GerarArquivo(enderecos);
        return File(arquivo, "text/csv; charset=utf-8", "enderecos.csv");
    }

    private async Task<Endereco?> BuscarEnderecoDoUsuarioAsync(int id)
    {
        var usuarioId = GetUsuarioId();
        return await context.Enderecos
            .FirstOrDefaultAsync(endereco => endereco.Id == id && endereco.UsuarioId == usuarioId);
    }

    private int GetUsuarioId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.Parse(claim!);
    }

    private static void NormalizarEndereco(Endereco endereco)
    {
        var cepNumerico = new string(endereco.Cep.Where(char.IsDigit).ToArray());
        endereco.Cep = $"{cepNumerico[..5]}-{cepNumerico[5..]}";
        endereco.Logradouro = endereco.Logradouro.Trim();
        endereco.Complemento = string.IsNullOrWhiteSpace(endereco.Complemento)
            ? null
            : endereco.Complemento.Trim();
        endereco.Bairro = endereco.Bairro.Trim();
        endereco.Cidade = endereco.Cidade.Trim();
        endereco.Uf = endereco.Uf.Trim().ToUpperInvariant();
        endereco.Numero = endereco.Numero.Trim();
    }
}
