using Microsoft.AspNetCore.Mvc;
using Services.InnoClinic.Models.API;

namespace Services.InnoClinic.BLL;

public interface IGenericService<T> where T : class
{
    Task<ApiResponse> GetAllAsync();
    Task<ApiResponse> GetByIdAsync(int id);
    Task<ApiResponse> AddAsync(T model);
    Task<ApiResponse> ChangeStatusAsync(int id, bool status);
    Task<ApiResponse> UpdateAsync(T model);
    Task<ApiResponse> GetAllActiveAsync();

}
