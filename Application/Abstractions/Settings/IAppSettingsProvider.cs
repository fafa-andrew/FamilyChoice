namespace Application.Abstractions.Settings;

public interface IAppSettingsProvider
{
    string? GetAppBase { get; }
    int? GetPageSize { get; }
    string? GetSlackBot { get; }
    SmsSettings? GetSmsSettings();
}