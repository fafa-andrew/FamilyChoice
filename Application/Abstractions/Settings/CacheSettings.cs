namespace Application.Abstractions.Settings;

public class CacheSettings
{
    public int Database { get; set; } 
    public string ConnString { get; set; } = null!;
}