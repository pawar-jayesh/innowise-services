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
public class ServicesController : ControllerBase
{
    private readonly IGenericService<Service> _servicesService;

    public ServicesController(IGenericService<Service> service)
    {
        _servicesService = service;
    }

    [Authorize(Policy = AuthConstants.POLICY_DOCTOR_RECEPTIONIST)]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var servicesList = await _servicesService.GetAllAsync();

        return Ok(servicesList);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var service = await _servicesService.GetByIdAsync(id);

        return Ok(service);
    }

    [Authorize(Policy = AuthConstants.POLICY_RECEPTIONIST)]
    [HttpPost]
    public async Task<IActionResult> Add(AddServiceModel request)
    {
        var mappedService = request.MapToService();
        var result = await _servicesService.AddAsync(mappedService);

        return Ok(result);
    }

    [Authorize(Policy = AuthConstants.POLICY_RECEPTIONIST)]
    [HttpPut]
    public async Task<IActionResult> ChangeStatus([FromQuery] int id, [FromQuery] bool status)
    {
        var result = await _servicesService.ChangeStatusAsync(id, status);

        return Ok(result);
    }

    [Authorize(Policy = AuthConstants.POLICY_RECEPTIONIST)]
    [HttpPut]
    public async Task<IActionResult> Update(EditServiceModel request)
    {
        var mappedService = request.MapToServiceWithId();
        var result = await _servicesService.UpdateAsync(mappedService);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllActive()
    {
        var servicesList = await _servicesService.GetAllActiveAsync();

        return Ok(servicesList);
    }
}
