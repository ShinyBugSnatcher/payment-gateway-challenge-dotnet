using PaymentGateway.Api.Models.Enums;

namespace PaymentGateway.Api.Models.Responses;

public class PostPaymentResponse
{
    public Guid Id { get; init; }
    public PaymentStatus Status { get; init; }
    public string CardNumberLastFour { get; init; } = string.Empty;
    public int ExpiryMonth { get; init; }
    public int ExpiryYear { get; init; }
    public string Currency { get; init; } = string.Empty;
    public int Amount { get; init; }
}

public class RejectedPaymentResponse
{
    public PaymentStatus Status { get; init; } = PaymentStatus.Rejected;

    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();
}
