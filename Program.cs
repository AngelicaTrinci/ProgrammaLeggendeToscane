using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ProgrammaLeggendeToscane.Data;
using ProgrammaLeggendeToscane.Pages;
using ProgrammaLeggendeToscane.Pages.Services;
using ProgrammaLeggendeToscane.Services;
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AddPageRouteModelConvention("/Index", model =>
    {
        model.Selectors.Add(new()
        {
            AttributeRouteModel = new()
            {
                // Vue gestisce gli URL senza estensione che non appartengono alle API.
                Template = "{*path:nonfile:regex(^(?!api(/|$)).+)}",
                Order = int.MaxValue,
                SuppressLinkGeneration = true
            }
        });
    });
});

builder.Services.AddScoped<autenticazioneService>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie();

builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.MapControllers();

app.Run();
