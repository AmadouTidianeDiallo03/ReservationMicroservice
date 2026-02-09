using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResourceService.Data;
using ResourceService.Dtos;
using ResourceService.Models;

namespace ResourceService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ResourcesController : ControllerBase
{
    private readonly ResourceDbContext _contexte;

    public ResourcesController(ResourceDbContext contexte)
    {
        _contexte = contexte;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResourceDto>>> ListerRessources(
        [FromQuery] string? category = null,
        [FromQuery] string? search = null)
    {
        var requete = _contexte.Resources.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            requete = requete.Where(r => r.Category != null && r.Category.Contains(category));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            requete = requete.Where(r => r.Title.Contains(search) ||
                                         (r.Description != null && r.Description.Contains(search)));
        }

        var ressources = await requete
            .OrderBy(r => r.DateTimeUtc)
            .Select(r => new ResourceDto
            {
                Id = r.Id,
                Title = r.Title,
                Description = r.Description,
                Price = r.Price,
                Category = r.Category,
                Location = r.Location,
                DateTimeUtc = r.DateTimeUtc,
                ImageUrl = r.ImageUrl,
                Capacity = r.Capacity,
                Booked = r.Booked,
                ProviderUserId = r.ProviderUserId
            })
            .ToListAsync();

        return Ok(ressources);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ResourceDto>> ObtenirRessource(int id)
    {
        var ressource = await _contexte.Resources.FindAsync(id);

        if (ressource == null)
            return NotFound(new { message = "Cette ressource n'existe pas." });

        return Ok(new ResourceDto
        {
            Id = ressource.Id,
            Title = ressource.Title,
            Description = ressource.Description,
            Price = ressource.Price,
            Category = ressource.Category,
            Location = ressource.Location,
            DateTimeUtc = ressource.DateTimeUtc,
            ImageUrl = ressource.ImageUrl,
            Capacity = ressource.Capacity,
            Booked = ressource.Booked,
            ProviderUserId = ressource.ProviderUserId
        });
    }

    [HttpPost]
    public async Task<ActionResult<ResourceDto>> AjouterRessource([FromBody] CreateResourceDto donnees)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var nouvelleRessource = new Resource
        {
            Title = donnees.Title,
            Description = donnees.Description,
            Price = donnees.Price,
            Category = donnees.Category,
            Location = donnees.Location,
            DateTimeUtc = donnees.DateTimeUtc,
            ImageUrl = donnees.ImageUrl,
            Capacity = donnees.Capacity,
            Booked = 0
        };

        _contexte.Resources.Add(nouvelleRessource);
        await _contexte.SaveChangesAsync();

        var resultat = new ResourceDto
        {
            Id = nouvelleRessource.Id,
            Title = nouvelleRessource.Title,
            Description = nouvelleRessource.Description,
            Price = nouvelleRessource.Price,
            Category = nouvelleRessource.Category,
            Location = nouvelleRessource.Location,
            DateTimeUtc = nouvelleRessource.DateTimeUtc,
            ImageUrl = nouvelleRessource.ImageUrl,
            Capacity = nouvelleRessource.Capacity,
            Booked = nouvelleRessource.Booked,
            ProviderUserId = nouvelleRessource.ProviderUserId
        };

        return CreatedAtAction(nameof(ObtenirRessource), new { id = nouvelleRessource.Id }, resultat);
    }

    [HttpGet("{id}/availability")]
    public async Task<ActionResult<object>> VerifierDisponibilite(int id, [FromQuery] int quantity = 1)
    {
        var ressource = await _contexte.Resources.FindAsync(id);

        if (ressource == null)
            return NotFound(new { message = "Cette ressource n'existe pas." });

        var placesDisponibles = ressource.Capacity.HasValue && ressource.Booked.HasValue
            ? ressource.Capacity.Value - ressource.Booked.Value
            : int.MaxValue;

        var estDisponible = placesDisponibles >= quantity;

        return Ok(new
        {
            resourceId = id,
            available = placesDisponibles,
            requested = quantity,
            isAvailable = estDisponible,
            price = ressource.Price
        });
    }

    [HttpPost("{id}/book")]
    public async Task<ActionResult> ReserverQuantite(int id, [FromBody] int quantity)
    {
        var ressource = await _contexte.Resources.FindAsync(id);

        if (ressource == null)
            return NotFound(new { message = "Cette ressource n'existe pas." });

        if (!ressource.Capacity.HasValue || !ressource.Booked.HasValue)
            return BadRequest(new { message = "Cette ressource ne peut pas être réservée." });

        var placesDisponibles = ressource.Capacity.Value - ressource.Booked.Value;

        if (placesDisponibles < quantity)
            return BadRequest(new { message = $"Places insuffisantes. Reste: {placesDisponibles}" });

        ressource.Booked += quantity;
        await _contexte.SaveChangesAsync();

        return Ok(new { message = "Quantité réservée avec succès.", totalReserve = ressource.Booked });
    }
}
