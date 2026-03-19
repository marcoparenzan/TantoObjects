using System;

namespace TANTOLib;

public static class ExceptionExtension
{
    extension(Exception value)
    {
        public Exception Deep()
        {
            var ex = value;
            while (ex.InnerException is not null)
            {
                ex = ex.InnerException;
            }
            return ex;
        }
    }
}
