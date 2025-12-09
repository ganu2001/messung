using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using RequirementValidator.Models;

namespace RequirementValidator.Services
{
    public class CodeChangeAnalyzer
    {
        private readonly string _solutionDir;

        public CodeChangeAnalyzer(string solutionPath)
        {
            _solutionDir = Path.GetDirectoryName(solutionPath)!;
        }

        public List<CodeChange> AnalyzeChangesRelativeToHead(string filePath)
        {
            var result = new List<CodeChange>();

            string fullPath = Path.GetFullPath(filePath);
            string relPath = Path.GetRelativePath(_solutionDir, fullPath);

            string diff = RunGitDiff(relPath);

            if (string.IsNullOrWhiteSpace(diff))
                return result;

            // Parse @@ -oldStart,oldCount +newStart,newCount @@ hunks
            var rx = new Regex(@"@@\s+-\d+(?:,\d+)?\s+\+(?<start>\d+)(?:,(?<count>\d+))?\s+@@");

            foreach (Match m in rx.Matches(diff))
            {
                int start = int.Parse(m.Groups["start"].Value);
                int count = string.IsNullOrEmpty(m.Groups["count"].Value) ? 1 : int.Parse(m.Groups["count"].Value);

                result.Add(new CodeChange
                {
                    FilePath = relPath.Replace("\\", "/"),
                    StartLine = start,
                    EndLine = start + count - 1,
                    Kind = "Modified",
                    Summary = $"Changed lines {start}–{start + count - 1}"
                });
            }

            return result;
        }

        private string RunGitDiff(string relPath)
        {
            var psi = new ProcessStartInfo
            {
                FileName = "git",
                Arguments = $"diff --unified=0 HEAD -- \"{relPath}\"",
                WorkingDirectory = _solutionDir,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            using var p = Process.Start(psi);
            if (p == null)
                return string.Empty;

            string output = p.StandardOutput.ReadToEnd();
            p.WaitForExit();

            return output;
        }
    }
}
