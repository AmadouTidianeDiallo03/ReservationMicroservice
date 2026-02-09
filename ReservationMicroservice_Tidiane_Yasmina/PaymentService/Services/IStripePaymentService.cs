namespace PaymentService.Services;

public interface IStripePaymentService
{
    Task<(bool success, string? clientSecret, string? errorMessage)> CreatePaymentIntentAsync(
        decimal amount,
        string currency,
        string userId,
        int reservationId);
}
