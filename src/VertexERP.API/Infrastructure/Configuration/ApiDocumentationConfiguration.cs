using Scalar.AspNetCore;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace VertexERP.API.Infrastructure.Configuration;

public static class ApiDocumentationConfiguration
{
    public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
    {
        services.AddOpenApi("v1", options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "VertexERP API";
                document.Info.Version = "v1";
                document.Info.Description = "VertexERP system API";
                return Task.CompletedTask;
            });
        });

        return services;
    }

    public static WebApplication UseApiDocumentation(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();                                   // /openapi/v1.json
            app.MapScalarApiReference(o => o.WithTitle("VertexERP API")); // /scalar/v1

            // Swagger UI reads the same built-in OpenAPI document
            app.UseSwaggerUI(o =>
            {
                o.SwaggerEndpoint("/openapi/v1.json", "VertexERP API v1");
                o.RoutePrefix = "swagger";                      // /swagger
                o.DocumentTitle = "VertexERP API - Swagger";    // browser tab title

                o.DocExpansion(DocExpansion.None);              // collapse all tags on load
                o.DefaultModelsExpandDepth(-1);                 // hide the "Schemas" section
                o.DisplayRequestDuration();                     // show how long "Try it out" took
                o.EnableDeepLinking();                          // link straight to an operation
                o.EnableFilter();                               // search box for tags/endpoints
                o.EnablePersistAuthorization();                 // keep the token after page refresh
                o.EnableTryItOutByDefault();                    // "Try it out" already enabled
            });
        }

        return app;
    }
}
