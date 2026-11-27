using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using PortalTarefas.Web.Models;

namespace PortalTarefas.Web.Data;

public static class IdentitySeed
{
    public static async Task InicializarAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        using var scope = services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole<int>>>();

        var roles = new[] { "Usuario", "Administrador" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<int>(role));
        }

        await CriarUsuario(
            userManager,
            configuration["IdentitySeed:AdminEmail"]!,
            configuration["IdentitySeed:AdminPassword"]!,
            "Administrador",
            true);

        await CriarUsuario(
            userManager,
            configuration["IdentitySeed:UserEmail"]!,
            configuration["IdentitySeed:UserPassword"]!,
            "Usuario",
            false);
    }

    private static async Task CriarUsuario(
        UserManager<ApplicationUser> manager,
        string email,
        string senha,
        string role,
        bool administrador)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(senha))
            throw new InvalidOperationException(
                "Configure as credenciais do Identity nos User Secrets.");

        var usuario = await manager.FindByEmailAsync(email);

        if (usuario == null)
        {
            usuario = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var resultado = await manager.CreateAsync(usuario, senha);

            if (!resultado.Succeeded)
                throw new InvalidOperationException(
                    string.Join("; ", resultado.Errors.Select(e => e.Description)));
        }

        if (!await manager.IsInRoleAsync(usuario, role))
            await manager.AddToRoleAsync(usuario, role);

        if (administrador)
        {
            var claims = await manager.GetClaimsAsync(usuario);

            if (!claims.Any(c => c.Type == "permissao" &&
                                 c.Value == "editar-outra-equipe"))
            {
                await manager.AddClaimAsync(
                    usuario,
                    new Claim("permissao", "editar-outra-equipe"));
            }
        }
    }
}