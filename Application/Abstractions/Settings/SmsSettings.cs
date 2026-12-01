namespace Application.Abstractions.Settings;

public class SmsSettings
{
    public string ApiKey { get; set; } = null!;
    public string Endpoint { get; set; } = null!;
    public string SenderId { get; set; } = null!;
}