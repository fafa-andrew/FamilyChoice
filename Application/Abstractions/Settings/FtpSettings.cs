namespace Application.Abstractions.Settings;

public class FtpSettings
{
    public string Server { get; set; } = null!;
    public int Port { get; set; }
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string AdminWebRootFolder { get; set; } = null!;
    public string CustomerWebRootFolder { get; set; } = null!;
}