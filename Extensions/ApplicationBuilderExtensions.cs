using AuthCrudApi.Middleware;

namespace AuthCrudApi.Extensions;

/// <summary>
/// HTTP request pipeline extensions for AuthCrudApi.
/// </summary>
public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Registers global exception handling and structured request logging middleware.
    /// </summary>
    public static IApplicationBuilder UseApiPipeline(this IApplicationBuilder app)
    {
        app.UseMiddleware<GlobalExceptionMiddleware>();
        app.UseMiddleware<RequestLoggingMiddleware>();
        return app;
    }

    /// <summary>
    /// Enables Swagger JSON and customized Swagger UI across all environments including Production.
    /// </summary>
    public static IApplicationBuilder UseSwaggerDocumentation(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "AuthCrudApi v1");
            options.DocumentTitle = "AuthCrudApi — API Reference";
            options.RoutePrefix = "swagger";
            options.DisplayRequestDuration();
            options.EnableDeepLinking();
            options.EnablePersistAuthorization();
            options.InjectStylesheet("/swagger-ui/custom.css");
        });

        return app;
    }
}
