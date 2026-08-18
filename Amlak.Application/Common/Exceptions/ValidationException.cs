namespace Amlak.Application.Common.Exceptions;

public class ValidationException : AppException
{
    public IDictionary<string, string[]> ValidationErrors { get; }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation failures have occurred.", 422, errors.SelectMany(e => e.Value).ToList())
    {
        ValidationErrors = errors;
    }

    public ValidationException(string propertyName, string errorMessage)
        : base("One or more validation failures have occurred.", 422, [errorMessage])
    {
        ValidationErrors = new Dictionary<string, string[]>
        {
            { propertyName, [errorMessage] }
        };
    }
}
