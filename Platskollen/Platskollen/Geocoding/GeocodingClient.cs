using NetTopologySuite.IO;

public class GeocodingClient : IGeocodingClient
{
    private readonly HttpClient _httpClient;

    public GeocodingClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string?> GeocodeAsync(GeocodingRequest request, CancellationToken ct)
    {
        var geometry = new WKTReader().Read(request.Wkt);
        var longitude = geometry.Coordinate.X;
        var latitude = geometry.Coordinate.Y;

        var requestBody = new
        {
            location = new
            {
                X = longitude,
                Y = latitude,
                epsg = request.Epsg
            },
            radius = 1000,
            type = request.Type.ToString(),
            outputEpsg = 4326,
            outputType = "WKT"
        };

        var response = await _httpClient.PostAsJsonAsync("geocode/reverse", requestBody, ct);

        response.EnsureSuccessStatusCode();
        
        GeocodingResponse[]? result = await response.Content.ReadFromJsonAsync<GeocodingResponse[]?>(ct);

        // om geocode inte hittar någon adress så returneras null
        if (result == null || !result.Any())
        {
            return null;
        }

        return result.FirstOrDefault()?.Title;
    }
}