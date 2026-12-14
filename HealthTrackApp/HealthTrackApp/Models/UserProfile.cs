namespace HealthTrackApp.Models;
using SQLite;
public class UserProfile
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    [Ignore]
    public string FullName => $"{FirstName} {LastName}";
}