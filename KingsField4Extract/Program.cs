namespace KingsField4Extract;

public static class Program {
    public static void Main(string[] args) {
        if (args.Length < 1) {
            Console.WriteLine("not enough args");
            return;
        }

        Console.WriteLine($"reading file \"{Path.GetFullPath(args[0])}\"");

        DatFile? dat;
        try {
            var inFile = File.OpenRead(args[0]);
            dat = new DatFile(inFile);
        } catch (Exception e) {
            Console.WriteLine("failed to read file");
            Console.WriteLine(e);
            return;
        }

        if (args.Length >= 2) {
            dat.ExtractFiles(args[1]);
        }

        Console.WriteLine("done!");
    }
}
