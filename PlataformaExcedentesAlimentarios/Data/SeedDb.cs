using Microsoft.AspNetCore.Identity;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.API.Data;

public class SeedDb
{
    private readonly DataContext _context;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole<string>> _roleManager;

    public SeedDb(
        DataContext context,
        UserManager<User> userManager,
        RoleManager<IdentityRole<string>> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task SeedAsync()
    {
        await _context.Database.EnsureCreatedAsync();
        await CheckRolesAsync();
        var adminUser = await CheckUserAsync("admin@yopmail.com", "Juan", "Cataño", "Admin");
        await CheckCategoriasAsync();
        await CheckEstablecimientosAsync(adminUser);
    }

    private async Task CheckRolesAsync()
    {
        string[] roles = ["Admin", "Donante", "Beneficiario"];
        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole<string>
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = role,
                    NormalizedName = role.ToUpper()
                });
            }
        }
    }
    private async Task<User> CheckUserAsync(string email, string firstName, string lastName, string role)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new User
            {
                Id = Guid.NewGuid().ToString(),
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                EmailConfirmed = true
            };

            await _userManager.CreateAsync(user, "123456");
            await _userManager.AddToRoleAsync(user, role);
        }

        return user;
    }

    private async Task CheckCategoriasAsync()
    {
        if (!_context.CategoriasAlimento.Any())
        {
            _context.CategoriasAlimento.AddRange(
                new CategoriaAlimento { NombreCategoria = "Frutas y Verduras", CondicionConservacion = "Refrigeración o ambiente fresco" },
                new CategoriaAlimento { NombreCategoria = "Panadería y Repostería", CondicionConservacion = "Ambiente seco" },
                new CategoriaAlimento { NombreCategoria = "Lácteos", CondicionConservacion = "Cadena de frío (0-4°C)" },
                new CategoriaAlimento { NombreCategoria = "Alimentos Preparados", CondicionConservacion = "Consumo inmediato o mantener caliente/refrigerado" },
                new CategoriaAlimento { NombreCategoria = "No Perecederos", CondicionConservacion = "Lugar seco a temperatura ambiente" }
            );

            await _context.SaveChangesAsync();
        }
    }

    private async Task CheckEstablecimientosAsync(User user)
    {
        if (!_context.Establecimientos.Any())
        {
            _context.Establecimientos.AddRange(
                new Establecimiento
                {
                    Nombre = "Supermercado Central Bello",
                    Nit = "900123456-1",
                    CodigoSede = "SEDE-01",
                    Direccion = "Calle 50 # 49-20",
                    Telefono = "6045551234",
                    Ciudad = "Bello",
                    UserId = user.Id
                },
                new Establecimiento
                {
                    Nombre = "Panadería La Estación",
                    Nit = "900987654-2",
                    CodigoSede = "SEDE-02",
                    Direccion = "Carrera 52 # 51-10",
                    Telefono = "6045555678",
                    Ciudad = "Medellín",
                    UserId = user.Id
                }
            );

            await _context.SaveChangesAsync();
        }
    }
}