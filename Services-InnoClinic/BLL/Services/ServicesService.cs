using Services.InnoClinic.DAL;
using Services.InnoClinic.Models.API;
using Services.InnoClinic.Models.Database;
using System.Reflection;

namespace Services.InnoClinic.BLL.Services;

public class ServicesService : IGenericService<Service>
{
    private readonly IGenericRepository<Service> _serviceRepository;

    public ServicesService(IGenericRepository<Service> service)
    {
        _serviceRepository = service;
    }

    public async Task<ApiResponse> GetAllAsync()
    {
        var list = await _serviceRepository.GetAllAsync();

        return new ApiResponse
        {
            Success = true,
            Response = list
        };
    }

    public async Task<ApiResponse> GetByIdAsync(int id)
    {
        var service = await _serviceRepository.GetByIdAsync(id);

        if (service is null)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Service not found")
            };

        return new ApiResponse
        {
            Success = true,
            Response = service
        };
    }

    public async Task<ApiResponse> AddAsync(Service model)
    {
        var addResult = await _serviceRepository.AddAsync(model);

        if (!addResult)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Failed to add service. Try again later")
            };

        return new ApiResponse
        {
            Success = true,
            Response = new ErrorMessage("Service Added Successfully")
        };
    }

    public async Task<ApiResponse> ChangeStatusAsync(int id, bool status)
    {
        var doesExist = await _serviceRepository.GetByIdAsync(id);
        if(doesExist is null)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Invalid Service Id")
            };

        var updateResult = await _serviceRepository.ChangeStatusAsync(id, status);

        if (!updateResult)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Failed to update service. Try again later")
            };

        return new ApiResponse
        {
            Success = true,
            Response = new ErrorMessage("Service Updated Successfully")
        };
    }

    public async Task<ApiResponse> UpdateAsync(Service model)
    {
        var doesExist = await _serviceRepository.GetByIdAsync(model.Id);
        if (doesExist is null)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Invalid Service Id")
            };

        var updateResult = await _serviceRepository.UpdateAsync(model);

        if (!updateResult)
            return new ApiResponse
            {
                Success = false,
                Errors = new ErrorMessage("Failed to update service. Try again later")
            };

        return new ApiResponse
        {
            Success = true,
            Response = new ErrorMessage("Service Updated Successfully")
        };
    }

    public async Task<ApiResponse> GetAllActiveAsync()
    {
        var list = await _serviceRepository.GetAllActiveAsync();

        return new ApiResponse
        {
            Success = true,
            Response = list
        };
    }

}
