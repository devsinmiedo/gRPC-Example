using Grpc.Core;
using Grpc.Net.Client;
using Shared.Grpc;

AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var paymentServiceUrl = builder.Configuration["Grpc:PaymentServiceUrl"] ?? "http://localhost:5202";
using var paymentChannel = GrpcChannel.ForAddress(paymentServiceUrl);
var paymentClient = new PaymentProcessor.PaymentProcessorClient(paymentChannel);

app.MapGet("/", () => Results.Ok(new { service = "OrderService", status = "running" }));

app.MapPost("/orders", async (CreateOrderRequest request) =>
{
	if (string.IsNullOrWhiteSpace(request.ProductName))
	{
		return Results.BadRequest(new { message = "ProductName is required." });
	}

	if (request.AmountCents <= 0)
	{
		return Results.BadRequest(new { message = "AmountCents must be greater than zero." });
	}

	var orderId = $"ord_{Guid.NewGuid():N}";
	var currency = string.IsNullOrWhiteSpace(request.Currency) ? "TRY" : request.Currency;

	try
	{
		var paymentReply = await paymentClient.AuthorizePaymentAsync(new AuthorizePaymentRequest
		{
			OrderId = orderId,
			ProductName = request.ProductName,
			AmountCents = request.AmountCents,
			Currency = currency
		});

		if (!paymentReply.Approved)
		{
			return Results.Problem(
				title: "Payment declined",
				detail: paymentReply.Message,
				statusCode: StatusCodes.Status402PaymentRequired);
		}

		return Results.Created($"/orders/{orderId}", new CreateOrderResponse(
			OrderId: orderId,
			ProductName: request.ProductName,
			AmountCents: request.AmountCents,
			Currency: currency,
			PaymentApproved: paymentReply.Approved,
			PaymentId: paymentReply.PaymentId,
			Message: paymentReply.Message));
	}
	catch (RpcException ex)
	{
		return Results.Problem(
			title: "Payment service unavailable",
			detail: ex.Status.Detail,
			statusCode: StatusCodes.Status503ServiceUnavailable);
	}
});

app.Run();

public sealed record CreateOrderRequest(string ProductName, long AmountCents, string? Currency);

public sealed record CreateOrderResponse(
	string OrderId,
	string ProductName,
	long AmountCents,
	string Currency,
	bool PaymentApproved,
	string PaymentId,
	string Message);