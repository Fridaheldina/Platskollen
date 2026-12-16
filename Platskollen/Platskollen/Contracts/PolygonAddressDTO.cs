namespace Platskollen.Contracts;

public class PolygonAddressRequest
{
    // Tar emot polygonens geometri i WKT-format.
    public string Wkt { get; set; } = string.Empty;
}