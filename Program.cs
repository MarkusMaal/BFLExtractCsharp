using ICSharpCode.SharpZipLib.GZip;

namespace BFLExtractCsharp;

internal abstract class Program
{
    private static void Main(string[] args)
    {
        foreach (var arg in args)
        {
            if (!File.Exists(arg))
            {
                Console.WriteLine("File not found: {0}", arg);
                return;
            }
            var decompressed = new MemoryStream();
            Console.WriteLine("Decompressing...");
            GZip.Decompress(File.OpenRead(arg), decompressed, false);
            decompressed.Position = 0;
            var outDir = Path.Join(new FileInfo(arg).DirectoryName, Path.GetFileNameWithoutExtension(arg) + "_extracted");
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);
            _ = new BflFormat(decompressed, outDir);
        }
    }
}