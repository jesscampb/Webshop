namespace Webshop.Core.Validation;

public class ValidationResult
{
    public bool IsValid => !Errors.Any();
    public List<string> Errors { get; }

    public ValidationResult()
    {
        Errors = new List<string>();
    }

    public ValidationResult(IEnumerable<string> errors)
    {
        Errors = errors.ToList();
    }

    public void AddError(string error)
    {
        Errors.Add(error);
    }

    public void AddErrors(IEnumerable<string> errors)
    {
        Errors.AddRange(errors);
    }
}
