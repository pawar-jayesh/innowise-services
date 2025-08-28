using System.ComponentModel.DataAnnotations;

namespace Services.InnoClinic.Models.API.Request;

public class EditSpecializationModel : AddSpecializationModel
{
    [Range(2, int.MaxValue, ErrorMessage = "Id must be greater than 2.")]
    public int Id { get; set; }
}
