using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Loan_Backend_API.Filters
{
    public class HealthCheckDocumentFilter : IDocumentFilter
    {
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            var path = new OpenApiPathItem();

            path.Operations.Add(
                OperationType.Get,
                new OpenApiOperation
                {
                    Tags = [new() { Name = "Monitoring" }],
                    Summary = "Return API health state and its dependencies.",
                    Description = "Used by orchesters (e.g., kubernetes) to liveness/readiness checks.",
                    Responses = new OpenApiResponses
                    {
                        ["200"] = new OpenApiResponse { Description = "Healthy / Degraded" },
                        ["503"] = new OpenApiResponse { Description = "Unhelathy" }
                    }
                });
            swaggerDoc.Paths.Add("/hc", path);
        }
    }
}
