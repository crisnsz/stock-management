using StockManagement.Application.Products;
using StockManagement.Domain.Enums;

namespace StockManagement.Api.Endpoints;

public static class ProductStatusEndpoints
{
    public static IEndpointRouteBuilder MapProductStatusEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/product-statuses").WithTags("ProductStatuses");

        group.MapGet(string.Empty, () =>
        {
            var items = new[]
            {
                new ProductStatusDto((int)ProductStatus.Active, nameof(ProductStatus.Active), "Activo"),
                new ProductStatusDto((int)ProductStatus.Disabled, nameof(ProductStatus.Disabled), "Deshabilitado"),
                new ProductStatusDto((int)ProductStatus.Discontinued, nameof(ProductStatus.Discontinued), "Descontinuado")
            };

            return Results.Ok(items);
        });

        return app;
    }
}
