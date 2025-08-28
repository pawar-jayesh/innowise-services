namespace Services.InnoClinic.Models.Database;

public class ServiceCategory
{
    public int Id { get; set; }
    public required string CategoryName { get; set; }
    public int TimeSlotSize { get; set; }  // in minutes
}
