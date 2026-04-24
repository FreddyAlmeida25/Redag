using Microsoft.EntityFrameworkCore;
using Redag;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString) ||
    connectionString.Contains("YOUR_SERVER", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "DefaultConnection is not configured. Set it in appsettings.Local.json or via ConnectionStrings__DefaultConnection.");
}

// Add services to the container
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddAuthentication("MyCookieAuth")
    .AddCookie("MyCookieAuth", options =>
    {
        options.LoginPath = "/Login"; // Redirige aquí si no ha iniciado sesión
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    DbInitializer.Initialize(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // ?? Esto debe estar antes de UseAuthorization

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();


/*
 SQL
------------------------------------
DROP TABLE [dbo].[CaracteristicaInicio]
DROP TABLE [dbo].[Contactanos]
DROP TABLE [dbo].[Footer]
DROP TABLE [dbo].[Inicio]
DROP TABLE [dbo].[MensajesContactanos]
DROP TABLE [dbo].[Noticias]
DROP TABLE [dbo].[Propiedades]
DROP TABLE [dbo].[Proyectos]
DROP TABLE [dbo].[SobreNosotros]
DROP TABLE [dbo].[Usuarios]
DROP TABLE [dbo].[PropiedadesImage]
DROP TABLE [dbo].[__EFMigrationsHistory]

CMD
--------------------------------------
 cd redag
 dotnet ef migrations remove
 dotnet ef migrations add InitialCreate
 dotnet ef database update



OTHER SQL
--------------------------------------
DECLARE @sql NVARCHAR(MAX) = N'';

SELECT @sql += 'ALTER TABLE ' + QUOTENAME(OBJECT_NAME(parent_object_id)) 
               + ' DROP CONSTRAINT ' + QUOTENAME(name) + '; '
FROM sys.foreign_keys
WHERE referenced_object_id IN (OBJECT_ID('dbo.Propiedades'), OBJECT_ID('dbo.Proyectos'));

EXEC sp_executesql @sql;
 */

