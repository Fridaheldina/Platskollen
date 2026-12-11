using System.ComponentModel.DataAnnotations;

namespace Platskollen.Contracts;

public class UpdatePlaceDto
{
    [Required(ErrorMessage = "Namn är obligatoriskt.")]
    [MaxLength(100, ErrorMessage = "Namn får inte vara längre än 100 tecken.")]
    public string Name { get; set; } = "";
    
    [Required(ErrorMessage = "Kategori är obligatoriskt.")]
    public string Category { get; set; } = "";

    [MaxLength(1000, ErrorMessage = "Beskrivning får inte vara längre än 1000 tecken.")]
    public string? Description { get; set; } = "";
}