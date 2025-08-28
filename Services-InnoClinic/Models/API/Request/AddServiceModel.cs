using System.ComponentModel.DataAnnotations;

namespace Services.InnoClinic.Models.API.Request;

public class AddServiceModel
{
    [Required]
    public string ServiceName { get; set; } = string.Empty;

    [Required]
    public decimal Price { get; set; }

    [Required]
    public bool IsActive { get; set; }
    
    [Required]
    public int CategoryId { get; set; }
}
