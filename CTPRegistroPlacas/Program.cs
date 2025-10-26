using Microsoft.EntityFrameworkCore;
using CTPRegistroPlacas.Models;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "server=localhost;port=3306;database=ctp_db;user=root;password=mysql";
    
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Configurar Identity
builder.Services.AddIdentity<Usuario, IdentityRole>(options =>
{
    // Configuración más simple para el entorno de trabajo
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 4;
    options.Password.RequiredUniqueChars = 1;
    
    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
    
    // User settings
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Cuenta/Login";
    options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
    options.LogoutPath = "/Cuenta/Logout";
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SoloGerentes", policy => policy.RequireRole("Gerente"));
    options.AddPolicy("GerentesYSupervisores", policy => policy.RequireRole("Gerente", "Supervisor"));
    options.AddPolicy("TodosLosUsuarios", policy => policy.RequireRole("Gerente", "Supervisor", "Operador"));
});

var app = builder.Build();

// Crear base de datos y seed inicial
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        var userManager = services.GetRequiredService<UserManager<Usuario>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        
        Console.WriteLine("Aplicando migraciones...");
        
        // Aplicar migraciones
        await context.Database.MigrateAsync();
        Console.WriteLine("Migraciones aplicadas correctamente.");
        
        // Seed de roles y usuarios iniciales
        Console.WriteLine("Inicializando datos...");
        await InicializadorDatos.Inicializar(userManager, roleManager);
        Console.WriteLine("Datos inicializados correctamente.");

        // Seed de operadores si no hay ninguno
        if (!context.Operadores.Any())
        {
            Console.WriteLine("Agregando operadores...");
            context.Operadores.AddRange(
                new Operador { Nombre = "Renzo" },
                new Operador { Nombre = "Javier" },
                new Operador { Nombre = "Carlos" },
                new Operador { Nombre = "Luis" }
            );
            await context.SaveChangesAsync();
            Console.WriteLine("Operadores agregados correctamente.");
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error al inicializar la base de datos.");
        Console.WriteLine($"Error: {ex.Message}");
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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();