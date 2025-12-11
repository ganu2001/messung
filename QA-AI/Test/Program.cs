using System;
using System.Collections.Generic;
using System.IO;
using Test.Generation;

class Program
{
    static int Main(string[] args)
    {
        var opts = ParseArgs(args);
        if (!opts.ContainsKey("--src") || !opts.ContainsKey("--out"))
        {
            Console.WriteLine("Usage: dotnet run -- --src <source-root> --out <tests-out> [--chunk-size-lines N] [--model MODEL]");
            return 1;
        }

        var src = Path.GetFullPath(opts["--src"]);
        var outDir = Path.GetFullPath(opts["--out"]);
        int chunkSize = opts.ContainsKey("--chunk-size-lines") && int.TryParse(opts["--chunk-size-lines"], out var cs) ? cs : 800;
        string model = opts.ContainsKey("--model") ? opts["--model"] : "gpt-4o-mini";

        var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        if (string.IsNullOrEmpty(apiKey))
        {
            Console.WriteLine("ERROR: Please set OPENAI_API_KEY environment variable.");
            return 2;
        }

        Console.WriteLine($"Source: {src}");
        Console.WriteLine($"Tests out: {outDir}");
        Console.WriteLine($"Chunk size (lines): {chunkSize}");
        Console.WriteLine($"Model: {model}");

        var svc = new TestGeneratorService(apiKey, model, chunkSize, src, outDir);
        svc.GenerateAll(); // auto-mode: check per-file test existence, generate full if missing or merge incremental if changed

        Console.WriteLine("Done.");
        return 0;
    }

    static Dictionary<string,string> ParseArgs(string[] args)
    {
        var dict = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        for (int i=0;i<args.Length;i++)
        {
            var a = args[i];
            if (a.StartsWith("--"))
            {
                if (i+1 < args.Length && !args[i+1].StartsWith("--"))
                {
                    dict[a] = args[i+1];
                    i++;
                }
                else
                {
                    dict[a] = "true";
                }
            }
        }
        return dict;
    }
}
