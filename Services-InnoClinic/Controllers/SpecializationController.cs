using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.InnoClinic.BLL;
using Services.InnoClinic.Helpers;
using Services.InnoClinic.Helpers.Constants;
using Services.InnoClinic.Models.API.Request;
using Services.InnoClinic.Models.Database;

namespace Services.InnoClinic.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class SpecializationController : ControllerBase
{
    private readonly IGenericService<Specialization> _specializationService;

    public SpecializationController(IGenericService<Specialization> specializationService)
    {
        _specializationService = specializationService;
    }

    [Authorize(Policy = AuthConstants.POLICY_RECEPTIONIST)]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var servicesList = await _specializationService.GetAllAsync();

        return Ok(servicesList);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var service = await _specializationService.GetByIdAsync(id);

        return Ok(service);
    }

    [Authorize(Policy = AuthConstants.POLICY_RECEPTIONIST)]
    [HttpPost]
    public async Task<IActionResult> Add(AddSpecializationModel request)
    {
        var mappedService = request.MapToSpecialization();
        var result = await _specializationService.AddAsync(mappedService);

        return Ok(result);
    }

    [Authorize(Policy = AuthConstants.POLICY_RECEPTIONIST)]
    [HttpPut]
    public async Task<IActionResult> ChangeStatus([FromQuery] int id, 
                                                    [FromQuery] bool status)
    {
        var result = await _specializationService.ChangeStatusAsync(id, status);

        return Ok(result);
    }

    [Authorize(Policy = AuthConstants.POLICY_RECEPTIONIST)]
    [HttpPut]
    public async Task<IActionResult> Update(EditSpecializationModel request)
    {
        var mappedService = request.MapToSpecializationWithId();
        var result = await _specializationService.UpdateAsync(mappedService);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllActive()
    {
        var servicesList = await _specializationService.GetAllActiveAsync();

        return Ok(servicesList);
    }
}
