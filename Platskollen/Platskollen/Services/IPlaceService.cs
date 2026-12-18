using Platskollen.Contracts;
public interface IPlaceService
{
    Task<List<PlaceDto>> GetAllAsync(CancellationToken ct);
    Task<PlaceDto?> GetByIdAsync(int id, CancellationToken ct);

    Task<string?> GetAddressAsync(
        double latitude,
        double longitude,
        CancellationToken ct);

    Task<string?> GetPolygonAddressAsync(
        string wkt,
        CancellationToken ct);

    Task<(PlaceDto? Place, string? Error)> CreateAsync(
        CreatePlaceDto request, 
        CancellationToken ct);

    Task<(PlaceDto? Place, string? Error)> UpdateAsync(
        int id,
        UpdatePlaceDto request,
        CancellationToken ct);

    Task<(PlaceDto? Place, string? Error)> DeleteAsync(
        int id,
        CancellationToken ct);

    Task<(List<PlaceDto>? Places, string? Error)> SearchWithinAsync(
        string wkt,
        CancellationToken ct);
}