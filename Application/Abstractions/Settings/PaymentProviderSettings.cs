namespace Application.Abstractions.Settings;

public record PaymentProviderSettings(string VerifyApi, string PublicKey, string SecretKey);