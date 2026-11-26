using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Versioning.Models;
using Versioning.Services;

namespace Versioning.Controllers;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/products")]
public sealed class ProductsV2Controller : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsV2Controller(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ProductV2Response>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<ProductV2Response>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(_productService.GetAllV2(cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ProductV2Response>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ProductV2Response> GetById(int id, CancellationToken cancellationToken)
    {
        var product = _productService.GetByIdV2(id, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    [ProducesResponseType<ProductV2Response>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<ProductV2Response> Create(
        CreateProductV2Request request,
        CancellationToken cancellationToken)
    {
        var product = _productService.CreateV2(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { version = "2.0", id = product.Id }, product);
    }
}
