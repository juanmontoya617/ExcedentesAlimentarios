using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PlataformaExcedentesAlimentarios.API.DTOs;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.API.Controllers;

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IConfiguration _configuration;

    public AccountsController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
    }

    // ==========================================
    // 1. MÉTODOS GET (Consultas y Búsquedas)
    // ==========================================

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
    {
        return Ok(await _userManager.Users.ToListAsync());
    }

    [HttpGet("{email}")]
    public async Task<ActionResult<User>> GetUser(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return NotFound($"No existe usuario con el correo {email}");
        }
        return Ok(user);
    }

    [HttpGet("my-profile")]
    public async Task<ActionResult<User>> GetMyProfile()
    {
        var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value
                    ?? User.Identity?.Name;

        if (string.IsNullOrEmpty(email))
        {
            return Unauthorized();
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return NotFound("Usuario no encontrado.");
        }

        return Ok(user);
    }

    [HttpGet("search/{text}")]
    public async Task<ActionResult<IEnumerable<User>>> SearchByNameOrLastName(string text)
    {
        var query = text.ToLower();
        var users = await _userManager.Users
            .Where(u => u.FirstName.ToLower().Contains(query) || u.LastName.ToLower().Contains(query))
            .ToListAsync();

        return Ok(users);
    }

    // ==========================================
    // 2. MÉTODOS POST (Autenticación y Registro)
    // ==========================================

    [HttpPost("Login")]
    [AllowAnonymous]
    public async Task<ActionResult> Login([FromBody] LoginDTO model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            return BadRequest("Email o contraseña incorrectos.");
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
        if (result.Succeeded)
        {
            return Ok(await BuildTokenAsync(user));
        }

        return BadRequest("Email o contraseña incorrectos.");
    }

    [HttpPost("CreateUser")]
    [AllowAnonymous]
    public async Task<ActionResult> CreateUser([FromBody] UserDTO model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            PhotoUrl = model.PhotoUrl
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.FirstOrDefault()?.Description);
        }

        await _userManager.AddToRoleAsync(user, "Beneficiario");
        return Ok(await BuildTokenAsync(user));
    }

    // ==========================================
    // 3. MÉTODOS PUT (Actualización)
    // ==========================================

    [HttpPut]
    public async Task<IActionResult> UpdateUser([FromBody] User user)
    {
        var currentUser = await _userManager.FindByIdAsync(user.Id);
        if (currentUser == null)
        {
            return NotFound("Usuario no encontrado.");
        }

        currentUser.FirstName = user.FirstName;
        currentUser.LastName = user.LastName;
        currentUser.PhotoUrl = user.PhotoUrl;

        var result = await _userManager.UpdateAsync(currentUser);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.FirstOrDefault()?.Description);
        }

        return NoContent();
    }

    // ==========================================
    // 4. MÉTODOS DELETE (Eliminación)
    // ==========================================

    [HttpDelete("{email}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteUser(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return NotFound($"No existe usuario con el correo {email}");
        }

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.FirstOrDefault()?.Description);
        }

        return NoContent();
    }

    // ==========================================
    // GENERACIÓN DE TOKEN JWT
    // ==========================================

    private async Task<TokenDTO> BuildTokenAsync(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.Email!),
            new(ClaimTypes.Email, user.Email!),
            new("FirstName", user.FirstName),
            new("LastName", user.LastName)
        };

        var roles = await _userManager.GetRolesAsync(user);
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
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