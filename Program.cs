using Microsoft.EntityFrameworkCore;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;
using FlowStock_Backend;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = Directory.GetCurrentDirectory(),
    WebRootPath = "wwwroot"
});

builder.Services.AddRazorPages();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=flowstock.db"));

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Environment.EnvironmentName = "Development";
builder.Services.AddScoped<AuditService>();
builder.WebHost.UseContentRoot(Directory.GetCurrentDirectory());

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();

    if (!context.AccessProfiles.Any())
    {
        var adminProfile = new AccessProfile { ProfileName = "Administrador" };
        var gestorProfile = new AccessProfile { ProfileName = "Gestor" };
        var operatorProfile = new AccessProfile { ProfileName = "Operador" };
        context.AccessProfiles.AddRange(adminProfile, gestorProfile, operatorProfile);
        context.SaveChanges();

        context.Users.Add(new User
        {
            Name = "Admin",
            Email = "admin@flowstock.com",
            Login = "admin",
            Cpf = "00000000000",
            Password = "1234",
            Active = true,
            AccessProfileId = adminProfile.Id
        });

        context.SaveChanges();
    }
}

app.UseDeveloperExceptionPage();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapRazorPages();

app.Run();