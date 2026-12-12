using System.Security.Claims;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.Services;
using MusicHub.Services.Spotify;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Todo POST do site passa a exigir o token antiforgery (o form tag helper já coloca ele no formulário).
    // Fica global para nenhum POST novo ficar desprotegido por esquecer o [ValidateAntiForgeryToken].
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexaoPadrao")
    );
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";
        options.AccessDeniedPath = "/Login/AcessoNegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(5);
        options.SlidingExpiration = true;

        // O perfil (Administrador/Usuario) fica gravado no cookie e o cookie dura horas.
        // Por isso, a cada requisição conferimos no banco: se o usuário foi inativado ou mudou de perfil,
        // a sessão cai e ele precisa entrar de novo (já com o perfil certo).
        // ponytail: 2 consultas por requisição logada; se pesar, guardar o resultado em cache por alguns minutos.
        options.Events.OnValidatePrincipal = async context =>
        {
            var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            int.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var idUsuario);

            var ativo = await db.Usuario.AnyAsync(u => u.IdUsuario == idUsuario && !u.Excluido);
            var perfilNoBanco = await db.Administrador.AnyAsync(a => a.IdUsuario == idUsuario) ? "Administrador" : "Usuario";

            if (!ativo || context.Principal?.IsInRole(perfilNoBanco) != true)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

builder.Services.AddAuthorization();

// O Spotify só é usado no admin, em "Importar do Spotify"
builder.Services.AddHttpClient<SpotifyService>();

// A CatalogoService é a que as telas usam: lê o catálogo só do banco
builder.Services.AddScoped<CatalogoService>();
builder.Services.AddScoped<MusicasCurtidasService>();

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Respostas de erro sem conteúdo (404, 400, 413 de arquivo grande...) mostram a página de erro do site em vez de uma tela branca
app.UseStatusCodePagesWithReExecute("/Home/Error");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();