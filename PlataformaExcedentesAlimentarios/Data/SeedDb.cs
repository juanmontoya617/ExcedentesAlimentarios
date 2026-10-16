using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.API.Data;

public class SeedDb
{
    private readonly DataContext _context;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole<string>> _roleManager;

    public SeedDb(DataContext context, UserManager<User> userManager, RoleManager<IdentityRole<string>> roleManager)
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
                await _roleManager.CreateAsync(new IdentityRole<string> { Name = role, NormalizedName = role.ToUpper() });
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
        if (!await _context.CategoriasAlimento.AnyAsync())
        {
            _context.CategoriasAlimento.AddRange(
                new CategoriaAlimento { NombreCategoria = "Frutas y Verduras", CondicionConservacion = "Refrigerado o fresco" },
                new CategoriaAlimento { NombreCategoria = "Panadería y Repostería", CondicionConservacion = "Ambiente seco y ventilado" },
                new CategoriaAlimento { NombreCategoria = "Lácteos y Derivados", CondicionConservacion = "Refrigeración estricta 2°C a 4°C" },
                new CategoriaAlimento { NombreCategoria = "Alimentos No Perecederos", CondicionConservacion = "Ambiente seco" }
            );
            await _context.SaveChangesAsync();
        }
    }

    private async Task CheckEstablecimientosAsync(User user)
    {
        if (!await _context.Establecimientos.AnyAsync())
        {
            _context.Establecimientos.AddRange(
                new Establecimiento
                {
                    Nombre = "Supermercado La Cosecha",
                    Nit = "900123456-1",
                    CodigoSede = "SEDE-01",
                    Direccion = "Calle 50 # 45-20",
                    Telefono = "6045551234",
                    Ciudad = "Medellín",
                    UserId = user.Id
                },
                new Establecimiento
                {
                    Nombre = "Panificadora Central",
                    Nit = "900987654-2",
                    CodigoSede = "SEDE-CENTRO",
                    Direccion = "Carrera 48 # 52-10",
                    Telefono = "6045559876",
                    Ciudad = "Bello",
                    UserId = user.Id
                }
            );
            await _context.SaveChangesAsync();
        }
    }
}