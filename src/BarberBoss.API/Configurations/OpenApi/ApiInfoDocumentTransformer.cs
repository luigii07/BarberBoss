using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace BarberBoss.API.Configurations.OpenApi;

internal sealed class ApiInfoDocumentTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Info = new OpenApiInfo
        {
            Title = "BarberBoss API",
            Version = "1.0.0",
            Description = "BarberBoss is an API for managing billing in barbershops, featuring full CRUD functionality and report generation."
        };

        return Task.CompletedTask;
    }
}
