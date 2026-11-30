using System.Security.Cryptography;
using System.Text;

namespace UserManagementAPI.Middleware;

/// <summary>
/// Simple bearer-token authentication. Requests must send:
///   Authorization: Bearer &lt;token&gt;
/// The expected token comes from configuration key "ApiToken".
/// </summary>
public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _expectedToken;

    public AuthenticationMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next = next;
        _expectedToken = config["ApiToken"] ?? "secret-token-123";
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var header = context.Request.Headers.Authorization.ToString();
        const string prefix = "Bearer ";

        if (!header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
            !TokensMatch(header[prefix.Length..].Trim(), _expectedToken))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized. Provide a valid Bearer token." });
            return;
        }

        await _next(context);
    }

    // Constant-time comparison to avoid timing attacks.
    private static bool TokensMatch(string provided, string expected) =>
        CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(provided), Encoding.UTF8.GetBytes(expected));
}
