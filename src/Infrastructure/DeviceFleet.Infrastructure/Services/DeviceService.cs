using DeviceFleet.Application.DTOs;
using DeviceFleet.Application.Interfaces;
using DeviceFleet.Domain.Entities;
using DeviceFleet.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DeviceFleet.Infrastructure.Services;

public class DeviceService : IDeviceService
{
    private readonly ApplicationDbContext _context;

    public DeviceService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DeviceDto>> GetAllDevicesAsync(Guid organizationId)
    {
        return await _context.Devices
            .Where(d => d.OrganizationId == organizationId)
            .Select(d => new DeviceDto
            {
                Id = d.Id,
                Name = d.Name,
                DeviceId = d.DeviceId,
                DeviceType = d.DeviceType,
                FirmwareVersion = d.FirmwareVersion,
                Status = d.Status.ToString(),
                LastHeartbeat = d.LastHeartbeat,
                LastConnected = d.LastConnected,
                CreatedAt = d.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<DeviceDto?> GetDeviceByIdAsync(Guid id, Guid organizationId)
    {
        return await _context.Devices
            .Where(d => d.Id == id && d.OrganizationId == organizationId)
            .Select(d => new DeviceDto
            {
                Id = d.Id,
                Name = d.Name,
                DeviceId = d.DeviceId,
                DeviceType = d.DeviceType,
                FirmwareVersion = d.FirmwareVersion,
                Status = d.Status.ToString(),
                LastHeartbeat = d.LastHeartbeat,
                LastConnected = d.LastConnected,
                CreatedAt = d.CreatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<DeviceDto> CreateDeviceAsync(CreateDeviceRequest request, Guid organizationId)
    {
        if (await _context.Devices.AnyAsync(d => d.DeviceId == request.DeviceId))
        {
            throw new InvalidOperationException("Device ID already exists");
        }

        var device = new Device
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            DeviceId = request.DeviceId,
            DeviceType = request.DeviceType,
            Status = DeviceStatus.Unknown,
            OrganizationId = organizationId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Devices.Add(device);
        await _context.SaveChangesAsync();

        return new DeviceDto
        {
            Id = device.Id,
            Name = device.Name,
            DeviceId = device.DeviceId,
            DeviceType = device.DeviceType,
            Status = device.Status.ToString(),
            CreatedAt = device.CreatedAt
        };
    }

    public async Task<DeviceDto> UpdateDeviceAsync(Guid id, UpdateDeviceRequest request, Guid organizationId)
    {
        var device = await _context.Devices
            .FirstOrDefaultAsync(d => d.Id == id && d.OrganizationId == organizationId);

        if (device == null)
        {
            throw new KeyNotFoundException("Device not found");
        }

        if (!string.IsNullOrEmpty(request.Name))
            device.Name = request.Name;
        
        if (request.DeviceType != null)
            device.DeviceType = request.DeviceType;
        
        if (request.FirmwareVersion != null)
            device.FirmwareVersion = request.FirmwareVersion;

        await _context.SaveChangesAsync();

        return new DeviceDto
        {
            Id = device.Id,
            Name = device.Name,
            DeviceId = device.DeviceId,
            DeviceType = device.DeviceType,
            FirmwareVersion = device.FirmwareVersion,
            Status = device.Status.ToString(),
            LastHeartbeat = device.LastHeartbeat,
            CreatedAt = device.CreatedAt
        };
    }

    public async Task<bool> DeleteDeviceAsync(Guid id, Guid organizationId)
    {
        var device = await _context.Devices
            .FirstOrDefaultAsync(d => d.Id == id && d.OrganizationId == organizationId);

        if (device == null)
            return false;

        device.IsDeleted = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateDeviceStatusAsync(Guid deviceId, DeviceStatus status)
    {
        var device = await _context.Devices.FindAsync(deviceId);
        if (device == null)
            return false;

        device.Status = status;
        if (status == DeviceStatus.Online)
        {
            device.LastConnected = DateTime.UtcNow;
        }
        
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateHeartbeatAsync(string deviceId)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(d => d.DeviceId == deviceId);
        if (device == null)
            return false;

        device.LastHeartbeat = DateTime.UtcNow;
        device.Status = DeviceStatus.Online;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> GetDeviceCountAsync()
    {
        return await _context.Devices.CountAsync();
    }

    public async Task<int> GetDeviceCountByStatusAsync(string status)
    {
        if (!Enum.TryParse<DeviceStatus>(status, true, out var parsedStatus))
            return 0;
        return await _context.Devices.CountAsync(d => d.Status == parsedStatus);
    }
}
