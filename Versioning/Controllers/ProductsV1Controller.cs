using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Versioning.Models;
using Versioning.Services;

namespace Versioning.Controllers;

[ApiController]
[ApiVersion("1.0", Deprecated = true)]
[Route("api/v{version:apiVersion}/products")]
public sealed class ProductsV1Controller : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsV1Controller(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ProductV1Response>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<ProductV1Response>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(_productService.GetAllV1(cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ProductV1Response>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ProductV1Response> GetById(int id, CancellationToken cancellationToken)
    {
        var product = _productService.GetByIdV1(id, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    [ProducesResponseType<ProductV1Response>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<ProductV1Response> Create(
        CreateProductV1Request request,
        CancellationToken cancellationToken)
    {
        var product = _productService.CreateV1(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { version = "1.0", id = product.Id }, product);
    }
}
