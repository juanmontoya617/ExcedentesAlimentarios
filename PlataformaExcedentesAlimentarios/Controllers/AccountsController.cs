using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PlataformaExcedentesAlimentarios.API.Helpers;
using PlataformaExcedentesAlimentarios.Shared.DTOs;
using PlataformaExcedentesAlimentarios.Shared.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PlataformaExcedentesAlimentarios.API.Controllers;

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly IAzureBlobHelper _azureBlobHelper;

    public AccountsController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration,
        IAzureBlobHelper azureBlobHelper)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _azureBlobHelper = azureBlobHelper;
    }

    [HttpPost("CreateUser")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenDTO>> CreateUser([FromBody] UserDTO model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        string? photoUrl = null;
        if (!string.IsNullOrEmpty(model.Photo))
        {
            var imageBytes = Convert.FromBase64String(model.Photo);
            photoUrl = await _azureBlobHelper.UploadBlobAsync(imageBytes, "users", ".jpg");
        }

        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Document = model.Document,
            PhoneNumber = model.PhoneNumber,
            Address = model.Address,
            Photo = photoUrl,
            UserType = model.UserType,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.FirstOrDefault()?.Description ?? "Error al crear el usuario.");
        }

        var roleName = model.UserType.ToString();
        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            await _roleManager.CreateAsync(new IdentityRole(roleName));
        }
        await _userManager.AddToRoleAsync(user, roleName);

        return Ok(await BuildTokenAsync(user));
    }

    [HttpPost("Login")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenDTO>> Login([FromBody] LoginDTO model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            return BadRequest("Correo o contraseña incorrectos.");
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
        if (!result.Succeeded)
        {
            return BadRequest("Correo o contraseña incorrectos.");
        }

        return Ok(await BuildTokenAsync(user));
    }

    [HttpPut]
    public async Task<ActionResult<TokenDTO>> Put([FromBody] UserDTO model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == "email")?.Value;
        if (string.IsNullOrEmpty(email))
        {
            return Unauthorized();
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return NotFound("Usuario no encontrado.");
        }

        if (!string.IsNullOrEmpty(model.Photo) && !model.Photo.StartsWith("http"))
        {
            var imageBytes = Convert.FromBase64String(model.Photo);
            user.Photo = await _azureBlobHelper.UploadBlobAsync(imageBytes, "users", ".jpg");
        }

        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.Document = model.Document;
        user.PhoneNumber = model.PhoneNumber;
        user.Address = model.Address;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.FirstOrDefault()?.Description ?? "Error al actualizar.");
        }

        return Ok(await BuildTokenAsync(user));
    }

    [HttpPost("ChangePassword")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == "email")?.Value;
        if (string.IsNullOrEmpty(email))
        {
            return Unauthorized();
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return NotFound("Usuario no encontrado.");
        }

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.FirstOrDefault()?.Description ?? "Error al cambiar la contraseña.");
        }

        return NoContent();
    }

    [HttpGet("GetUser")]
    public async Task<ActionResult<UserDTO>> GetUser()
    {
        var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == "email")?.Value;
        if (string.IsNullOrEmpty(email))
        {
            return Unauthorized();
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return NotFound("Usuario no encontrado.");
        }

        var userDto = new UserDTO
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Document = user.Document,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            Photo = user.Photo,
            UserType = user.UserType
        };

        return Ok(userDto);
    }

    private async Task<TokenDTO> BuildTokenAsync(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.Email!),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.GivenName, user.FirstName),
            new(ClaimTypes.Surname, user.LastName),
            new("Document", user.Document),
            new("Address", user.Address ?? string.Empty),
            new("Photo", user.Photo ?? string.Empty),
            new("UserType", user.UserType.ToString())
        };

        var roles = await _userManager.GetRolesAsync(user);
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["jwtKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiration = DateTime.UtcNow.AddDays(30);

        var token = new JwtSecurityToken(
            issuer: null,
            audience: null,
            claims: claims,
            expires: expiration,
            signingCredentials: creds
        );

        return new TokenDTO
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiration = expiration
        };
    }
}