namespace Webshop.Core.Validation;

public interface IValidator<T>
{
    ValidationResult Validate(T input);
}
