namespace Ecommerce.Application.Contracts;

public interface IGeoLocationService
{
    Task<GeoLocationResult> GetLocationByIpAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<string> GetCountryByPostalCodeAsync(string postalCode, string countryCode, CancellationToken cancellationToken = default);
}

public record GeoLocationResult
{
    public string? Country { get; init; }
    public string? City { get; init; }
    public string? Region { get; init; }
    public string? PostalCode { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public string? TimeZone { get; init; }
}

public interface IWebhookService
{
    Task SendWebhookAsync(string url, object payload, Dictionary<string, string>? headers = null, CancellationToken cancellationToken = default);
    Task SendWebhookWithRetryAsync(string url, object payload, int maxRetries = 3, CancellationToken cancellationToken = default);
}

public interface IBotDetectionService
{
    Task<bool> IsBotAsync(string userAgent, CancellationToken cancellationToken = default);
    Task<bool> IsSuspiciousRequestAsync(string ipAddress, string userAgent, CancellationToken cancellationToken = default);
}

public interface IQueueService
{
    Task EnqueueAsync<T>(T message, string queueName, CancellationToken cancellationToken = default) where T : class;
    Task<T?> DequeueAsync<T>(string queueName, CancellationToken cancellationToken = default) where T : class;
    Task<int> GetQueueCountAsync(string queueName, CancellationToken cancellationToken = default);
}
