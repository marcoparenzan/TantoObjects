namespace TANTOLib;

public static class DoubleExtension
{
    public static double? DoubleOf(this string v)
    {
        //if (v.IsNullOrWhiteSpace()) return default;
        if (double.TryParse(v, out var value))
        {
            return value;
        }
        return default;
    }
}
