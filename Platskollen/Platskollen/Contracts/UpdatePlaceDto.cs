namespace Platskollen.Contracts;

public class UpdatePlaceDto
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string? Description { get; set; } = "";
}