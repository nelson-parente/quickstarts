using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Dapr.Client;

var client = DaprClient.CreateInvokeHttpClient(appId: "order-processor");

for (int i = 1; i <= 20; i++) {
    var order = new Order(i);

    var cts = new CancellationTokenSource();
    Console.CancelKeyPress += (object? sender, ConsoleCancelEventArgs e) => cts.Cancel();

    // Invoking a service
    // A body with a known length lets the sidecar replay the request when it retries
    var content = new StringContent(JsonSerializer.Serialize(order), Encoding.UTF8, "application/json");
    var response = await client.PostAsync("/orders", content, cts.Token);

    Console.WriteLine((response.IsSuccessStatusCode ? "Order passed: " : $"Order failed ({(int)response.StatusCode}): ") + order);

    await Task.Delay(TimeSpan.FromSeconds(1));
}

public record Order([property: JsonPropertyName("orderId")] int OrderId);
