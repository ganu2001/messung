using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Test.Generation
{
    /// <summary>
    /// Responsible for mapping source->test path, creating test files, and merging incremental generated code into existing test files.
    /// Merge strategy B: Insert generated test methods next to related tests (by markers or by nearest method).
    /// </summary>
    public class TestFileManager
    {
        private readonly string _srcRoot;
        private readonly string _outRoot;

        public TestFileManager(string srcRoot, string outRoot)
        {
            _srcRoot = srcRoot;
            _outRoot = outRoot;
            Directory.CreateDirectory(_outRoot);
        }

        public string GetTestFilePathForSource(string relativeSourcePath)
        {
            // change extension to .Tests.cs and put under outRoot preserving folder structure
            var testRel = Path.ChangeExtension(relativeSourcePath, ".Tests.cs");
            var dest = Path.Combine(_outRoot, testRel);
            var destDir = Path.GetDirectoryName(dest);
            if (!string.IsNullOrEmpty(destDir) && !Directory.Exists(destDir))
                Directory.CreateDirectory(destDir);
            return dest;
        }

        public void CreateTestFile(string relativeSourcePath, string content)
        {
            var dest = GetTestFilePathForSource(relativeSourcePath);
            File.WriteAllText(dest, NormalizeGeneratedFile(relativeSourcePath, content));
            Console.WriteLine($"  Created test file: {dest}");
        }

        public void OverwriteTestFile(string relativeSourcePath, string content)
        {
            var dest = GetTestFilePathForSource(relativeSourcePath);
            File.WriteAllText(dest, NormalizeGeneratedFile(relativeSourcePath, content));
            Console.WriteLine($"  Overwrote test file (fallback): {dest}");
        }

        /// <summary>
        /// Merge generated code blocks keyed by method name into existing test file.
        /// Each generated block must include markers BEGIN_AUTOGEN_FOR:Method and END_AUTOGEN_FOR:Method.
        /// If marker exists, replace region. If not, insert the block in the test class body near related tests.
        /// If no test class exists in file, append the block to end of file.
        /// </summary>
        public void MergeGeneratedTests(string relativeSourcePath, Dictionary<string,string> generatedPerMethod)
        {
            var dest = GetTestFilePathForSource(relativeSourcePath);
            if (!File.Exists(dest))
            {
                // fallback: create new test file with combined generated contents
                var combined = string.Join(Environment.NewLine + Environment.NewLine, generatedPerMethod.Values);
                CreateTestFile(relativeSourcePath, combined);
                return;
            }

            var existing = File.ReadAllText(dest);
            var tree = CSharpSyntaxTree.ParseText(existing);
            var root = tree.GetRoot();
            var classes = root.DescendantNodes().OfType<ClassDeclarationSyntax>().ToList();

            if (classes.Count == 0)
            {
                // No class found: append generated blocks
                var combined = existing + Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine + Environment.NewLine, generatedPerMethod.Values);
                File.WriteAllText(dest, combined);
                Console.WriteLine($"  Merged: appended generated tests to file (no test class found): {dest}");
                return;
            }

            // Choose the first test class in file as insertion target (common pattern)
            var testClass = classes[0];
            var testClassSpan = testClass.Span;
            int insertPos = testClassSpan.End - 1; // before closing brace

            var sb = new StringBuilder(existing);

            // For deterministic insertion/replace, process each generated block:
            // If markers exist in file, replace content between them, else insert before end of class.
            foreach (var kv in generatedPerMethod)
            {
                var method = kv.Key;
                var block = kv.Value.Trim();

                string beginMarker = $"// BEGIN_AUTOGEN_FOR:{method}";
                string endMarker = $"// END_AUTOGEN_FOR:{method}";

                int beginIndex = existing.IndexOf(beginMarker, StringComparison.Ordinal);
                int endIndex = existing.IndexOf(endMarker, StringComparison.Ordinal);

                if (beginIndex >= 0 && endIndex > beginIndex)
                {
                    // Replace existing region
                    int replaceStart = beginIndex;
                    int replaceLength = endIndex + endMarker.Length - beginIndex;
                    sb.Remove(replaceStart, replaceLength);
                    sb.Insert(replaceStart, block + Environment.NewLine);
                    // Update existing text for subsequent searches
                    existing = sb.ToString();
                    Console.WriteLine($"  Replaced existing generated region for method: {method}");
                }
                else
                {
                    // Insert before end of class (try to place near related tests if possible)
                    var insertionPoint = FindBestInsertionPointForMethod(root, method, testClass);
                    if (insertionPoint >= 0)
                    {
                        sb.Insert(insertionPoint, Environment.NewLine + block + Environment.NewLine);
                        existing = sb.ToString();
                        // After insertion, we need to reparse root for next insertions to compute accurate indexes
                        tree = CSharpSyntaxTree.ParseText(existing);
                        root = tree.GetRoot();
                        testClass = root.DescendantNodes().OfType<ClassDeclarationSyntax>().FirstOrDefault() ?? testClass;
                        Console.WriteLine($"  Inserted generated tests for {method} near related tests.");
                    }
                    else
                    {
                        // fallback: insert before class end brace
                        int pos = FindClassInsertPosition(sb.ToString(), testClass);
                        sb.Insert(pos, Environment.NewLine + block + Environment.NewLine);
                        existing = sb.ToString();
                        tree = CSharpSyntaxTree.ParseText(existing);
                        root = tree.GetRoot();
                        testClass = root.DescendantNodes().OfType<ClassDeclarationSyntax>().FirstOrDefault() ?? testClass;
                        Console.WriteLine($"  Inserted generated tests for {method} at class end (fallback).");
                    }
                }
            }

            // Save merged content
            File.WriteAllText(dest, sb.ToString());
            Console.WriteLine($"  Merged generated tests into: {dest}");
        }

        private int FindBestInsertionPointForMethod(SyntaxNode root, string methodName, ClassDeclarationSyntax testClass)
        {
            // Heuristic: find existing test method nodes that reference the method name in their body or have comment markers.
            var methodNodes = testClass.DescendantNodes().OfType<MethodDeclarationSyntax>().ToList();

            foreach (var m in methodNodes)
            {
                var bodyText = m.ToFullString();
                if (bodyText.Contains(methodName, StringComparison.OrdinalIgnoreCase) ||
                    m.Identifier.Text.IndexOf(methodName, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    // insert after this method
                    return m.FullSpan.End;
                }
            }

            // If none found, try to find existing autogenerated marker related to same method
            var text = root.GetText().ToString();
            var marker = $"// BEGIN_AUTOGEN_FOR:{methodName}";
            var idx = text.IndexOf(marker, StringComparison.Ordinal);
            if (idx >= 0)
                return idx; // unlikely as we checked earlier

            // No good spot found
            return -1;
        }

        private int FindClassInsertPosition(string currentContent, ClassDeclarationSyntax testClass)
        {
            // find position of last '}' of the class by looking at testClass.FullSpan.End
            // but ensure we insert just before the final '}' character of the class
            var classText = testClass.ToFullString();
            int classStartInDoc = currentContent.IndexOf(classText, StringComparison.Ordinal);
            if (classStartInDoc >= 0)
            {
                // find last closing brace in the class text
                int lastBraceInClass = classStartInDoc + classText.LastIndexOf('}');
                if (lastBraceInClass >= 0) return lastBraceInClass;
            }

            // fallback to append end of file
            return currentContent.Length;
        }

        private string NormalizeGeneratedFile(string relativeSourcePath, string content)
        {
            // Try to ensure basic using directives and namespace + class scaffolding if AI returns only method tests.
            // If content already contains a namespace or class, keep as-is.
            if (content.Contains("namespace") || content.Contains("class "))
                return content;

            var ns = "GeneratedTests." + SanitizeNamespace(relativeSourcePath);
            var className = SanitizeClassName(relativeSourcePath) + "Tests";

            var sb = new StringBuilder();
            sb.AppendLine("using Xunit;");
            sb.AppendLine("using System;");
            sb.AppendLine();
            sb.AppendLine($"namespace {ns}");
            sb.AppendLine("{");
            sb.AppendLine($"    public class {className}");
            sb.AppendLine("    {");
            sb.AppendLine(content);
            sb.AppendLine("    }");
            sb.AppendLine("}");
            return sb.ToString();
        }

        private static string SanitizeNamespace(string path)
        {
            var ns = path.Replace('\\', '.').Replace('/', '.');
            ns = System.Text.RegularExpressions.Regex.Replace(ns, @"[^A-Za-z0-9_.]", "_");
            return ns;
        }
        private static string SanitizeClassName(string path)
        {
            var name = Path.GetFileNameWithoutExtension(path);
            name = System.Text.RegularExpressions.Regex.Replace(name, @"[^A-Za-z0-9_]", "_");
            return name;
        }
    }
}
