# API versioning sample

Run the standalone .NET 10 API:

```sh
dotnet run --project Versioning.csproj --launch-profile http
```

The route version selects a separate contract: `/api/v1.0/products` returns
the original product shape, while `/api/v2.0/products` adds SKU and currency.
Version 1 is marked deprecated. API version reporting adds
`api-supported-versions` and `api-deprecated-versions` response headers.

`[ApiController]` applies data-annotation validation to create requests and
returns a validation problem response for invalid payloads. In Development,
the separate OpenAPI documents are available at `/openapi/v1.json` and
`/openapi/v2.json`; each describes only its matching API version.

Use `Versioning.http` to exercise both contracts, validation, and OpenAPI
discovery.
