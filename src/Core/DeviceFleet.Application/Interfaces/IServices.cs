using DeviceFleet.Application.DTOs;
using DeviceFleet.Domain.Entities;
using System.Security.Claims;

namespace DeviceFleet.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RefreshTokenAsync(string refreshToken);
}

public interface IDeviceService
{
    Task<IEnumerable<DeviceDto>> GetAllDevicesAsync(Guid organizationId);
    Task<DeviceDto?> GetDeviceByIdAsync(Guid id, Guid organizationId);
    Task<DeviceDto> CreateDeviceAsync(CreateDeviceRequest request, Guid organizationId);
    Task<DeviceDto> UpdateDeviceAsync(Guid id, UpdateDeviceRequest request, Guid organizationId);
    Task<bool> DeleteDeviceAsync(Guid id, Guid organizationId);
    Task<bool> UpdateDeviceStatusAsync(Guid deviceId, DeviceStatus status);
    Task<bool> UpdateHeartbeatAsync(string deviceId);
    Task<int> GetDeviceCountAsync();
    Task<int> GetDeviceCountByStatusAsync(string status);
}

public interface ITelemetryService
{
    Task<IEnumerable<DeviceTelemetryDto>> GetDeviceTelemetryAsync(Guid deviceId, DateTime? from, DateTime? to);
    Task<bool> AddTelemetryAsync(Guid deviceId, Dictionary<string, object> data);
}

public interface IAlertService
{
    Task<IEnumerable<AlertDto>> GetAlertsAsync(Guid organizationId, bool? includeAcknowledged = null);
    Task<AlertDto?> GetAlertByIdAsync(Guid id, Guid organizationId);
    Task<bool> AcknowledgeAlertAsync(Guid id, Guid organizationId, string acknowledgedBy);
    Task<bool> CreateAlertAsync(Guid deviceId, AlertSeverity severity, string message);
    Task<IEnumerable<AlertDto>> GetRecentAlertsAsync(int count);
}

public interface IJwtService
{
    string GenerateToken(User user);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
