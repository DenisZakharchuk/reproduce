using Versioning.Models;

namespace Versioning.Services;

public interface IProductService
{
    IReadOnlyList<ProductV1Response> GetAllV1(CancellationToken cancellationToken);
    ProductV1Response? GetByIdV1(int id, CancellationToken cancellationToken);
    ProductV1Response CreateV1(CreateProductV1Request request, CancellationToken cancellationToken);

    IReadOnlyList<ProductV2Response> GetAllV2(CancellationToken cancellationToken);
    ProductV2Response? GetByIdV2(int id, CancellationToken cancellationToken);
    ProductV2Response CreateV2(CreateProductV2Request request, CancellationToken cancellationToken);
}
