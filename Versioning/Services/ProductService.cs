using Versioning.Models;

namespace Versioning.Services;

public sealed class ProductService : IProductService
{
    public IReadOnlyList<ProductV1Response> GetAllV1(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return [new ProductV1Response(1, "Desk lamp", 29.99m)];
    }

    public ProductV1Response? GetByIdV1(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return id == 1 ? new ProductV1Response(1, "Desk lamp", 29.99m) : null;
    }

    public ProductV1Response CreateV1(
        CreateProductV1Request request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ProductV1Response(2, request.Name, request.Price);
    }

    public IReadOnlyList<ProductV2Response> GetAllV2(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return [new ProductV2Response(1, "Desk lamp", "LAMP-001", 29.99m, "USD")];
    }

    public ProductV2Response? GetByIdV2(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return id == 1
            ? new ProductV2Response(1, "Desk lamp", "LAMP-001", 29.99m, "USD")
            : null;
    }

    public ProductV2Response CreateV2(
        CreateProductV2Request request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ProductV2Response(
            2,
            request.Name,
            request.Sku,
            request.Price,
            request.Currency);
    }
}
