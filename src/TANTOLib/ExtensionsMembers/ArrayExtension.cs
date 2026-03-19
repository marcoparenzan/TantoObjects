using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TANTOLib;

public static class ArrayExtension
{
    extension(string[] that)
    {
        public string Join(string? join = default)
        {
            if (join is null)
                return string.Join("\r\n", that);
            else
                return string.Join(join, that);
        }
    }
}
