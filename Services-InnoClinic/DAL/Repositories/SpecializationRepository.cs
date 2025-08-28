using Dapper;
using Microsoft.Data.SqlClient;
using Services.InnoClinic.Helpers.Constants;
using Services.InnoClinic.Models.Database;

namespace Services.InnoClinic.DAL.Repositories;

public class SpecializationRepository : IGenericRepository<Specialization>
{
    private readonly ILogger<SpecializationRepository> _logger;
    private readonly IConfiguration _configuration;

    public SpecializationRepository(ILogger<SpecializationRepository> logger,
                                                IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    private SqlConnection GetConnection()
    {
        return new SqlConnection(_configuration.GetConnectionString(ServiceConstants.DATABASE_KEY));
    }

    public async Task<bool> AddAsync(Specialization model)
    {
        try
        {
            using var connection = GetConnection();

            var rowsAffected = await connection.ExecuteAsync
                ("INSERT INTO Specializations (SpecializationName, IsActive) " +
                "VALUES (@SpecializationName, @IsActive)",
                model);

            return rowsAffected > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError("Specialization Add ERROR: " + ex.Message);
            return false;
        }
    }

    public async Task<bool> ChangeStatusAsync(int id, bool status)
    {
        try
        {
            using var connection = GetConnection();

            var rowsAffected = await connection.ExecuteAsync
                ("UPDATE Specializations SET IsActive=@IsActive WHERE Id=@Id",
                new { IsActive = status, Id = id });

            return rowsAffected > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError("Specialization Status change ERROR: " + ex.Message);

            return false;
        }
    }

    public async Task<List<Specialization>> GetAllActiveAsync()
    {
        using var connection = GetConnection();

        var allSpecializations = await connection.QueryAsync<Specialization>
            ("SELECT * FROM Specializations WHERE IsActive = 1");

        return allSpecializations.ToList();
    }

    public async Task<List<Specialization>> GetAllAsync()
    {
        using var connection = GetConnection();

        var allSpecializations = await connection.QueryAsync<Specialization>("SELECT * FROM Specializations");

        return allSpecializations.ToList();
    }

    public async Task<Specialization> GetByIdAsync(int id)
    {
        using (var connection = GetConnection())
        {
            connection.Open();

            var specialization = await connection.QueryFirstOrDefaultAsync<Specialization>
                ("SELECT * FROM Specializations WHERE ID = @Id",
                new { Id = id });

            return specialization!;
        }
    }

    public async Task<bool> UpdateAsync(Specialization model)
    {
        try
        {
            using var connection = GetConnection();

            var rowsAffected = await connection.ExecuteAsync(
                "UPDATE Specializations SET " +
                "SpecializationName=@SpecializationName, " +
                "IsActive=@IsActive " +
                "WHERE Id=@Id"
                , model);

            return rowsAffected > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError("Specialization Update ERROR: " + ex.Message);

            return false;
        }
    }
}
