namespace Application.Shared;

public interface IPhoneNumberValidator
{
    PhoneNumberValidationReport ValidatePhoneNumber(string phoneNumber, string country);
}