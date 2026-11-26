# DataProvider

## Consuming the MemoryPack customers endpoint

The `GET /api/customers/memorypack` endpoint returns a `List<Customer>` encoded
with MemoryPack and uses the `application/x-memorypack` content type. The client
must use a matching MemoryPack contract; keep its member order and types in sync
with the API model (sharing a contracts assembly is preferable when both projects
are under your control).

Add the `MemoryPack` package to the client project, then define the matching
contract:

```csharp
using MemoryPack;

[MemoryPackable]
public partial class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? ConsumtionGroup { get; set; }
    public string? PaymentData { get; set; }
}
```

Wrap a long-lived or `IHttpClientFactory`-managed `HttpClient` in a typed client
and deserialize the response bytes with MemoryPack:

```csharp
using MemoryPack;

public sealed class CustomerApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<Customer>> GetCustomersAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            "api/customers/memorypack",
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        return MemoryPackSerializer.Deserialize<List<Customer>>(payload)
            ?? throw new InvalidDataException("The customers response was empty.");
    }
}
```

Configure the typed client with the API's base address, for example:

```csharp
services.AddHttpClient<CustomerApiClient>(client =>
    client.BaseAddress = new Uri("https://localhost:7000/"));
```

Then call `GetCustomersAsync(cancellationToken)` from your application code.
