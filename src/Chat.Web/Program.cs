using Chat.Core.Application.Ports;
using Chat.Database.Adapter.Data;
using Chat.Database.Adapter.Extensions;
using Chat.RabbitMq.Adapter.Consumer;
using Chat.RabbitMq.Adapter.Extensions;
using Chat.Web.Hubs;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddSignalR();
builder.Services.AddControllers();
builder.Services.AddRabbitMqPublisher();
builder.Services.AddHostedService<RabbitMqConsumer>();

// MediatR
builder.Services.AddMediatR(Assembly.GetExecutingAssembly());

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Home/Index";
    options.AccessDeniedPath = "/Home/Index";
});
builder.Services.AddAuthorization();
builder.Services.AddControllersWithViews();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    await IdentitySeed.SeedAsync(app.Services);
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapHub<ChatHub>("/chatHub");

app.MapGet("/api/messages", async (IMessageService svc) => Results.Ok(await svc.GetLast50Async()))
   .RequireAuthorization();

app.Run();
