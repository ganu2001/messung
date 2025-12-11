using System;
using System.Collections.Generic;
using System.Linq;

namespace Test.Generation
{
    public class SourceChunk
    {
        public string Code { get; set; } = "";
        public int LineCount { get; set; }
    }

    public class FileChunker
    {
        public List<SourceChunk> ChunkSourceByLinesAndMethods(string source, int chunkSizeLines)
        {
            var lines = source.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None).ToList();
            var chunks = new List<SourceChunk>();

            int i = 0;
            while (i < lines.Count)
            {
                int targetEnd = Math.Min(i + chunkSizeLines, lines.Count);
                int cut = targetEnd;

                for (int j = targetEnd - 1; j > i; j--)
                {
                    var t = lines[j].Trim();
                    if (string.IsNullOrWhiteSpace(t) || t == "}" || t.EndsWith("}") || t.StartsWith("["))
                    {
                        cut = j + 1;
                        break;
                    }
                }

                if (cut == i) cut = Math.Min(i + chunkSizeLines, lines.Count);

                var chunkLines = lines.GetRange(i, cut - i);
                chunks.Add(new SourceChunk { Code = string.Join(Environment.NewLine, chunkLines), LineCount = chunkLines.Count });
                i = cut;
            }

            if (chunks.Count == 0) return new List<SourceChunk> { new SourceChunk { Code = source, LineCount = source.Split('\n').Length } };
            return chunks;
        }
    }
}

