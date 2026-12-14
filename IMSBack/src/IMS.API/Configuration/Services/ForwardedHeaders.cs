using Microsoft.AspNetCore.HttpOverrides;

namespace IMS.API.Configuration.Services;

/// <summary>
/// Configures how the API trusts headers set by the nginx reverse proxy.
/// </summary>
public static class ForwardedHeaders
{
    /// <summary>
    /// Maps <c>X-Forwarded-Proto</c> to <c>Request.Scheme</c> and <c>X-Forwarded-Prefix</c> to
    /// <c>Request.PathBase</c>, so generated links match the URL the client actually used.
    /// Known proxies are cleared because nginx reaches the API over the Docker network,
    /// where the API port is not published to the host.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddForwardedHeaderOptions(this IServiceCollection services)
    {
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto |
                Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedPrefix;
            options.KnownNetworks.Clear();
            options.KnownProxies.Clear();
        });

        return services;
    }
}
