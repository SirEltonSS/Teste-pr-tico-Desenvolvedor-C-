using System.Security.Claims;
using GerenciadorEnderecos.Controllers;
using GerenciadorEnderecos.Data;
using GerenciadorEnderecos.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GerenciadorEnderecos.Tests;

public class AccountControllerTests
{
    [Fact]
    public async Task Login_DeveRecusarCredenciaisInvalidasComMensagemGenerica()
    {
        await using var context = CriarContext();
        await AdicionarUsuarioAsync(context);
        var controller = CriarController(context, new FakeAuthenticationService());

        var resultado = await controller.Login(new LoginViewModel
        {
            Usuario = "admin",
            Senha = "senha-incorreta"
        });

        Assert.IsType<ViewResult>(resultado);
        Assert.Contains(controller.ModelState[string.Empty]!.Errors,
            erro => erro.ErrorMessage == "Usuário ou senha inválidos.");
    }

    [Fact]
    public async Task Login_DeveAutenticarUsuarioComSenhaCorreta()
    {
        await using var context = CriarContext();
        await AdicionarUsuarioAsync(context);
        var authenticationService = new FakeAuthenticationService();
        var controller = CriarController(context, authenticationService);

        var resultado = await controller.Login(new LoginViewModel
        {
            Usuario = "admin",
            Senha = "Admin@123"
        });

        var redirect = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Enderecos", redirect.ControllerName);
        Assert.NotNull(authenticationService.PrincipalAutenticado);
        Assert.Equal("1", authenticationService.PrincipalAutenticado!
            .FindFirstValue(ClaimTypes.NameIdentifier));
    }

    private static AppDbContext CriarContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static async Task AdicionarUsuarioAsync(AppDbContext context)
    {
        var usuario = new Usuario { Id = 1, Nome = "Administrador", UsuarioLogin = "admin" };
        usuario.Senha = new PasswordHasher<Usuario>().HashPassword(usuario, "Admin@123");
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();
    }

    private static AccountController CriarController(
        AppDbContext context,
        FakeAuthenticationService authenticationService)
    {
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddLogging();
        serviceCollection.AddControllersWithViews();
        serviceCollection.AddSingleton<IAuthenticationService>(authenticationService);
        var services = serviceCollection.BuildServiceProvider();
        var httpContext = new DefaultHttpContext { RequestServices = services };
        var controller = new AccountController(context)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = httpContext,
                RouteData = new RouteData(),
                ActionDescriptor = new ControllerActionDescriptor()
            }
        };
        return controller;
    }

    private sealed class FakeAuthenticationService : IAuthenticationService
    {
        public ClaimsPrincipal? PrincipalAutenticado { get; private set; }

        public Task<AuthenticateResult> AuthenticateAsync(HttpContext context, string? scheme) =>
            Task.FromResult(AuthenticateResult.NoResult());

        public Task ChallengeAsync(
            HttpContext context,
            string? scheme,
            AuthenticationProperties? properties) => Task.CompletedTask;

        public Task ForbidAsync(
            HttpContext context,
            string? scheme,
            AuthenticationProperties? properties) => Task.CompletedTask;

        public Task SignInAsync(
            HttpContext context,
            string? scheme,
            ClaimsPrincipal principal,
            AuthenticationProperties? properties)
        {
            PrincipalAutenticado = principal;
            return Task.CompletedTask;
        }

        public Task SignOutAsync(
            HttpContext context,
            string? scheme,
            AuthenticationProperties? properties) => Task.CompletedTask;
    }
}
