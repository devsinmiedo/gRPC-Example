using Microsoft.AspNetCore.Server.Kestrel.Core;
using PaymentService.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
	options.ListenLocalhost(5202, listenOptions =>
	{
		listenOptions.Protocols = HttpProtocols.Http2;
	});
});

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<PaymentProcessorGrpcService>();
app.MapGet("/", () => Results.Ok(new { service = "PaymentService", status = "running" }));

app.Run();
