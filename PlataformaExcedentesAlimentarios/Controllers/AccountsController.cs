
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PlataformaExcedentesAlimentarios.API.Data;
using PlataformaExcedentesAlimentarios.API.Helpers;
using PlataformaExcedentesAlimentarios.Shared.DTOs;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly RoleManager<IdentityRole<string>> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly IAzureBlobHelper _blobHelper;
    private readonly DataContext _context;

    public AccountsController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        RoleManager<IdentityRole<string>> roleManager,
        IConfiguration configuration,
        IAzureBlobHelper blobHelper,
        DataContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _blobHelper = blobHelper;
        _context = context;
    }

    // POST: api/Accounts/CreateUser
    [HttpPost("CreateUser")]
    [AllowAnonymous]
    public async Task<IActionResult> CreateUser(UserDTO model)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        // Solo se permiten estos dos roles durante el registro.
        string[] rolesPermitidos = { "Donante", "Beneficiario" };

        var rolSeleccionado = rolesPermitidos.FirstOrDefault(
            r => string.Equals(
                r,
                model.Role?.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (rolSeleccionado == null)
        {
            return BadRequest("El tipo de usuario seleccionado no es válido.");
        }

        if (!await _roleManager.RoleExistsAsync(rolSeleccionado))
        {
            return BadRequest($"El rol {rolSeleccionado} no existe.");
        }

        var usuarioExistente = await _userManager.FindByEmailAsync(model.Email);

        if (usuarioExistente != null)
        {
            return BadRequest("Ya existe una cuenta registrada con ese correo electrónico.");
        }

        string? fotoUrl = null;

        if (!string.IsNullOrWhiteSpace(model.PhotoUrl))
        {
            try
            {
                if (model.PhotoUrl.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
                {
                    fotoUrl = await _blobHelper.UploadBlobAsync(
                        model.PhotoUrl,
                        "users");
                }
                else
                {
                    fotoUrl = model.PhotoUrl;
                }
            }
            catch (Exception)
            {
                return BadRequest("No se pudo cargar la fotografía del usuario.");
            }
        }

        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            PhotoUrl = fotoUrl,
            EmailConfirmed = true
        };

        var resultadoCreacion = await _userManager.CreateAsync(
            user,
            model.Password);

        if (!resultadoCreacion.Succeeded)
        {
            return BadRequest(new
            {
                message = "No se pudo crear el usuario.",
                errors = resultadoCreacion.Errors.Select(e => e.Description)
            });
        }

        // Asignar exactamente el rol seleccionado en el formulario.
        var resultadoRol = await _userManager.AddToRoleAsync(
            user,
            rolSeleccionado);

        if (!resultadoRol.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            return BadRequest(new
            {
                message = "No se pudo asignar el rol al usuario.",
                errors = resultadoRol.Errors.Select(e => e.Description)
            });
        }

        // El registro no inicia sesión automáticamente.
        return Ok(new
        {
            message = "Usuario registrado correctamente.",
            role = rolSeleccionado
        });
    }

    // POST: api/Accounts/Login
    [HttpPost("Login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginDTO model)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            return BadRequest("Correo electrónico o contraseña incorrectos.");
        }

        var resultado = await _signInManager.CheckPasswordSignInAsync(
            user,
            model.Password,
            false);

        if (!resultado.Succeeded)
        {
            return BadRequest("Correo electrónico o contraseña incorrectos.");
        }

        var token = await BuildTokenAsync(user);

        return Ok(token);
    }

    // GET: api/Accounts/my-profile
    [HttpGet("my-profile")]
    [Authorize]
    public async Task<IActionResult> GetMyProfile()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return NotFound("No se encontró el usuario.");
        }

        return Ok(user);
    }

    // PUT: api/Accounts
    [HttpPut]
    [Authorize]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordDTO model)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return NotFound("No se encontró el usuario.");
        }

        var resultado = await _userManager.ChangePasswordAsync(
            user,
            model.CurrentPassword,
            model.NewPassword);

        if (!resultado.Succeeded)
        {
            return BadRequest(new
            {
                message = "No se pudo cambiar la contraseña.",
                errors = resultado.Errors.Select(e => e.Description)
            });
        }

        return Ok(new
        {
            message = "Contraseña actualizada correctamente."
        });
    }

    private async Task<TokenDTO> BuildTokenAsync(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.UserName ?? user.Email ?? ""),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim("FirstName", user.FirstName ?? ""),
            new Claim("LastName", user.LastName ?? ""),
            new Claim("PhotoUrl", user.PhotoUrl ?? "")
        };

        var roles = await _userManager.GetRolesAsync(user);

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = _configuration["Jwt:Key"];

        if (string.IsNullOrWhiteSpace(key))
        {
            throw new InvalidOperationException("No está configurada la clave JWT.");
        }

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var expiration = DateTime.UtcNow.AddDays(30);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: credentials);

        return new TokenDTO
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiration = expiration
        };
    }
}
