using System;
using System.Linq;
using System.Text;

namespace TANTOLib;

public static class StringExtensions
{
    extension(string that)
    {
		public bool IsNullOrWhiteSpace() => string.IsNullOrWhiteSpace(that);

		public bool IsNotNullOrWhiteSpace
		{
			get => !string.IsNullOrWhiteSpace(that);
		}

		public string? IfNullOrWhiteSpace(string? defaultValue = default)
		{
			if (that is null) return defaultValue;
			if (that.IsNullOrWhiteSpace()) return defaultValue;
			return that;
		}

		public string? StringOf()
		{
			if (that.IsNotNullOrWhiteSpace)
			{
				return that;
			}
			return default;
		}

		public int? IntOf()
		{
			if (that.IsNullOrWhiteSpace()) return default;
			if (int.TryParse(that, out var value))
			{
				return value;
			}
			return default;
		}

		public long? LongOf()
		{
			if (that.IsNullOrWhiteSpace()) return default;
			if (long.TryParse(that, out var value))
			{
				return value;
			}
			return default;
		}

		public double? DoubleOf()
		{
			if (that.IsNullOrWhiteSpace()) return default;
			if (double.TryParse(that, out var value))
			{
				return value;
			}
			return default;
		}

		public bool? BoolOf()
		{
			if (that.IsNullOrWhiteSpace()) return default;
			if (bool.TryParse(that, out var value))
			{
				return value;
			}
			return default;
		}

		public decimal? DecimalOf()
		{
			if (that.IsNullOrWhiteSpace()) return default;
			if (decimal.TryParse(that, out var value))
			{
				return value;
			}
			return default;
		}

		public string[] ArrayOf()
		{
			if (that is null) return [];
			if (that.IsNullOrWhiteSpace()) return [];
			return that.Split('|', ',').Select(xx => xx.Trim()).ToArray();
		}

		public string FromBase64()
		{
			return Encoding.UTF8.GetString(Convert.FromBase64String(that));
		}

		public bool In(params string[] args)
		{
			return args.Any(xx => string.Compare(xx, that, StringComparison.InvariantCultureIgnoreCase) == 0);
		}

		public bool DeepEquals(params string[] other)
		{
			if (that == default && other == default) return true;
			if (that == default || other == default) return false;
			if (that.Length != other.Length) return false;
			for (int i = 0; i < that.Length; i++)
			{
				if (!string.Equals(that, other[i], StringComparison.InvariantCultureIgnoreCase)) return false;
			}
			return true;
		}
	}
}
