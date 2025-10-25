using Microsoft.EntityFrameworkCore;
using CTPRegistroPlacas.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure MySQL (connection string ready; DB creation later)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "server=localhost;port=3306;database=ctp_db;user=root;password=mysql";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CTPRegistroPlacas.Models.AppDbContext>();
    // Aplica migraciones pendientes
    db.Database.Migrate();

    // Seed de operadores si no hay ninguno
    if (!db.Operadores.Any())
    {
        db.Operadores.AddRange(
            new CTPRegistroPlacas.Models.Operador { Nombre = "Renzo" },
            new CTPRegistroPlacas.Models.Operador { Nombre = "Javier" },
            new CTPRegistroPlacas.Models.Operador { Nombre = "Carlos" },
            new CTPRegistroPlacas.Models.Operador { Nombre = "Luis" }
        );
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
