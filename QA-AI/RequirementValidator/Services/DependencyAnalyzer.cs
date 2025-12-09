//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text.RegularExpressions;
//using RequirementValidator.Models;

//namespace RequirementValidator.Services
//{
//    /// <summary>
//    /// Analyzes dependencies between code components
//    /// </summary>
//    public class DependencyAnalyzer
//    {
//        private readonly string _solutionPath;

//        public DependencyAnalyzer(string solutionPath)
//        {
//            _solutionPath = solutionPath;
//        }

//        /// <summary>
//        /// Finds all files that use a specific class or method
//        /// </summary>
//        public List<Dependency> FindUsages(string className, string methodName = null)
//        {
//            var dependencies = new List<Dependency>();
//            var solutionDir = Path.GetDirectoryName(_solutionPath);

//            if (solutionDir == null)
//            {
//                return dependencies;
//            }

//            var csFiles = Directory.GetFiles(solutionDir, "*.cs", SearchOption.AllDirectories)
//                .Where(f => !f.Contains("\\bin\\") && !f.Contains("\\obj\\") && 
//                           !f.Contains("\\Tests\\") && !f.Contains("\\Test\\"));

//            foreach (var file in csFiles)
//            {
//                try
//                {
//                    var content = File.ReadAllText(file);
//                    var relativePath = Path.GetRelativePath(solutionDir, file);

//                    // Check for class usage
//                    if (content.Contains(className) && !content.Contains($"class {className}"))
//                    {
//                        var relationship = "Uses class";
//                        var riskLevel = RiskLevel.Medium;

//                        // If it's a public method call, higher risk
//                        if (!string.IsNullOrEmpty(methodName) && content.Contains($"{className}.{methodName}"))
//                        {
//                            relationship = $"Calls method {methodName}";
//                            riskLevel = RiskLevel.High;
//                        }

//                        dependencies.Add(new Dependency
//                        {
//                            ComponentName = className,
//                            FilePath = relativePath,
//                            Relationship = relationship,
//                            RiskLevel = riskLevel
//                        });
//                    }
//                }
//                catch
//                {
//                    // Skip files that can't be read
//                }
//            }

//            return dependencies.Distinct().ToList();
//        }

//        /// <summary>
//        /// Gets dependency graph for a file
//        /// </summary>
//        public DependencyGraph GetDependencyGraph(string filePath)
//        {
//            var graph = new DependencyGraph
//            {
//                FilePath = filePath
//            };

//            if (!File.Exists(filePath))
//            {
//                return graph;
//            }

//            var solutionDir = Path.GetDirectoryName(_solutionPath);
//            if (solutionDir == null)
//            {
//                return graph;
//            }

//            var content = File.ReadAllText(filePath);

//            // Extract class name
//            var classMatch = Regex.Match(content, @"class\s+(\w+)");
//            if (classMatch.Success)
//            {
//                var className = classMatch.Groups[1].Value;
//                graph.ClassName = className;

//                // Find what this class uses (direct dependencies)
//                graph.DirectDependencies = ExtractDependencies(content, solutionDir);

//                // Find what uses this class (reverse dependencies)
//                graph.ReverseDependencies = FindUsages(className);
//            }

//            return graph;
//        }

//        /// <summary>
//        /// Extracts dependencies from code content
//        /// </summary>
//        private List<Dependency> ExtractDependencies(string content, string solutionDir)
//        {
//            var dependencies = new List<Dependency>();

//            // Find using statements
//            var usingMatches = Regex.Matches(content, @"using\s+([\w.]+);");
//            foreach (Match match in usingMatches)
//            {
//                var namespaceName = match.Groups[1].Value;
//                if (!namespaceName.StartsWith("System") && !namespaceName.StartsWith("Microsoft"))
//                {
//                    dependencies.Add(new Dependency
//                    {
//                        ComponentName = namespaceName,
//                        Relationship = "Uses namespace",
//                        RiskLevel = RiskLevel.Low
//                    });
//                }
//            }

//            // Find new object instantiations
//            var newMatches = Regex.Matches(content, @"new\s+([\w.]+)\s*\(");
//            foreach (Match match in newMatches)
//            {
//                var typeName = match.Groups[1].Value;
//                dependencies.Add(new Dependency
//                {
//                    ComponentName = typeName,
//                    Relationship = "Instantiates",
//                    RiskLevel = RiskLevel.Medium
//                });
//            }

//            return dependencies.Distinct().ToList();
//        }
//    }

//    /// <summary>
//    /// Represents a dependency graph for a file
//    /// </summary>
//    public class DependencyGraph
//    {
//        public string FilePath { get; set; }
//        public string ClassName { get; set; }
//        public List<Dependency> DirectDependencies { get; set; }
//        public List<Dependency> ReverseDependencies { get; set; }

//        public DependencyGraph()
//        {
//            DirectDependencies = new List<Dependency>();
//            ReverseDependencies = new List<Dependency>();
//        }
//    }
//}

<<<<<<< Updated upstream
=======
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
>>>>>>> Stashed changes
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.MSBuild;
using RequirementValidator.Models;

