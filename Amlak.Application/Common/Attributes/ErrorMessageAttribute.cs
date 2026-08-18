namespace Amlak.Application.Common.Attributes;

[AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
public sealed class ErrorMessageAttribute : Attribute
{
    public string Message { get; }

    public ErrorMessageAttribute(string message)
    {
        Message = message;
    }
}
