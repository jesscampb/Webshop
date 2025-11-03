namespace Webshop.Core.Validation;

public class ValidationResult
{
    public bool IsValid => !Errors.Any();
    public List<string> Errors { get; }

    public ValidationResult()
    {
        Errors = new List<string>();
    }

    public void AddError(string error)
    {
        Errors.Add(error);
    }
}
