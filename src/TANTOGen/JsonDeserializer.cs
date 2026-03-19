using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

namespace TANTOGen;

public class JsonDeserializer
{
    public static T Deserialize<T>(string json)
    {
        return (T)Deserialize(json, typeof(T));
    }

    public static object Deserialize(string json, Type targetType)
    {
        if (string.IsNullOrWhiteSpace(json))
            return GetDefaultValue(targetType);

        var parser = new JsonParser(json);
        object value = parser.Parse();
        return ConvertValue(value, targetType);
    }

    private static object ConvertValue(object value, Type targetType)
    {
        if (value == null)
            return GetDefaultValue(targetType);

        if (targetType == typeof(object))
            return value;

        var underlyingType = Nullable.GetUnderlyingType(targetType);
        if (underlyingType != null)
            targetType = underlyingType;

        if (targetType.IsInstanceOfType(value))
            return value;

        if (targetType == typeof(string))
            return value.ToString();

        if (targetType.IsEnum)
        {
            if (value is string strValue)
                return Enum.Parse(targetType, strValue, true);
            return Enum.ToObject(targetType, value);
        }

        if (targetType.IsPrimitive || targetType == typeof(decimal))
            return ConvertPrimitive(value, targetType);

        if (targetType == typeof(DateTime))
            return DateTime.Parse(value.ToString(), CultureInfo.InvariantCulture);

        if (targetType == typeof(DateTimeOffset))
            return DateTimeOffset.Parse(value.ToString(), CultureInfo.InvariantCulture);

        if (targetType == typeof(Guid))
            return Guid.Parse(value.ToString());

        if (targetType.IsArray)
            return ConvertToArray(value, targetType);

