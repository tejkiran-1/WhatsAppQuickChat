using SQLite;

namespace QuickChat.Models;

public class RecentNumber
{
    [PrimaryKey]
    public string PhoneNumber { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime LastUsed { get; set; }
}
