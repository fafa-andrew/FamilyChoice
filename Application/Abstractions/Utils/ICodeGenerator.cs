namespace Application.Abstractions.Utils;

public interface ICodeGenerator
{
    string Generate(bool alphanumeric, int size);
}
