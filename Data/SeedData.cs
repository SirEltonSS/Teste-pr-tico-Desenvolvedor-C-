using GerenciadorEnderecos.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorEnderecos.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<AppDbContext>();
        await context.Database.EnsureCreatedAsync();

        if (await context.Usuarios.AnyAsync())
        {
            return;
        }

        var usuario = new Usuario
        {
            Nome = "Administrador",
            UsuarioLogin = "admin"
        };

        var passwordHasher = new PasswordHasher<Usuario>();
        usuario.Senha = passwordHasher.HashPassword(usuario, "Admin@123");

        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();
    }
}

