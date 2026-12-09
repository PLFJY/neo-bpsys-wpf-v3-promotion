using System.Security.Cryptography;
using System.Text.Json;

namespace PromoCapture;

internal sealed record LayoutPackage(string Id,string File,string Name,string ScreenCredit,string Sha256);

internal static class LayoutCatalog
{
    public static IReadOnlyList<LayoutPackage> Read(string catalogPath)
    {
        catalogPath=Path.GetFullPath(catalogPath);
        using var doc=JsonDocument.Parse(System.IO.File.ReadAllText(catalogPath));
        return doc.RootElement.GetProperty("packages").EnumerateArray().Select(entry=> {
            var file=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(catalogPath)!,entry.GetProperty("file").GetString()!));
            var hash=Convert.ToHexString(SHA256.HashData(System.IO.File.ReadAllBytes(file)));
            var expected=entry.GetProperty("sha256").GetString()!;
            if(!hash.Equals(expected,StringComparison.OrdinalIgnoreCase))throw new IOException("Layout archive changed; review catalog metadata first: "+file);
            var credit=entry.GetProperty("screenCredit").GetString()!;
            if(string.IsNullOrWhiteSpace(credit))throw new InvalidDataException("Community package has no screen credit");
            return new LayoutPackage(entry.GetProperty("id").GetString()!,file,entry.GetProperty("name").GetString()!,credit,hash);
        }).ToArray();
    }
}
