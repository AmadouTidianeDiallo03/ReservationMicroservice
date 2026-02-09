using System.Text;
using System.Text.Json;

namespace ReservationService.Services;

public class ResourceServiceClient : IResourceServiceClient
{
    private readonly HttpClient _client;
    private readonly ILogger<ResourceServiceClient> _journal;

    private static readonly JsonSerializerOptions OptionsJson = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ResourceServiceClient(HttpClient client, ILogger<ResourceServiceClient> journal)
    {
        _client = client;
        _journal = journal;
    }

    public async Task<ResourceAvailabilityDto?> CheckAvailabilityAsync(int resourceId, int quantity)
    {
        try
        {
            var reponse = await _client.GetAsync($"/api/resources/{resourceId}/availability?quantity={quantity}");

            if (!reponse.IsSuccessStatusCode)
            {
                _journal.LogWarning(
                    "Échec vérification disponibilité ressource #{ResourceId}. Code: {StatusCode}", 
                    resourceId, reponse.StatusCode);
                return null;
            }

            var contenu = await reponse.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ResourceAvailabilityDto>(contenu, OptionsJson);
        }
        catch (Exception ex)
        {
            _journal.LogError(ex, "Erreur lors de la vérification de la ressource #{ResourceId}", resourceId);
            return null;
        }
    }

    public async Task<bool> BookResourceAsync(int resourceId, int quantity)
    {
        try
        {
            var contenu = new StringContent(
                JsonSerializer.Serialize(quantity), 
                Encoding.UTF8, 
                "application/json");

            var reponse = await _client.PostAsync($"/api/resources/{resourceId}/book", contenu);
            return reponse.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _journal.LogError(ex, "Erreur lors de la réservation de la ressource #{ResourceId}", resourceId);
            return false;
        }
    }
}
