using NetTopologySuite.IO;
using System.Diagnostics;

public class GeocodingClient : IGeocodingClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GeocodingClient> _logger;

    public GeocodingClient(
        HttpClient httpClient,
        ILogger<GeocodingClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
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

        //startar tidtagningen innnan http anropet görs
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation(
                "Anropar Geocode för koordinater {Latitude}, {Longitude}.",
                latitude,
                longitude);


            var response = await _httpClient.PostAsJsonAsync("geocode/reverse", requestBody, ct);

            stopwatch.Stop();

            //loggning av svarstiden
            _logger.LogInformation(
                "Gocode svarade med statuskod {statuskod}. Svarstid: {ElapsedMilliseconds} ms.",
                (int)response.StatusCode,
                stopwatch.ElapsedMilliseconds);

            response.EnsureSuccessStatusCode();

            GeocodingResponse[]? result = await response.Content.ReadFromJsonAsync<GeocodingResponse[]?>(ct);

            // om geocode inte hittar någon adress så returneras null
            if (result == null || !result.Any())
            {
                return null;
            }

            return result.FirstOrDefault()?.Title;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            _logger.LogError(
                ex,
                "Anropet till Geocode misslyckades efter {ElapsedMilliseconds} ms.",
                stopwatch.ElapsedMilliseconds);

            throw;
        }
    }
}