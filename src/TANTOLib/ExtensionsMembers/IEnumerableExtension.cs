using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TANTOLib;

public static class IEnumerableExtension
{
	public static bool TryGetValue<TItem>(this IEnumerable<TItem> that, Func<TItem, bool> predicate, out TItem value, bool useFirst = false)
	{
		if (that is null)
		{
			value = default!;
			return false;
		}
		TItem? item = default;
		if (useFirst)
		{
			item = that.FirstOrDefault(predicate);
		}
		else
		{
			item = that.SingleOrDefault(predicate);
		}
		if (item is not null)
		{
			value = item;
			return true;
		}
		else
		{
			value = default!;
			return false;
		}
	}
}
