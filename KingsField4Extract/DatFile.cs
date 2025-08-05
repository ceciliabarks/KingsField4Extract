namespace KingsField4Extract;

public class DatFile {
    private struct DatHeader {
        public uint Length;
        public uint NumFile;
        public uint BufDest;
    }

    private struct DatEntry {
        public string? Name;
        public uint Length;
        public uint PaddedLength;
        public uint Offset;
        public byte[]? Buffer;
    }

    private readonly List<DatEntry> entries = [];

    public void ExtractFiles(string outPath) {
        if (!Path.Exists(outPath)) {
            Console.WriteLine("output path does not exist");
            return;
        }

        Console.WriteLine("extracting files...");

        var fullOutPath = Path.GetFullPath(outPath);
        try {
            foreach (var entry in this.entries) {
                var entryPath = Path.Combine(fullOutPath, entry.Name!);
                var entryDir = Path.GetDirectoryName(entryPath);
                if (!Directory.Exists(entryDir)) {
                    Directory.CreateDirectory(entryDir!);
                }
                File.WriteAllBytes(entryPath, entry.Buffer!);
            }
        } catch (Exception e) {
            Console.WriteLine(e);
        }
    }

    public DatFile(Stream stream) {
        var br = new BinaryReader(stream);

        var header = new DatHeader {
            Length = br.ReadUInt32(),
            NumFile = br.ReadUInt32(),
            BufDest = br.ReadUInt32()
        };

        // Padding
        br.ReadBytes(52);

        Console.WriteLine($"file count: {header.NumFile}");

        // Entries
        for (var i = 0; i < header.NumFile; i++) {
            var entry = new DatEntry {
                Name = new string(br.ReadChars(52)).TrimEnd('\0'),
                Length = br.ReadUInt32(),
                PaddedLength = br.ReadUInt32(),
                Offset = br.ReadUInt32(),
                Buffer = null
            };

            var curPos = br.BaseStream.Position;
            br.BaseStream.Seek(entry.Offset, SeekOrigin.Begin);
            entry.Buffer = br.ReadBytes((int) entry.Length);
            br.BaseStream.Seek(curPos, SeekOrigin.Begin);

            this.entries.Add(entry);
        }
    }
}
