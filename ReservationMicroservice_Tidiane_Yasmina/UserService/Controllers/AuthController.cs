using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserService.Dtos;
using UserService.Models;
using UserService.Services;

namespace UserService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<User> _gestionnaireUtilisateurs;
    private readonly SignInManager<User> _gestionnaireConnexion;
    private readonly IJwtService _serviceJwt;

    public AuthController(
        UserManager<User> gestionnaireUtilisateurs,
        SignInManager<User> gestionnaireConnexion,
        IJwtService serviceJwt)
    {
        _gestionnaireUtilisateurs = gestionnaireUtilisateurs;
        _gestionnaireConnexion = gestionnaireConnexion;
        _serviceJwt = serviceJwt;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Inscription([FromBody] RegisterDto donnees)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var utilisateurExistant = await _gestionnaireUtilisateurs.FindByEmailAsync(donnees.Email);
        if (utilisateurExistant != null)
            return BadRequest(new { message = "Cette adresse email est déjà enregistrée." });

        var nouvelUtilisateur = new User
        {
            UserName = donnees.Email,
            Email = donnees.Email,
            FullName = donnees.FullName,
            Role = donnees.Role.Equals("Provider", StringComparison.OrdinalIgnoreCase)
                ? AppRole.Provider
                : AppRole.Client
        };

        var resultat = await _gestionnaireUtilisateurs.CreateAsync(nouvelUtilisateur, donnees.Password);

        if (!resultat.Succeeded)
            return BadRequest(new { message = "Échec de création du compte.", erreurs = resultat.Errors });

        var token = _serviceJwt.GenerateToken(nouvelUtilisateur);

        return Ok(new AuthResponseDto
        {
            Token = token,
            Email = nouvelUtilisateur.Email!,
            UserId = nouvelUtilisateur.Id,
            Role = nouvelUtilisateur.Role.ToString(),
            Expiration = DateTime.UtcNow.AddHours(24)
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Connexion([FromBody] LoginDto donnees)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var utilisateur = await _gestionnaireUtilisateurs.FindByEmailAsync(donnees.Email);
        if (utilisateur == null)
            return Unauthorized(new { message = "Identifiants incorrects." });

        var resultat = await _gestionnaireConnexion.CheckPasswordSignInAsync(utilisateur, donnees.Password, false);

        if (!resultat.Succeeded)
            return Unauthorized(new { message = "Identifiants incorrects." });

        var token = _serviceJwt.GenerateToken(utilisateur);

        return Ok(new AuthResponseDto
        {
            Token = token,
            Email = utilisateur.Email!,
            UserId = utilisateur.Id,
            Role = utilisateur.Role.ToString(),
            Expiration = DateTime.UtcNow.AddHours(24)
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> ObtenirProfil()
    {
        var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(idUtilisateur))
            return Unauthorized();

        var utilisateur = await _gestionnaireUtilisateurs.FindByIdAsync(idUtilisateur);
        if (utilisateur == null)
            return NotFound(new { message = "Compte utilisateur non trouvé." });

        return Ok(new UserProfileDto
        {
            Id = utilisateur.Id,
            Email = utilisateur.Email!,
            FullName = utilisateur.FullName,
            Role = utilisateur.Role.ToString(),
            Address = utilisateur.Address,
            City = utilisateur.City,
            PostalCode = utilisateur.PostalCode,
            Country = utilisateur.Country
        });
    }
}
