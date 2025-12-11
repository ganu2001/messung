using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Test.Generation
{
    public static class GitHelper
    {
        /// <summary>
        /// Returns list of changed line ranges (start,end) for the given relative path against HEAD.
        /// Uses: git diff -U0 HEAD -- <file>
        /// </summary>
        public static List<(int start,int end)> GetChangedLineRanges(string repoRoot, string relativePath)
        {
            var psi = new ProcessStartInfo
            {
                FileName = "git",
                Arguments = $"diff -U0 HEAD -- \"{relativePath}\"",
                WorkingDirectory = repoRoot,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            try
            {
                using var p = Process.Start(psi);
                if (p == null) return new List<(int,int)>();
                var outp = p.StandardOutput.ReadToEnd();
                p.WaitForExit();

                // Parse hunks: @@ -oldStart,oldCount +newStart,newCount @@
                var matches = Regex.Matches(outp, @"@@\s+-\d+(?:,\d+)?\s+\+(?<start>\d+)(?:,(?<count>\d+))?\s+@@");

                var ranges = new List<(int,int)>();
                foreach (Match m in matches)
                {
                    int start = int.Parse(m.Groups["start"].Value);
                    int count = string.IsNullOrEmpty(m.Groups["count"].Value) ? 1 : int.Parse(m.Groups["count"].Value);
                    ranges.Add((start, start + count - 1));
                }

                return ranges;
            }
            catch (Exception ex)
            {
                Console.WriteLine("GitHelper warning: " + ex.Message);
                return new List<(int,int)>();
            }
        }
    }
}
