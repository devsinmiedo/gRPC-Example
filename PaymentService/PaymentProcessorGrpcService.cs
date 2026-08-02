using Grpc.Core;
using Shared.Grpc;

namespace PaymentService.Grpc;

public sealed class PaymentProcessorGrpcService : PaymentProcessor.PaymentProcessorBase
{
    public override Task<AuthorizePaymentReply> AuthorizePayment(AuthorizePaymentRequest request, ServerCallContext context)
    {
        var approved = request.AmountCents > 0 && request.AmountCents <= 250_000;
        var paymentId = approved ? $"pay_{Guid.NewGuid():N}" : string.Empty;
        var message = approved
            ? $"Payment approved for order {request.OrderId}."
            : $"Payment declined for order {request.OrderId}.";

        return Task.FromResult(new AuthorizePaymentReply
        {
            Approved = approved,
            PaymentId = paymentId,
            Message = message
        });
    }
}