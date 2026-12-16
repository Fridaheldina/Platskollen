public interface IGeocodingClient
{
    Task<string?> GeocodeAsync(GeocodingRequest request, CancellationToken ct);
}