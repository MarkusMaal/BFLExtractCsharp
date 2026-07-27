using System.Text;

namespace BFLExtractCsharp;

public class BflFormat
{
    private List<FileEntry> FileEntries { get; } = [];
    
    public BflFormat(Stream ds, string outputDir, int headerSize = 8)
    {
        var buf = new byte[8];
        ds.ReadExactly(buf);
        var header1 = new BflHeader
        {
            Magic = "",
            TotalSize = (uint)ds.Length
        };
        if (headerSize == 8)
        {
            header1 = new BflHeader
            {
                Magic = Encoding.ASCII.GetString(buf.Take(4).ToArray()),
                TotalSize = BitConverter.ToUInt32(buf, 4),
            };
            if (header1.Magic != "CMPR")
            {
                throw new FormatException("Format magic is incorrect: expected 'CMPR', got '" + header1.Magic + "'");
            }
        }

        ds.Position = header1.TotalSize + headerSize - 4;
        buf = new byte[4];
        ds.ReadExactly(buf);
        var pointer = BitConverter.ToUInt32(buf, 0);
        ds.Position = pointer + headerSize;
        var idx = 0;
        while (ds.Position < ds.Length - 4)
        {
            buf = new byte[0xC];
            ds.ReadExactly(buf);
            var size = BitConverter.ToUInt32(buf, 0);
            var offset = BitConverter.ToUInt32(buf, 4);
            var strLen = BitConverter.ToUInt32(buf, 8);
            idx++;
            while (strLen % 4 != 0)
            {
                strLen++;
            }
            buf = new byte[strLen];
            ds.ReadExactly(buf);
            var fileName = Encoding.ASCII.GetString(buf, 0, (int)strLen);
            FileEntries.Add(new FileEntry
            {
                Size = size,
                Offset = offset,
                NameLength =  strLen,
                Name = fileName,
            });
        }

        foreach (var fileEntry in FileEntries)
        {
            var size = fileEntry.Size;
            Console.WriteLine($"Extracting {fileEntry.Name.Replace("\0", "")}");
            var fs = new FileStream(Path.Join(outputDir, fileEntry.Name.Replace("\0", "")), FileMode.Create);
            buf = new byte[size];
            ds.Position = fileEntry.Offset + headerSize;
            ds.ReadExactly(buf, 0, (int)size);
            fs.Write(buf);
            fs.Close();
        }

        ds.Close();
    }

    private struct BflHeader
    {
        public string Magic { get; init; }
        public uint TotalSize { get; init; }
    }

    private struct FileEntry
    {
        public uint Size { get; init; }
        public uint Offset { get; init; }
        public uint NameLength { get; set; }
        public string Name { get; init; }
    }
}