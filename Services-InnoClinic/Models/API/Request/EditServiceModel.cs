using System.ComponentModel.DataAnnotations;

namespace Services.InnoClinic.Models.API.Request;

public class EditServiceModel : AddServiceModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Id must be greater than 0.")]
    public int Id { get; set; }
}
