using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Identity;

/// <summary>Comprueba con Google que el token es válido y que se emitió para esta aplicación.</summary>
public class GoogleAuthService : IGoogleAuthService
{
    private const string TokenInfoUrl = "https://oauth2.googleapis.com/tokeninfo";
    private const string UserInfoUrl = "https://www.googleapis.com/oauth2/v3/userinfo";

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(10) };

    private readonly string? _clientId;
    private readonly ILogger<GoogleAuthService> _logger;

    public GoogleAuthService(IConfiguration configuration, ILogger<GoogleAuthService> logger)
    {
        _clientId = configuration["Google:ClientId"];
        _logger = logger;
    }

    public async Task<GoogleProfile?> GetProfileAsync(string accessToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_clientId) || string.IsNullOrWhiteSpace(accessToken))
            return null;

        try
        {
            // Sin mirar para quién se emitió, serviría el token que el usuario le dio a cualquier otra página.
            using var form = new FormUrlEncodedContent([KeyValuePair.Create("access_token", accessToken)]);
            using var check = await Http.PostAsync(TokenInfoUrl, form, cancellationToken);
            if (!check.IsSuccessStatusCode)
                return null;
            var info = await check.Content.ReadFromJsonAsync<TokenInfo>(cancellationToken);
            if (info?.Audience != _clientId || info.EmailVerified != "true" || string.IsNullOrEmpty(info.Email))
                return null;

            using var request = new HttpRequestMessage(HttpMethod.Get, UserInfoUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            using var response = await Http.SendAsync(request, cancellationToken);
            var user = response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<UserInfo>(cancellationToken)
                : null;
            return new GoogleProfile(info.Email, user?.GivenName ?? string.Empty, user?.FamilyName ?? string.Empty);
        }
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(error, "Google no respondió al verificar una cuenta");
            return null;
        }
    }

    private sealed record TokenInfo(
        [property: JsonPropertyName("aud")] string? Audience,
        [property: JsonPropertyName("email")] string? Email,
        [property: JsonPropertyName("email_verified")] string? EmailVerified);

    private sealed record UserInfo(
        [property: JsonPropertyName("given_name")] string? GivenName,
        [property: JsonPropertyName("family_name")] string? FamilyName);
}
