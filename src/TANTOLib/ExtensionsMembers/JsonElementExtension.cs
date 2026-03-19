using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace TANTOLib;

public static class JsonElementExtension
{
    static JsonElement Empty = new();

    extension(JsonElement? el)
    {
        public JsonElement GetElement(string name)
        {
            if (!el.HasValue) return Empty;
            if (el.Value.TryGetProperty(name, out var property)) return property;
            return Empty;
        }

        public string? GetString(string name)
        {
            if (!el.HasValue) return default;
            if (el.Value.ValueKind == JsonValueKind.Null) return default;
            if (el.Value.ValueKind == JsonValueKind.Object)
            {
                if (!el.Value.TryGetProperty(name, out var property)) return default;
                if (property.ValueKind == JsonValueKind.Null) return default;
                if (property.ValueKind == JsonValueKind.String) return property.GetString();
            }

            return default;
        }

        public string[] GetStrings(string name)
        {
            if (!el.HasValue) return [];
            if (el.Value.ValueKind == JsonValueKind.Null) return [];
            if (el.Value.ValueKind == JsonValueKind.Object)
            {
                if (!el.Value.TryGetProperty(name, out var property)) return [];
                if (property.ValueKind == JsonValueKind.Null) return [];
                if (property.ValueKind == JsonValueKind.String) return [property.GetString()];
                if (property.ValueKind == JsonValueKind.Array)
                {
                    return property.EnumerateArray().Select(xx => xx.GetString()).ToArray();
                }
            }
            return [];
        }

        public int? GetInt32(string name)
        {
            if (!el.HasValue) return default;
            if (el.Value.ValueKind == JsonValueKind.Object)
            {
                if (!el.Value.TryGetProperty(name, out var property)) return default;
                if (property.ValueKind == JsonValueKind.Null) return default;
                if (property.ValueKind == JsonValueKind.String)
                {
                    if (int.TryParse(property.GetString(), out var parsedValue)) return parsedValue;
                    return default;
                }
                if (property.ValueKind != JsonValueKind.Number) return default;
                if (property.TryGetInt32(out var value)) return value;
            }
            return default;
        }

        public decimal? GetDecimal(string name)
        {
            if (!el.HasValue) return default;
            if (el.Value.ValueKind == JsonValueKind.Object)
            {
                if (!el.Value.TryGetProperty(name, out var property)) return default;
                if (property.ValueKind == JsonValueKind.Null) return default;
                if (property.ValueKind == JsonValueKind.String)
                {
                    if (decimal.TryParse(property.GetString(), out var parsedValue)) return parsedValue;
                    return default;
                }
                if (property.ValueKind != JsonValueKind.Number) return default;
                if (property.TryGetDecimal(out var value)) return value;
            }
            return default;
        }


        public DateTimeOffset? GetDateTimeOffset(string name)
        {
            if (!el.HasValue) return default;
            if (el.Value.ValueKind == JsonValueKind.Null) return default;
            if (el.Value.ValueKind == JsonValueKind.Number) return default;
            if (el.Value.ValueKind == JsonValueKind.Object)
            {
                if (!el.Value.TryGetProperty(name, out var property)) return default;
                if (property.ValueKind != JsonValueKind.String) return default;
                if (DateTimeOffset.TryParse(property.GetString(), out var dateTimeValue)) return dateTimeValue;
            }
            return default;
        }

        public bool? GetBoolean(string name)
        {
            if (!el.HasValue) return default;
            if (el.Value.ValueKind == JsonValueKind.Null) return default;
            if (el.Value.ValueKind == JsonValueKind.Object)
            {
                if (!el.Value.TryGetProperty(name, out var property)) return default;
                if (property.ValueKind == JsonValueKind.Null) return default;
                if (property.ValueKind == JsonValueKind.String)
                {
                    if (bool.TryParse(property.GetString(), out var result)) return result;
                    return default;
                }
                if (property.ValueKind == JsonValueKind.True) return true;
                if (property.ValueKind == JsonValueKind.False) return false;
            }
            return default;
        }

        public IReadOnlyDictionary<TKey, TValue>? GetDictionary<TKey, TValue>(string name, IReadOnlyDictionary<TKey, TValue>? defaultValue = default)
        {
            if (!el.HasValue) return defaultValue;
            if (el.Value.ValueKind == JsonValueKind.Null) return defaultValue;
            if (el.Value.ValueKind == JsonValueKind.Object)
            {
                if (!el.Value.TryGetProperty(name, out var property)) return defaultValue;
                if (property.ValueKind == JsonValueKind.Null) return defaultValue;
                if (property.ValueKind == JsonValueKind.String) return JsonSerializer.Deserialize<Dictionary<TKey, TValue>>(property.GetString());
                if (property.ValueKind == JsonValueKind.Array) // but it could be converted to a dictionary, if object as a property considered like a key
                {
                    return defaultValue;
                }
            }
            return defaultValue;
        }

        //public bool DeepEquals(JsonElement? other)
        //{
        //    if (other is null) return false;
        //    if (el.Value.ValueKind != other.Value.ValueKind) return false;
        //    switch (el.Value.ValueKind)
        //    {
        //        case JsonValueKind.Null:
        //            return true;
        //        case JsonValueKind.String:
        //            return el.Value.GetString() == other.Value.GetString();
        //        case JsonValueKind.Number:
        //            return el.Value.GetDecimal() == other.Value.GetDecimal();
        //        case JsonValueKind.True:
        //        case JsonValueKind.False:
        //            return el.Value.GetBoolean() == other.Value.GetBoolean();
        //        case JsonValueKind.Object:
        //            {
        //                var that1 = el.Value.EnumerateObject().Select(xx => (xx.Name, xx.Value)).OrderBy(xx => xx.Name).ToArray();
        //                var other1 = other.Value.EnumerateObject().Select(xx => (xx.Name, xx.Value)).OrderBy(xx => xx.Name).ToArray();
        //                var zip = that1.Zip(other1, (x, y) => (x.Name, y.Name, x.Value, y.Value)).ToArray();
        //                foreach (var (name1, name2, value1, value2) in zip)
        //                {
        //                    if (name1 != name2) return false;
        //                    if (!value1.DeepEquals(value2)) return false;
        //                }
        //                return true;
        //            }
        //        case JsonValueKind.Array:
        //            {
        //                var that1 = el.Value.EnumerateArray().ToArray();
        //                var other1 = other.Value.EnumerateArray().ToArray();
        //                var zip = that1.Zip(other1, (x, y) => (x, y)).ToArray();
        //                foreach (var (value1, value2) in zip)
        //                {
        //                    if (!value1.DeepEquals(value2)) return false;
        //                }
        //                return true;
        //            }
        //        default:
        //            return false;
        //    }
        //}

        public TEnum? GetEnum<TEnum>(string name, TEnum? defaultValue = default)
            where TEnum : struct, Enum
        {
            if (!el.HasValue)
            {
                if (defaultValue is not null)
                    return defaultValue;
                else
                    return default;
            }
            var sValue = el.GetString(name);

            if (string.IsNullOrEmpty(sValue))
                return defaultValue;

            if (Enum.TryParse<TEnum>(sValue, out var ret))
                return ret;
            else if (defaultValue is not null)
                return defaultValue;
            else
                return default;
        }
    }
}