        if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Dictionary<,>))
            return ConvertToDictionary(value, targetType);

        if (value is Dictionary<string, object> dict)
            return ConvertToObject(dict, targetType);

        if (IsGenericList(targetType, out Type itemType))
            return ConvertToList(value, targetType, itemType);

        return value;
    }

    private static object ConvertPrimitive(object value, Type targetType)
    {
        if (value is string strValue)
        {
            if (targetType == typeof(bool))
                return bool.Parse(strValue);
            if (targetType == typeof(int))
                return int.Parse(strValue, CultureInfo.InvariantCulture);
            if (targetType == typeof(long))
                return long.Parse(strValue, CultureInfo.InvariantCulture);
            if (targetType == typeof(double))
                return double.Parse(strValue, CultureInfo.InvariantCulture);
            if (targetType == typeof(float))
                return float.Parse(strValue, CultureInfo.InvariantCulture);
            if (targetType == typeof(decimal))
                return decimal.Parse(strValue, CultureInfo.InvariantCulture);
        }

        return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
    }

    private static object ConvertToArray(object value, Type arrayType)
    {
        if (!(value is List<object> list))
            return null;

        Type elementType = arrayType.GetElementType();
        Array array = Array.CreateInstance(elementType, list.Count);

        for (int i = 0; i < list.Count; i++)
        {
            array.SetValue(ConvertValue(list[i], elementType), i);
        }

        return array;
    }

    private static object ConvertToList(object value, Type listType, Type itemType)
    {
        if (!(value is List<object> list))
            return null;

        Type concreteListType = listType.IsInterface || listType.IsAbstract
            ? typeof(List<>).MakeGenericType(itemType)
            : listType;

        var instance = (IList)Activator.CreateInstance(concreteListType);

        foreach (var item in list)
        {
            instance.Add(ConvertValue(item, itemType));
        }

        return instance;
    }

    private static object ConvertToDictionary(object value, Type dictionaryType)
    {
        if (!(value is Dictionary<string, object> sourceDict))
            return null;

        Type[] genericArgs = dictionaryType.GetGenericArguments();
        Type keyType = genericArgs[0];
        Type valueType = genericArgs[1];

        if (keyType != typeof(string))
            throw new NotSupportedException("Only Dictionary<string, T> is supported");

        var instance = (IDictionary)Activator.CreateInstance(dictionaryType);

        foreach (var kvp in sourceDict)
        {
            instance[kvp.Key] = ConvertValue(kvp.Value, valueType);
        }

        return instance;
    }

    private static object ConvertToObject(Dictionary<string, object> dict, Type targetType)
    {
        object instance = Activator.CreateInstance(targetType);

        var properties = targetType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite)
            .ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);

        var fields = targetType.GetFields(BindingFlags.Public | BindingFlags.Instance)
            .ToDictionary(f => f.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var kvp in dict)
        {
            // Normalize property name: remove special characters like $ and convert to pascal case
            var normalizedKey = NormalizePropertyName(kvp.Key);

            if (properties.TryGetValue(normalizedKey, out PropertyInfo property))
            {
                try
                {
                    object convertedValue = ConvertValue(kvp.Value, property.PropertyType);
                    property.SetValue(instance, convertedValue);
                }
                catch
                {
                    // Skip properties that fail to convert
                }
            }
            else if (fields.TryGetValue(normalizedKey, out FieldInfo field))
            {
                try
                {
                    object convertedValue = ConvertValue(kvp.Value, field.FieldType);
                    field.SetValue(instance, convertedValue);
                }
                catch
                {
                    // Skip fields that fail to convert
                }
            }
        }

        return instance;
    }

    private static string NormalizePropertyName(string jsonPropertyName)
    {
        if (string.IsNullOrEmpty(jsonPropertyName))
            return jsonPropertyName;

        // Handle special cases like "$ref" -> "Ref"
        if (jsonPropertyName.StartsWith("$"))
        {
            return jsonPropertyName.Substring(1);
        }

        return jsonPropertyName;
    }

    private static bool IsGenericList(Type type, out Type itemType)
    {
        itemType = null;

        if (type.IsGenericType)
        {
            var genericType = type.GetGenericTypeDefinition();
            if (genericType == typeof(List<>) || genericType == typeof(IList<>) || genericType == typeof(IEnumerable<>))
            {
                itemType = type.GetGenericArguments()[0];
                return true;
            }
        }

        foreach (var interfaceType in type.GetInterfaces())
        {
            if (interfaceType.IsGenericType)
            {
                var genericType = interfaceType.GetGenericTypeDefinition();
                if (genericType == typeof(IList<>) || genericType == typeof(ICollection<>) ||
                    genericType == typeof(IEnumerable<>))
                {
                    itemType = interfaceType.GetGenericArguments()[0];
                    return true;
                }
            }
        }

        return false;
    }

    private static object GetDefaultValue(Type type)
    {
        if (type.IsValueType)
            return Activator.CreateInstance(type);
        return null;
    }

    private class JsonParser
    {
        private readonly string _json;
        private int _position;

        public JsonParser(string json)
        {
            _json = json;
            _position = 0;
        }

        public object Parse()
        {
            SkipWhitespace();
            return ParseValue();
        }

        private object ParseValue()
        {
            SkipWhitespace();

            if (_position >= _json.Length)
                return null;

            char current = _json[_position];

            if (current == '{')
                return ParseObject();

            if (current == '[')
                return ParseArray();

            if (current == '"')
                return ParseString();

            if (current == 't' || current == 'f')
                return ParseBoolean();

            if (current == 'n')
                return ParseNull();

            if (current == '-' || char.IsDigit(current))
                return ParseNumber();

            throw new FormatException($"Unexpected character '{current}' at position {_position}");
        }

        private Dictionary<string, object> ParseObject()
        {
            var obj = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            Consume('{');
            SkipWhitespace();

            if (Peek() == '}')
            {
                Consume('}');
                return obj;
            }

            while (true)
            {
                SkipWhitespace();

                string key = ParseString();
                SkipWhitespace();
                Consume(':');
                SkipWhitespace();
                object value = ParseValue();

                obj[key] = value;

                SkipWhitespace();
                char next = Peek();

                if (next == '}')
                {
                    Consume('}');
                    break;
                }

                if (next == ',')
                {
                    Consume(',');
                    continue;
                }

                throw new FormatException($"Expected ',' or '}}' at position {_position}");
            }

            return obj;
        }

        private List<object> ParseArray()
        {
            var array = new List<object>();

            Consume('[');
            SkipWhitespace();

            if (Peek() == ']')
            {
                Consume(']');
                return array;
            }

            while (true)
            {
                SkipWhitespace();
                object value = ParseValue();
                array.Add(value);

                SkipWhitespace();
                char next = Peek();

                if (next == ']')
                {
                    Consume(']');
                    break;
                }

                if (next == ',')
                {
                    Consume(',');
                    continue;
                }

                throw new FormatException($"Expected ',' or ']' at position {_position}");
            }

            return array;
        }

        private string ParseString()
        {
            Consume('"');
            var sb = new StringBuilder();

            while (_position < _json.Length)
            {
                char c = _json[_position];

                if (c == '"')
                {
                    _position++;
                    return sb.ToString();
                }

                if (c == '\\')
                {
                    _position++;
                    if (_position >= _json.Length)
                        throw new FormatException("Unexpected end of string");

                    char escaped = _json[_position];
                    switch (escaped)
                    {
                        case '"':
                            sb.Append('"');
                            break;
                        case '\\':
                            sb.Append('\\');
                            break;
                        case '/':
                            sb.Append('/');
                            break;
                        case 'b':
                            sb.Append('\b');
                            break;
                        case 'f':
                            sb.Append('\f');
                            break;
                        case 'n':
                            sb.Append('\n');
                            break;
                        case 'r':
                            sb.Append('\r');
                            break;
                        case 't':
                            sb.Append('\t');
                            break;
                        case 'u':
                            _position++;
                            string hex = _json.Substring(_position, 4);
                            sb.Append((char)int.Parse(hex, NumberStyles.HexNumber));
                            _position += 3;
                            break;
                        default:
                            throw new FormatException($"Invalid escape sequence '\\{escaped}'");
                    }
                    _position++;
                }
                else
                {
                    sb.Append(c);
                    _position++;
                }
            }

            throw new FormatException("Unterminated string");
        }

        private object ParseNumber()
        {
            int start = _position;

            if (_json[_position] == '-')
                _position++;

            while (_position < _json.Length && char.IsDigit(_json[_position]))
                _position++;

            bool isDecimal = false;

            if (_position < _json.Length && _json[_position] == '.')
            {
                isDecimal = true;
                _position++;

                while (_position < _json.Length && char.IsDigit(_json[_position]))
                    _position++;
            }

            if (_position < _json.Length && (_json[_position] == 'e' || _json[_position] == 'E'))
            {
                isDecimal = true;
                _position++;

                if (_position < _json.Length && (_json[_position] == '+' || _json[_position] == '-'))
                    _position++;

                while (_position < _json.Length && char.IsDigit(_json[_position]))
                    _position++;
            }

            string numberStr = _json.Substring(start, _position - start);

            if (isDecimal)
                return double.Parse(numberStr, CultureInfo.InvariantCulture);

            if (long.TryParse(numberStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out long longValue))
            {
                if (longValue >= int.MinValue && longValue <= int.MaxValue)
                    return (int)longValue;
                return longValue;
            }

            return double.Parse(numberStr, CultureInfo.InvariantCulture);
        }

        private bool ParseBoolean()
        {
            if (Match("true"))
            {
                _position += 4;
                return true;
            }

            if (Match("false"))
            {
                _position += 5;
                return false;
            }

            throw new FormatException($"Invalid boolean at position {_position}");
        }

        private object ParseNull()
        {
            if (Match("null"))
            {
                _position += 4;
                return null;
            }

            throw new FormatException($"Invalid null at position {_position}");
        }

        private void SkipWhitespace()
        {
            while (_position < _json.Length && char.IsWhiteSpace(_json[_position]))
                _position++;
        }

        private char Peek()
        {
            if (_position >= _json.Length)
                throw new FormatException("Unexpected end of JSON");
            return _json[_position];
        }

        private void Consume(char expected)
        {
            if (_position >= _json.Length)
                throw new FormatException($"Expected '{expected}' but reached end of JSON");

            if (_json[_position] != expected)
                throw new FormatException($"Expected '{expected}' but found '{_json[_position]}' at position {_position}");

            _position++;
        }

        private bool Match(string text)
        {
            if (_position + text.Length > _json.Length)
                return false;

            for (int i = 0; i < text.Length; i++)
            {
                if (_json[_position + i] != text[i])
                    return false;
            }

            return true;
        }
    }
}
