using Services.InnoClinic.Models.API.Request;
using Services.InnoClinic.Models.Database;

namespace Services.InnoClinic.Helpers;

public static class DtoMapper
{

    public static Service MapToService(this AddServiceModel addServiceModel)
    {
        return new Service
        {
            IsActive = addServiceModel.IsActive,
            Price = addServiceModel.Price,
            ServiceName = addServiceModel.ServiceName,
            CategoryId = addServiceModel.CategoryId,
            SpecializationId = 1        // Default - No Specialization
        };
    } 

    public static Service MapToServiceWithId(this EditServiceModel editServiceModel)
    {
        var mapped = editServiceModel.MapToService();
        mapped.Id = editServiceModel.Id;

        return mapped;
    }

    public static Specialization MapToSpecialization(this AddSpecializationModel addSpecializationModel)
    {
        return new Specialization
        {
            IsActive = addSpecializationModel.IsActive,
            SpecializationName = addSpecializationModel.SpecializationName
        };
    }

    public static Specialization MapToSpecializationWithId(this EditSpecializationModel addSpecializationModel)
    {
        var mapped = addSpecializationModel.MapToSpecialization();
        mapped.Id = addSpecializationModel.Id;

        return mapped;
    }

}
