public class GeocodingRequest
{
    public GeocodingType Type { get; set; } = GeocodingType.Address;
    public string Wkt { get; set; } = "";
    public string Epsg { get; set; } = "4326";
}