using System.Security.Cryptography;
using Application.Abstractions.Utils;
using Domain.DI;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Utils;

[AutoRegister(ServiceLifetime.Singleton)]
public sealed class CodeGenerator : ICodeGenerator
{
    private const string AlphanumericCharacters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const string NumericCharacters = "0123456789";

    public string Generate(bool alphanumeric, int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);

        var characters = alphanumeric ? AlphanumericCharacters : NumericCharacters;
        return RandomNumberGenerator.GetString(characters, size);
    }
}