namespace RequirementValidator.Services
{
<<<<<<< Updated upstream
=======
    /// <summary>
    /// Deep dependency analyzer using Roslyn + MSBuild.
    /// - Finds all symbols (types, methods, properties) declared in a file.
    /// - For each symbol, finds references across the entire solution.
    /// - Aggregates them per dependent file, with:
    ///     * Relationship text (Calls method X, Uses type Y, ...)
    ///     * Exact line numbers in the dependent file.
    /// </summary>
>>>>>>> Stashed changes
    public class DependencyAnalyzer
    {
        private readonly string _solutionPath;
        private readonly Lazy<Solution> _solution;

        public DependencyAnalyzer(string solutionPath)
        {
            // Expect solutionPath to be a .sln file path
            _solutionPath = Path.GetFullPath(solutionPath);

            _solution = new Lazy<Solution>(() =>
            {
<<<<<<< Updated upstream
                // Ensure MSBuild is registered once
                if (!MSBuildLocator.IsRegistered)
                {
                    var forcedPath = @"C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin";

                    if (!Directory.Exists(forcedPath))
                        throw new Exception("Forced MSBuild path not found at: " + forcedPath);

                    MSBuildLocator.RegisterMSBuildPath(forcedPath);
=======
                // Ensure MSBuild is registered once.
                if (!MSBuildLocator.IsRegistered)
                {
                    // If you have a specific MSBuild path, keep this.
                    // Otherwise, fall back to defaults.
                    var forcedPath = @"C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin";

                    if (Directory.Exists(forcedPath))
                    {
                        MSBuildLocator.RegisterMSBuildPath(forcedPath);
                    }
                    else
                    {
                        // Try automatic detection
                        MSBuildLocator.RegisterDefaults();
                    }
>>>>>>> Stashed changes
                }

                var workspace = MSBuildWorkspace.Create();
                return workspace.OpenSolutionAsync(_solutionPath)
                                .GetAwaiter()
                                .GetResult();
            });
        }

        /// <summary>
        /// Returns all files that reference symbols declared in the given file.
        /// </summary>
<<<<<<< Updated upstream
        public List<FileDependency> GetReverseDependencies(string relativeFilePath)
        {
            return GetReverseDependenciesAsync(relativeFilePath)
=======
        /// <param name="filePath">
        /// File path of the changed file (can be absolute or relative).
        /// </param>
        public List<FileDependency> GetReverseDependencies(string filePath)
        {
            return GetReverseDependenciesAsync(filePath)
>>>>>>> Stashed changes
                   .GetAwaiter()
                   .GetResult();
        }

<<<<<<< Updated upstream
        private async Task<List<FileDependency>> GetReverseDependenciesAsync(string relativeFilePath)
        {
            var result = new Dictionary<string, FileDependency>(StringComparer.OrdinalIgnoreCase);

            var solution = _solution.Value;

            // Find the document corresponding to the target file
            var doc = FindDocumentForPath(solution, relativeFilePath);
            if (doc == null)
=======
        private async Task<List<FileDependency>> GetReverseDependenciesAsync(string filePath)
        {
            var solution = _solution.Value;
            var result = new Dictionary<string, FileDependency>(StringComparer.OrdinalIgnoreCase);

            // Find the document corresponding to the target file
            var targetDoc = FindDocumentForPath(solution, filePath);
            if (targetDoc == null)
>>>>>>> Stashed changes
            {
                return result.Values.ToList();
            }

<<<<<<< Updated upstream
            var semanticModel = await doc.GetSemanticModelAsync().ConfigureAwait(false);
=======
            var semanticModel = await targetDoc.GetSemanticModelAsync().ConfigureAwait(false);
>>>>>>> Stashed changes
            if (semanticModel == null)
                return result.Values.ToList();

            var root = await semanticModel.SyntaxTree.GetRootAsync().ConfigureAwait(false);

            // Collect all declared symbols (classes, methods, properties, etc.) in the file
            var declaredSymbols = new List<ISymbol>();

<<<<<<< Updated upstream
            // Classes / structs / records
=======
            // Types: classes, structs, records, interfaces
>>>>>>> Stashed changes
            foreach (var typeDecl in root.DescendantNodes().OfType<TypeDeclarationSyntax>())
            {
                var symbol = semanticModel.GetDeclaredSymbol(typeDecl);
                if (symbol != null)
                    declaredSymbols.Add(symbol);
            }

<<<<<<< Updated upstream
            // Methods
=======
            // Methods (incl. constructors)
>>>>>>> Stashed changes
            foreach (var methodDecl in root.DescendantNodes().OfType<BaseMethodDeclarationSyntax>())
            {
                var symbol = semanticModel.GetDeclaredSymbol(methodDecl);
                if (symbol != null)
                    declaredSymbols.Add(symbol);
            }

            // Properties
            foreach (var propDecl in root.DescendantNodes().OfType<PropertyDeclarationSyntax>())
            {
                var symbol = semanticModel.GetDeclaredSymbol(propDecl);
                if (symbol != null)
                    declaredSymbols.Add(symbol);
            }

            if (declaredSymbols.Count == 0)
                return result.Values.ToList();

<<<<<<< Updated upstream
=======
            var solutionDir = Path.GetDirectoryName(_solutionPath);

>>>>>>> Stashed changes
            // For each symbol, find references across the whole solution
            foreach (var symbol in declaredSymbols)
            {
                var references = await SymbolFinder.FindReferencesAsync(symbol, solution)
                                                   .ConfigureAwait(false);

                foreach (var refResult in references)
                {
                    foreach (var loc in refResult.Locations)
                    {
                        var location = loc.Location;
                        var refDoc = solution.GetDocument(location.SourceTree);
                        if (refDoc == null || refDoc.FilePath == null)
                            continue;

<<<<<<< Updated upstream
                        var refPath = NormalizePath(refDoc.FilePath);

                        // Skip references inside the same file
                        if (IsSameFile(refPath, relativeFilePath))
                            continue;

=======
                        // Skip references in the same file
                        if (refDoc.Id == targetDoc.Id)
                            continue;

                        var refPathFull = refDoc.FilePath;
                        string refPath = refPathFull;

                        if (solutionDir != null)
                        {
                            // Make it relative to solution dir for nicer output
                            refPath = Path.GetRelativePath(solutionDir, refPathFull);
                        }

                        refPath = NormalizePath(refPath);

>>>>>>> Stashed changes
                        if (!result.TryGetValue(refPath, out var dep))
                        {
                            dep = new FileDependency
                            {
                                FilePath = refPath,
                                Relationship = string.Empty
                            };
                            result[refPath] = dep;
                        }

<<<<<<< Updated upstream
=======
                        // Line number of the usage
                        var lineSpan = location.GetLineSpan();
                        var lineNumber = lineSpan.StartLinePosition.Line + 1; // 1-based

                        if (!dep.LineNumbers.Contains(lineNumber))
                            dep.LineNumbers.Add(lineNumber);

>>>>>>> Stashed changes
                        // Build a human-readable relationship
                        string relPart = symbol.Kind switch
                        {
                            SymbolKind.Method => $"Calls method {symbol.Name}",
                            SymbolKind.NamedType => $"Uses type {symbol.Name}",
                            SymbolKind.Property => $"Uses property {symbol.Name}",
                            _ => $"References {symbol.Name}"
                        };

                        if (string.IsNullOrEmpty(dep.Relationship))
<<<<<<< Updated upstream
                            dep.Relationship = relPart;
                        else if (!dep.Relationship.Contains(relPart, StringComparison.OrdinalIgnoreCase))
                            dep.Relationship += $", {relPart}";
=======
                        {
                            dep.Relationship = relPart;
                        }
                        else if (!dep.Relationship.Contains(relPart, StringComparison.OrdinalIgnoreCase))
                        {
                            // Append, avoid duplicates
                            dep.Relationship += $", {relPart}";
                        }
>>>>>>> Stashed changes
                    }
                }
            }

<<<<<<< Updated upstream
            return result.Values.ToList();
        }

        private static bool IsSameFile(string normalizedRefPath, string relativeFilePath)
        {
            var normalizedTarget = NormalizePath(relativeFilePath);
            return string.Equals(normalizedRefPath, normalizedTarget, StringComparison.OrdinalIgnoreCase);
=======
            // Sort line numbers for each dependency
            foreach (var dep in result.Values)
            {
                dep.LineNumbers = dep.LineNumbers
                    .Distinct()
                    .OrderBy(n => n)
                    .ToList();
            }

            return result.Values.ToList();
>>>>>>> Stashed changes
        }

        private static string NormalizePath(string path)
        {
            return path.Replace('\\', '/');
        }

<<<<<<< Updated upstream
        private Document? FindDocumentForPath(Solution solution, string relativeFilePath)
        {
            string normalized = NormalizePath(relativeFilePath);
=======
        /// <summary>
        /// Finds the Roslyn document corresponding to the given path
        /// (absolute or relative). Uses EndsWith matching so both "src/Foo.cs"
        /// and "C:\repo\src\Foo.cs" work.
        /// </summary>
        private Document? FindDocumentForPath(Solution solution, string filePath)
        {
            string normalizedInput = NormalizePath(Path.GetFullPath(filePath));
>>>>>>> Stashed changes

            foreach (var proj in solution.Projects)
            {
                foreach (var doc in proj.Documents)
                {
<<<<<<< Updated upstream
                    if (doc.FilePath == null) continue;

                    var docPath = NormalizePath(doc.FilePath);
                    if (docPath.EndsWith(normalized, StringComparison.OrdinalIgnoreCase))
=======
                    if (doc.FilePath == null)
                        continue;

                    var docPath = NormalizePath(doc.FilePath);

                    // exact full-path match
                    if (string.Equals(docPath, normalizedInput, StringComparison.OrdinalIgnoreCase))
                        return doc;

                    // allow relative-ish matching
                    if (docPath.EndsWith(NormalizePath(filePath), StringComparison.OrdinalIgnoreCase))
>>>>>>> Stashed changes
                        return doc;
                }
            }

            return null;
        }
    }
}

<<<<<<< Updated upstream
=======


>>>>>>> Stashed changes
