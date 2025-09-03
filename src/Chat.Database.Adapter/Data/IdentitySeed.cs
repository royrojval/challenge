using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Chat.Database.Adapter.Data;

public static class IdentitySeed
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        using var scope = sp.CreateScope();
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        async Task EnsureUser(string email, string pass)
        {
            var u = await userMgr.FindByEmailAsync(email);
            if (u == null)
            {
                u = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                await userMgr.CreateAsync(u, pass);
            }
        }

        await EnsureUser("alice@example.com", "Pass!123");
        await EnsureUser("bob@example.com",   "Pass!123");
    }
}
