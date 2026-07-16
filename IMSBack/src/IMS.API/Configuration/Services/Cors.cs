namespace IMS.API.Configuration.Services;

public static class Cors
{
    public static readonly string PROD_CORS_POLICY = "prodcors";
    public static readonly string DEV_CORS_POLICY= "devcors";
    const string CORS_METHODS_ALLOWED_GET = "GET";
    const string CORS_METHODS_ALLOWED_POST = "POST";
    const string CORS_METHODS_ALLOWED_PUT = "PUT";

    private static readonly string[] localhostOriginsAllowed = new[] { "http://localhost:4200", "https://localhost:4200", "capacitor://localhost" };
    private static readonly string[] prodHostOriginsAllowed = new[] { "https://inventorymanagement.tonymdesigns", "capacitor://localhost" };
    private static readonly string[] requestHeadersAllowed = new[] { "Content-Type" };
    
    public static IServiceCollection AddCorsPolicies(this IServiceCollection services)
    {
        services.AddCors(policy =>
        {
            policy.AddPolicy(DEV_CORS_POLICY, builder =>
            {
                builder.WithOrigins(localhostOriginsAllowed);
                builder.WithMethods(CORS_METHODS_ALLOWED_GET, CORS_METHODS_ALLOWED_POST, CORS_METHODS_ALLOWED_PUT);
                builder.WithHeaders(requestHeadersAllowed);
            });
            
            policy.AddPolicy(PROD_CORS_POLICY, builder =>
            {
                builder.WithOrigins(prodHostOriginsAllowed);
                builder.WithMethods(CORS_METHODS_ALLOWED_GET, CORS_METHODS_ALLOWED_POST, CORS_METHODS_ALLOWED_PUT);
                builder.WithHeaders((requestHeadersAllowed));
            });
        });
        return services;
    }
}