namespace DeviceFleet.Domain.Entities;

public class Organization : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public SubscriptionPlan SubscriptionPlan { get; set; }
    public DateTime? SubscriptionExpiresAt { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation properties
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Device> Devices { get; set; } = new List<Device>();
    public ICollection<AlertRule> AlertRules { get; set; } = new List<AlertRule>();
}

public enum SubscriptionPlan
{
    Free = 0,
    Pro = 1
}
