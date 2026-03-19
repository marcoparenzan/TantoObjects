using System;
using System.Globalization;

namespace TANTOLib;

public static class DateTimeOffsetExtension
{
    extension(DateTimeOffset? value)
    {
        public string o()
        {
            if (value == default) return default;
            return o(value.Value);
        }
    }

    extension(DateTimeOffset value)
    {
        public string o()
        {
            return value.ToString("o", CultureInfo.InvariantCulture);
        }
    }
}
