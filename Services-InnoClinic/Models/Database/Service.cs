namespace Services.InnoClinic.Models.Database;

public class Service
{
    public int Id { get; set; }
    public required string ServiceName { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }

    public int SpecializationId { get; set; }
    public int CategoryId { get; set; }

    // Optional: Navigation Properties (if needed for joins)
    //public Specialization Specialization { get; set; }
    //public ServiceCategory Category { get; set; }
}
