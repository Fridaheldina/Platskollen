
using System.Text.Json.Serialization;

[JsonConverter(typeof(JsonStringEnumConverter<GeocodingType>))]
public enum GeocodingType
{
    Address,
    Estate,
}