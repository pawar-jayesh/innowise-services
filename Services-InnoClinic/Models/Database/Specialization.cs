namespace Services.InnoClinic.Models.Database;

public class Specialization
{
    public int Id { get; set; }
    public required string SpecializationName { get; set; }
    public bool IsActive { get; set; }
}