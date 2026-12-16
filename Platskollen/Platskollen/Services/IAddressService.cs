public interface IAddressService
{
    Task<string?> GetAddressAsync(string wkt, string epsg, CancellationToken ct);
}