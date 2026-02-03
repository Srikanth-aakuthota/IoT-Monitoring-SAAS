namespace DeviceFleet.Domain.Entities;

public class Device : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string DeviceId { get; set; } = string.Empty;
    public string? DeviceType { get; set; }
    public string? FirmwareVersion { get; set; }
    public DeviceStatus Status { get; set; }
    public DateTime? LastHeartbeat { get; set; }
    public DateTime? LastConnected { get; set; }
    public Dictionary<string, string>? Metadata { get; set; }
    
    // Foreign Keys
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    
    // Navigation properties
    public ICollection<DeviceTelemetry> Telemetry { get; set; } = new List<DeviceTelemetry>();
    public ICollection<DeviceLog> Logs { get; set; } = new List<DeviceLog>();
    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
}

public enum DeviceStatus
{
    Unknown = 0,
    Online = 1,
    Offline = 2,
    Maintenance = 3,
    Error = 4
}
