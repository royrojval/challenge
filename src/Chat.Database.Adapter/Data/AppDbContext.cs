using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Chat.Core.Domain;


namespace Chat.Database.Adapter.Data;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public DbSet<Message> Messages => Set<Message>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}
