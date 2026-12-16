public class AddressService : IAddressService
{
    private readonly IGeocodingClient _geocodingClient;

    public AddressService(IGeocodingClient geocodingClient)
    {
        _geocodingClient = geocodingClient;
    }

    public async Task<string?> GetAddressAsync(string wkt, string epsg, CancellationToken ct)
    {
        var request = new GeocodingRequest
        {
            Type = GeocodingType.Address,
            Wkt = wkt,
            Epsg = epsg
        };
        
        return await _geocodingClient.GeocodeAsync(request, ct);
    }
}