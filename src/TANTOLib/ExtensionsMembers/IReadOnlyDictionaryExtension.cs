using System;
using System.Collections.Generic;
using System.Text;

namespace TANTOLib;

public static class IReadOnlyDictionaryExtension
{
    public static DateTimeOffset? DateTimeOffset(this IReadOnlyDictionary<string, object> that, string name)
    {
        if (!that.TryGetValue(name, out var value)) return default;
        if (value is null) return default;
        if (value is DateTimeOffset target) return target;
        if (value is byte[] bytesTarget)
        {
            var stringTarget = Encoding.ASCII.GetString(bytesTarget);
            if (System.DateTimeOffset.TryParse(stringTarget, out var target1)) return target1;
            throw new ArgumentException($"{stringTarget} is not {typeof(DateTimeOffset).Name}");
        }
        throw new InvalidCastException($"{name} is not {typeof(DateTimeOffset).Name}");
    }

    public static DateTimeOffset DateTimeOffset(this IReadOnlyDictionary<string, object> that, string name, DateTimeOffset defaultValue) => that.DateTimeOffset(name) ?? defaultValue;

    public static string String(this IReadOnlyDictionary<string, object> that, string name, string? defaultValue = default)
    {
        if (!that.TryGetValue(name, out var value)) return defaultValue;
        if (value is null) return defaultValue;
        if (value is string target) return target;
        if (value is byte[] bytesTarget)
        {
            var stringTarget = Encoding.ASCII.GetString(bytesTarget);
            return stringTarget;
        }
        if (value is System.Text.Json.JsonElement el)
        {
            if (el.ValueKind == System.Text.Json.JsonValueKind.String)
            {
                return el.GetString();
            }
            else
            {
                return el.GetRawText();
            }
        }
        throw new InvalidCastException($"{name} is not {typeof(string).Name}");
    }
}
