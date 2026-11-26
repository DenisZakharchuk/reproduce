using System.ComponentModel.DataAnnotations;

namespace Versioning.Models;

/// <summary>Product representation returned by API version 1.</summary>
public sealed record ProductV1Response(int Id, string Name, decimal Price);

/// <summary>Request body for creating a product with API version 1.</summary>
public sealed record CreateProductV1Request
{
    /// <summary>The product name.</summary>
    [Required, StringLength(100, MinimumLength = 1)]
    public required string Name { get; init; }

    /// <summary>The product price.</summary>
    [Range(typeof(decimal), "0.01", "999999.99")]
    public decimal Price { get; init; }
}

/// <summary>Product representation returned by API version 2.</summary>
public sealed record ProductV2Response(
    int Id,
    string Name,
    string Sku,
    decimal Price,
    string Currency);

/// <summary>Request body for creating a product with API version 2.</summary>
public sealed record CreateProductV2Request
{
    /// <summary>The product name.</summary>
    [Required, StringLength(100, MinimumLength = 1)]
    public required string Name { get; init; }

    /// <summary>The stock-keeping unit assigned to the product.</summary>
    [Required, StringLength(32, MinimumLength = 1)]
    public required string Sku { get; init; }

    /// <summary>The product price in the specified currency.</summary>
    [Range(typeof(decimal), "0.01", "999999.99")]
    public decimal Price { get; init; }

    /// <summary>The ISO 4217 currency code for the product price.</summary>
    [Required, StringLength(3, MinimumLength = 3)]
    public required string Currency { get; init; }
}
