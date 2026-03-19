using System;

namespace TANTOLib;

public static class DecimalExtension
{
    public static int IntOf(this decimal value)
    {
        return Convert.ToInt32(value);
    }
}
