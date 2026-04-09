using AgenciaTurismo.Data;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Clientes");
    options.Conventions.AuthorizeFolder("/PaisesDestino");
    options.Conventions.AuthorizeFolder("/CidadesDestino");
    options.Conventions.AuthorizeFolder("/PacotesTuristicos");
    options.Conventions.AuthorizeFolder("/Reservas");
    options.Conventions.AuthorizeFolder("/Delegates");
    options.Conventions.AuthorizeFolder("/ViewNotes");
    options.Conventions.AllowAnonymousToPage("/Account/Login");
    options.Conventions.AllowAnonymousToPage("/Index");
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddDbContext<AgenciaTurismoContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<LogService>();
builder.Services.AddScoped<ReservaCapacidadeService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AgenciaTurismoContext>();
    context.Database.EnsureCreated();

    var filesPath = Path.Combine(app.Environment.WebRootPath, "files");
    Directory.CreateDirectory(filesPath);
}

app.Run();
