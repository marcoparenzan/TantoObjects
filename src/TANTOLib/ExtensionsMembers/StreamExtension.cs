using System.IO;
using System.Threading.Tasks;

namespace TANTOLib;

public static  class StreamExtension
{
    public static async Task<byte[]> ToArrayAsync(this Stream that, int? bufferSize = default)
    {
        var ms = new MemoryStream();
        await that.CopyAsync( ms, bufferSize);
        return ms.ToArray();
    }

    public static async Task CopyAsync(this Stream that, Stream output, int? bufferSize = default)
    {
        var buffer = new byte[bufferSize ?? 4096];
        while (true)
        {
            var bytesRead = await that.ReadAsync(buffer, 0, buffer.Length);
            if (bytesRead == 0) break;
            await output.WriteAsync(buffer, 0, bytesRead);
        }
    }
}
