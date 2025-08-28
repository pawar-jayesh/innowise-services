using Dapper;
using Microsoft.Data.SqlClient;
using Services.InnoClinic.Helpers.Constants;
using Services.InnoClinic.Models.Database;

namespace Services.InnoClinic.DAL.Repositories;

public class ServicesRepository : IGenericRepository<Service>
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ServicesRepository> _logger;

    public ServicesRepository(IConfiguration configuration, ILogger<ServicesRepository> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    private SqlConnection GetConnection()
    {
        return new SqlConnection(_configuration.GetConnectionString(ServiceConstants.DATABASE_KEY));
    }

    public async Task<List<Service>> GetAllAsync()
    {
        using var connection = GetConnection();

        var allServices = await connection.QueryAsync<Service>("SELECT * FROM SERVICES");

        return allServices.ToList();
    }

    public async Task<Service> GetByIdAsync(int id)
    {
        using (var connection = GetConnection())
        {
            connection.Open();

            var service = await connection.QueryFirstOrDefaultAsync<Service>
                ("SELECT * FROM SERVICES WHERE ID = @Id", 
                new { Id = id});

            return service!;
        }
    }

    public async Task<bool> AddAsync(Service model)
    {
        try
        {
            using var connection = GetConnection();

            var rowsAffected = await connection.ExecuteAsync
                ("INSERT INTO SERVICES (ServiceName, Price, IsActive, SpecializationId, CategoryId) " +
                "VALUES (@ServiceName, @Price, @IsActive, @SpecializationId, @CategoryId)",
                model);

            return rowsAffected > 0;
        }
        catch(Exception ex)
        {
            _logger.LogError("Service Add ERROR: " + ex.Message);
            return false;
        }
    }

    public async Task<bool> ChangeStatusAsync(int id, bool status)
    {
        try
        {
            using var connection = GetConnection();

            var rowsAffected = await connection.ExecuteAsync
                ("UPDATE SERVICES SET IsActive=@IsActive WHERE Id=@Id",
                new { IsActive = status, Id = id});

            return rowsAffected > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError("Service Status change ERROR: " + ex.Message);

            return false;
        }
    }

    public async Task<bool> UpdateAsync(Service model)
    {
        try
        {
            using var connection = GetConnection();

            var rowsAffected = await connection.ExecuteAsync(
                "UPDATE SERVICES SET " +
                "ServiceName=@ServiceName, " +
                "Price=@Price, " +
                "CategoryId=@CategoryId, " +
                "IsActive=@IsActive " +
                "WHERE Id=@Id"
                , model);

            return rowsAffected > 0;
        }
        catch(Exception ex)
        {
            _logger.LogError("Service Update ERROR: " + ex.Message);

            return false;
        }
    }

    public async Task<List<Service>> GetAllActiveAsync()
    {
        using var connection = GetConnection();

        var allServices = await connection.QueryAsync<Service>("SELECT * FROM SERVICES WHERE IsActive = 1");

        return allServices.ToList();
    }
}
