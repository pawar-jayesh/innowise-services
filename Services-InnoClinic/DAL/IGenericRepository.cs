namespace Services.InnoClinic.DAL;

public interface IGenericRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T> GetByIdAsync(int id);
    Task<bool> AddAsync(T model);
    Task<bool> ChangeStatusAsync(int id, bool status);
    Task<bool> UpdateAsync(T model);
    Task<List<T>> GetAllActiveAsync();

}
