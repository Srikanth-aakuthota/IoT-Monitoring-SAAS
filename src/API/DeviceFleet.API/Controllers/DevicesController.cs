using DeviceFleet.Application.DTOs;
using DeviceFleet.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeviceFleet.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DevicesController : ControllerBase
{
    private readonly IDeviceService _deviceService;

    public DevicesController(IDeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllDevices()
    {
        var orgId = GetOrganizationId();
        var devices = await _deviceService.GetAllDevicesAsync(orgId);
        return Ok(devices);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDevice(Guid id)
    {
        var orgId = GetOrganizationId();
        var device = await _deviceService.GetDeviceByIdAsync(id, orgId);
        
        if (device == null)
            return NotFound(new { message = "Device not found" });

        return Ok(device);
    }

    [HttpPost]
    public async Task<IActionResult> CreateDevice([FromBody] CreateDeviceRequest request)
    {
        try
        {
            var orgId = GetOrganizationId();
            var device = await _deviceService.CreateDeviceAsync(request, orgId);
            return CreatedAtAction(nameof(GetDevice), new { id = device.Id }, device);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDevice(Guid id, [FromBody] UpdateDeviceRequest request)
    {
        try
        {
            var orgId = GetOrganizationId();
            var device = await _deviceService.UpdateDeviceAsync(id, request, orgId);
            return Ok(device);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDevice(Guid id)
    {
        var orgId = GetOrganizationId();
        var result = await _deviceService.DeleteDeviceAsync(id, orgId);
        
        if (!result)
            return NotFound(new { message = "Device not found" });

        return NoContent();
    }

    [HttpPost("{deviceId}/heartbeat")]
    public async Task<IActionResult> SendHeartbeat(string deviceId)
    {
        var result = await _deviceService.UpdateHeartbeatAsync(deviceId);
        
        if (!result)
            return NotFound(new { message = "Device not found" });

        return Ok(new { message = "Heartbeat recorded", timestamp = DateTime.UtcNow });
    }

    private Guid GetOrganizationId()
    {
        var orgIdClaim = User.FindFirst("OrganizationId")?.Value;
        if (string.IsNullOrEmpty(orgIdClaim) || !Guid.TryParse(orgIdClaim, out var orgId))
        {
            throw new UnauthorizedAccessException("Organization ID not found in token");
        }
        return orgId;
    }
}
