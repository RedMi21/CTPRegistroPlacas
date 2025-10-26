using Microsoft.AspNetCore.Identity;
using CTPRegistroPlacas.Models;

public static class InicializadorDatos
{
    public static async Task Inicializar(UserManager<Usuario> userManager, RoleManager<IdentityRole> roleManager)
    {
        Console.WriteLine("Iniciando inicialización de datos...");

        // Crear roles si no existen
        string[] roles = { "Gerente", "Supervisor", "Operador" };
        
        foreach (var rol in roles)
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                Console.WriteLine($"Creando rol: {rol}");
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }

        // Crear usuario gerente por defecto
        await CrearUsuarioSiNoExiste(userManager, "gerente", "gerente123", "Gerente General CTP", "Gerente");

        // Crear usuario supervisor por defecto
        await CrearUsuarioSiNoExiste(userManager, "supervisor", "supervisor123", "Supervisor CTP", "Supervisor");

        // Crear usuario operador por defecto
        await CrearUsuarioSiNoExiste(userManager, "operador", "operador123", "Operador CTP", "Operador");

        Console.WriteLine("Inicialización de datos completada.");
    }

    private static async Task CrearUsuarioSiNoExiste(UserManager<Usuario> userManager, string username, string password, string nombreCompleto, string rol)
    {
        if (await userManager.FindByNameAsync(username) == null)
        {
            Console.WriteLine($"Creando usuario: {username}");
            
            var usuario = new Usuario
            {
                UserName = username,
                Email = $"{username}@biblos.com",
                NombreCompleto = nombreCompleto,
                Departamento = "CTP",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(usuario, password);
            
            if (result.Succeeded)
            {
                Console.WriteLine($"Usuario {username} creado exitosamente.");
                await userManager.AddToRoleAsync(usuario, rol);
                Console.WriteLine($"Rol {rol} asignado a {username}.");
            }
            else
            {
                Console.WriteLine($"Error creando usuario {username}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
        else
        {
            Console.WriteLine($"Usuario {username} ya existe.");
        }
    }
}