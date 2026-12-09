public class GeocodingResponse {
    public string? Id { get; set; }
    public string? Title { get; set; }
    public Dictionary<string, object>? Properties { get; set; }
    public GeocodingType Type { get; set; }
    public GeocodingGeometry? Geometry { get; set; }
}