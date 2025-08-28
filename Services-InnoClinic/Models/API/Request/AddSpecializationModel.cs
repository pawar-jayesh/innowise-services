using System.ComponentModel.DataAnnotations;

namespace Services.InnoClinic.Models.API.Request;

public class AddSpecializationModel
{
    [Required]
    public string SpecializationName { get; set; } = string.Empty;

    [Required]
    public bool IsActive { get; set; }
}
