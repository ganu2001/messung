using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Test.Generation
{
    public class TestGeneratorService
    {
        private readonly string _apiKey;
        private readonly string _model;
        private readonly int _chunkSizeLines;
        private readonly string _srcRoot;
        private readonly string _outRoot;

        private readonly OpenAiClient _ai;
        private readonly FileChunker _chunker;
        private readonly TestFileManager _testManager;

        public TestGeneratorService(string apiKey, string model, int chunkSizeLines, string srcRoot, string outRoot)
        {
            _apiKey = apiKey;
            _model = model;
            _chunkSizeLines = chunkSizeLines;
            _srcRoot = Path.GetFullPath(srcRoot);
            _outRoot = Path.GetFullPath(outRoot);
            _ai = new OpenAiClient(apiKey, model);
            _chunker = new FileChunker();
            _testManager = new TestFileManager(_srcRoot, _outRoot);
        }

        public void GenerateAll()
        {
            var files = Directory.GetFiles(_srcRoot, "*.cs", SearchOption.AllDirectories)
                                 .Where(f => !f.EndsWith(".Designer.cs", StringComparison.OrdinalIgnoreCase))
                                 .ToList();

            foreach (var file in files)
            {
                try
                {
                    ProcessSourceFile(file);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ERROR processing {file}: {ex.Message}");
                }
            }
        }

        private void ProcessSourceFile(string sourceFile)
        {
            Console.WriteLine($"\n----\nProcessing: {sourceFile}");
            var rel = Path.GetRelativePath(_srcRoot, sourceFile).Replace('\\', '/');
            var testPath = _testManager.GetTestFilePathForSource(rel);

            bool testExists = File.Exists(testPath);

            if (!testExists)
            {
                Console.WriteLine("No test file found. Generating FULL test file.");
                var fullTests = GenerateFullTestsForFile(sourceFile);
                _testManager.CreateTestFile(rel, fullTests);
                return;
            }

            var changedLines = GitHelper.GetChangedLineRanges(_srcRoot, rel);
            if (changedLines.Count == 0)
            {
                Console.WriteLine("No changes detected in source relative to HEAD. Skipping.");
                return;
            }

            Console.WriteLine($"Detected changes in source (line ranges: {string.Join(", ", changedLines.Select(r => $"{r.start}-{r.end}"))}).");

            var changedMethods = GetChangedMethods(sourceFile, changedLines);
            if (changedMethods.Count == 0)
            {
                Console.WriteLine("No changed methods found. Generating FULL tests as fallback.");
                var fallback = GenerateFullTestsForFile(sourceFile);
                _testManager.OverwriteTestFile(rel, fallback);
                return;
            }

            Console.WriteLine($"Changed methods: {string.Join(", ", changedMethods.Select(m => m.Name))}");

            var generatedPerMethod = new Dictionary<string, string>();

            foreach (var method in changedMethods)
            {
                var prompt = BuildPromptForMethod(rel, method.MethodText, method.Name);
                var response = _ai.GenerateTestForPromptAsync(prompt).GetAwaiter().GetResult();
                var wrapped = WrapWithMarkers(method.Name, response);
                generatedPerMethod[method.Name] = wrapped;
                Thread.Sleep(200);
            }

            _testManager.MergeGeneratedTests(rel, generatedPerMethod);
        }

        private string GenerateFullTestsForFile(string sourceFile)
        {
            var content = File.ReadAllText(sourceFile);
            var chunks = _chunker.ChunkSourceByLinesAndMethods(content, _chunkSizeLines);

            var outputs = new List<string>();
            int idx = 0;

            foreach (var chunk in chunks)
            {
                idx++;
                Console.WriteLine($"  Generating chunk {idx}/{chunks.Count} ({chunk.LineCount} lines)...");
                var prompt = BuildPromptForFullFileChunk(
                    Path.GetRelativePath(_srcRoot, sourceFile).Replace('\\', '/'),
                    chunk.Code,
                    idx,
                    chunks.Count
                );
                var resp = _ai.GenerateTestForPromptAsync(prompt).GetAwaiter().GetResult();
                outputs.Add(resp);
                Thread.Sleep(200);
            }

            return string.Join(Environment.NewLine + Environment.NewLine, outputs);
        }

        private static string WrapWithMarkers(string methodName, string generated)
        {
            return $"// BEGIN_AUTOGEN_FOR:{methodName}\n{generated}\n// END_AUTOGEN_FOR:{methodName}\n";
        }

        private string BuildPromptForMethod(string relativeFilePath, string methodCode, string methodName)
        {
            return $@"
You are an AI assistant that writes **xUnit-compatible C# unit tests** for a single method.

File: {relativeFilePath}
Target method: {methodName}

Instructions:
- Produce compilable xUnit tests using [Fact] or [Theory].
- Prefer Moq if dependencies exist (add 'using Moq;').
- Generate deterministic, simple input values.
- Output ONLY test methods (or a class snippet).
- NO explanations.
- Wrap output between markers.

Here is the method code:
```
{methodCode}
```
";
        }

        private string BuildPromptForFullFileChunk(string relativeFilePath, string chunkCode, int chunkIndex, int chunkCount)
        {
            return $@"
You are an AI assistant that writes **xUnit-compatible C# unit tests**.

File: {relativeFilePath}
Chunk {chunkIndex} of {chunkCount}

Rules:
1. Generate xUnit tests for ALL methods inside this chunk.
2. Namespace: GeneratedTests.{SanitizeNamespace(relativeFilePath)}
3. Class name: {SanitizeClassName(relativeFilePath)}Tests
4. Include comments describing each test.
5. If needed, include helper methods inside the class.
6. Wrap ALL generated tests per method using:
// BEGIN_AUTOGEN_FOR:MethodName
// END_AUTOGEN_FOR:MethodName

Chunk code:
```
{chunkCode}
```
";
        }

        private static string SanitizeNamespace(string path)
        {
            var ns = path.Replace('/', '.').Replace('\\', '.');
            return System.Text.RegularExpressions.Regex.Replace(ns, @"[^A-Za-z0-9_.]", "_");
        }

        private static string SanitizeClassName(string path)
        {
            var name = Path.GetFileNameWithoutExtension(path);
            return System.Text.RegularExpressions.Regex.Replace(name, @"[^A-Za-z0-9_]", "_");
        }

        private List<ChangedMethod> GetChangedMethods(string sourceFilePath, List<(int start, int end)> changedRanges)
        {
            var text = File.ReadAllText(sourceFilePath);
            var tree = CSharpSyntaxTree.ParseText(text);
            var root = tree.GetRoot();
            var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>();

            var results = new List<ChangedMethod>();

            foreach (var method in methods)
            {
                var span = method.SyntaxTree.GetLineSpan(method.Span);
                int mStart = span.StartLinePosition.Line + 1;
                int mEnd = span.EndLinePosition.Line + 1;

                bool intersects = changedRanges.Any(r => !(r.end < mStart || r.start > mEnd));

                if (intersects)
                {
                    results.Add(new ChangedMethod
                    {
                        Name = method.Identifier.Text,
                        StartLine = mStart,
                        EndLine = mEnd,
                        MethodText = method.ToFullString()
                    });
                }
            }

            return results;
        }

        private class ChangedMethod
        {
            public string Name { get; set; } = "";
            public int StartLine { get; set; }
            public int EndLine { get; set; }
            public string MethodText { get; set; } = "";
        }
    }
}
