using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MiniPlantHub.Filters;

public class CustomHeaderOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // Chỉ áp dụng cho Cart endpoints
        if (context.ApiDescription.RelativePath.StartsWith("api/Cart"))
        {
            if (operation.Parameters == null)
                operation.Parameters = new List<OpenApiParameter>();

            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "X-Session-Id",
                In = ParameterLocation.Header,
                Required = false,
                Description = "Session ID để xác định giỏ hàng của user",
                Schema = new OpenApiSchema
                {
                    Type = "string",
                    Default = new Microsoft.OpenApi.Any.OpenApiString("fixed-session-123")
                }
            });
        }
    }
}