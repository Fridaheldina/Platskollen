namespace Platskollen.Contracts;

public class SpatialSearchRequest
{
    //sökområdet som en polygon i WKT-format WGS84, lng, lat
    public string Wkt { get; set; } = string.Empty;
}