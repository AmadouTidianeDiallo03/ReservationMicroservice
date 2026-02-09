using Stripe;

namespace PaymentService.Services;

public class StripePaymentService : IStripePaymentService
{
    private readonly ILogger<StripePaymentService> _journal;

    public StripePaymentService(ILogger<StripePaymentService> journal)
    {
        _journal = journal;
    }

    public async Task<(bool success, string? clientSecret, string? errorMessage)> CreatePaymentIntentAsync(
        decimal montant,
        string devise,
        string idUtilisateur,
        int idReservation)
    {
        try
        {
            var montantEnCentimes = (long)(montant * 100);

            var optionsPaiement = new PaymentIntentCreateOptions
            {
                Amount = montantEnCentimes,
                Currency = devise.ToLower(),
                AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                {
                    Enabled = true,
                },
                Metadata = new Dictionary<string, string>
                {
                    { "userId", idUtilisateur },
                    { "reservationId", idReservation.ToString() }
                }
            };

            var servicePaiement = new PaymentIntentService();
            var intentionPaiement = await servicePaiement.CreateAsync(optionsPaiement);

            _journal.LogInformation(
                "Intention de paiement créée: {PaymentIntentId} pour réservation #{ReservationId}", 
                intentionPaiement.Id, idReservation);

            return (true, intentionPaiement.ClientSecret, null);
        }
        catch (StripeException ex)
        {
            _journal.LogError(ex, 
                "Erreur Stripe lors du paiement de la réservation #{ReservationId}", idReservation);
            return (false, null, ex.Message);
        }
        catch (Exception ex)
        {
            _journal.LogError(ex, 
                "Erreur inattendue lors du paiement de la réservation #{ReservationId}", idReservation);
            return (false, null, "Une erreur technique s'est produite lors du traitement.");
        }
    }
}
