using System.Collections.Concurrent;
using System.Reflection;
using Amlak.API.Models.Responses;
using Amlak.Application.Common.Attributes;

namespace Amlak.API.Extensions;

public static class EnumExtensions
{
    private static readonly ConcurrentDictionary<ApiErrorCode, string> MessageCache = new();

    public static string GetErrorMessage(this ApiErrorCode errorCode)
    {
        return MessageCache.GetOrAdd(errorCode, code =>
        {
            var field = typeof(ApiErrorCode).GetField(code.ToString());
            var attribute = field?.GetCustomAttribute<ErrorMessageAttribute>();
            return attribute?.Message ?? "An error occurred";
        });
    }
}
