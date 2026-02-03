namespace DeviceFleet.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime? LastLoginAt { get; set; }
    
    // Foreign Keys
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    
    // Computed properties
    public string FullName => $"{FirstName} {LastName}";
}

public enum UserRole
{
    Admin = 0,
    Manager = 1,
    Operator = 2,
    Viewer = 3
}
