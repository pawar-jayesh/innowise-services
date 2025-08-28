using Services.InnoClinic.DAL;
using Services.InnoClinic.Models.API;
using Services.InnoClinic.Models.Database;
using System.Reflection;

namespace Services.InnoClinic.BLL.Services;

public class SpecializationService : IGenericService<Specialization>
{
    private readonly IGenericRepository<Specialization> _specializationRepository;

    public SpecializationService(IGenericRepository<Specialization> specializationRepository)
    {
        _specializationRepository = specializationRepository;
    }

    public async Task<ApiResponse> AddAsync(Specialization model)
    {
        var addResult = await _specializationRepository.AddAsync(model);

        if (!addResult)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Failed to add Specialization. Try again later")
            };

        return new ApiResponse
        {
            Success = true,
            Response = new ErrorMessage("Specialization Added Successfully")
        };
    }

    public async Task<ApiResponse> ChangeStatusAsync(int id, bool status)
    {
        if(id == 1)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Invalid Specialization Id")
            };

        var doesExist = await _specializationRepository.GetByIdAsync(id);
        if (doesExist is null)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Specialization not found")
            };

        var updateResult = await _specializationRepository.ChangeStatusAsync(id, status);

        if (!updateResult)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Failed to update Specialization. Try again later")
            };

        return new ApiResponse
        {
            Success = true,
            Response = new ErrorMessage("Specialization Updated Successfully")
        };
    }

    public async Task<ApiResponse> GetAllActiveAsync()
    {
        var list = await _specializationRepository.GetAllActiveAsync();

        return new ApiResponse
        {
            Success = true,
            Response = list
        };
    }

    public async Task<ApiResponse> GetAllAsync()
    {
        var list = await _specializationRepository.GetAllAsync();

        return new ApiResponse
        {
            Success = true,
            Response = list
        };
    }

    public async Task<ApiResponse> GetByIdAsync(int id)
    {
        if (id == 1)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Invalid Specialization Id")
            };

        var service = await _specializationRepository.GetByIdAsync(id);

        if (service is null)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Specialization not found")
            };

        return new ApiResponse
        {
            Success = true,
            Response = service
        };
    }

    public async Task<ApiResponse> UpdateAsync(Specialization model)
    {
        if (model.Id == 1)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Invalid Specialization Id")
            };

        var doesExist = await _specializationRepository.GetByIdAsync(model.Id);
        if (doesExist is null)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Specialization not found")
            };

        var updateResult = await _specializationRepository.UpdateAsync(model);

        if (!updateResult)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Failed to update Specialization. Try again later")
            };

        return new ApiResponse
        {
            Success = true,
            Response = new ErrorMessage("Specialization Updated Successfully")
        };
    }
}
