using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.MSBuild;
using RequirementValidator.Models;

namespace RequirementValidator.Services
{
    public class DependencyAnalyzer
    {
        private readonly string _solutionPath;
        private readonly Lazy<Solution> _solution;

        public DependencyAnalyzer(string solutionPath)
        {
            _solutionPath = Path.GetFullPath(solutionPath);

            _solution = new Lazy<Solution>(() =>
            {
                if (!MSBuildLocator.IsRegistered)
                {
                    var forcedPath = @"C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin";

                    if (Directory.Exists(forcedPath))
                    {
                        MSBuildLocator.RegisterMSBuildPath(forcedPath);
                    }
                    else
                    {
                        MSBuildLocator.RegisterDefaults();
                    }
                }

                var workspace = MSBuildWorkspace.Create();
                return workspace.OpenSolutionAsync(_solutionPath)
                                .GetAwaiter()
                                .GetResult();
            });
        }

        /// <summary>
        /// Gets reverse dependencies for a file (files referencing symbols from this file).
        /// </summary>
        public List<FileDependency> GetReverseDependencies(string filePath)
        {
            return GetReverseDependenciesAsync(filePath)
                .GetAwaiter()
                .GetResult();
        }

        private async Task<List<FileDependency>> GetReverseDependenciesAsync(string filePath)
        {
            var solution = _solution.Value;
            var result = new Dictionary<string, FileDependency>(StringComparer.OrdinalIgnoreCase);

            var targetDoc = FindDocumentForPath(solution, filePath);
            if (targetDoc == null)
                return result.Values.ToList();

            var semanticModel = await targetDoc.GetSemanticModelAsync().ConfigureAwait(false);
            if (semanticModel == null)
                return result.Values.ToList();

            var root = await semanticModel.SyntaxTree.GetRootAsync().ConfigureAwait(false);
            var declaredSymbols = new List<ISymbol>();

            // Types (classes, structs, records, interfaces)
            foreach (var typeDecl in root.DescendantNodes().OfType<TypeDeclarationSyntax>())
            {
                var symbol = semanticModel.GetDeclaredSymbol(typeDecl);
                if (symbol != null)
                    declaredSymbols.Add(symbol);
            }

            // Methods / constructors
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

            var solutionDir = Path.GetDirectoryName(_solutionPath);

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

                        // Skip self-references
                        if (refDoc.Id == targetDoc.Id)
                            continue;

                        var fullRefPath = refDoc.FilePath;
                        string relativePath = fullRefPath;

                        if (solutionDir != null)
                            relativePath = Path.GetRelativePath(solutionDir, fullRefPath);

                        relativePath = NormalizePath(relativePath);

                        if (!result.TryGetValue(relativePath, out var dep))
                        {
                            dep = new FileDependency
                            {
                                FilePath = relativePath,
                                LineNumbers = new List<int>(),
                                Relationship = string.Empty
                            };
                            result[relativePath] = dep;
                        }

                        // Add line number
                        var lineSpan = location.GetLineSpan();
                        int lineNumber = lineSpan.StartLinePosition.Line + 1;

                        if (!dep.LineNumbers.Contains(lineNumber))
                            dep.LineNumbers.Add(lineNumber);

                        // Build relationship string
                        string relation = symbol.Kind switch
                        {
                            SymbolKind.Method => $"Calls method {symbol.Name}",
                            SymbolKind.NamedType => $"Uses type {symbol.Name}",
                            SymbolKind.Property => $"Uses property {symbol.Name}",
                            _ => $"References {symbol.Name}"
                        };

                        if (string.IsNullOrEmpty(dep.Relationship))
                        {
                            dep.Relationship = relation;
                        }
                        else if (!dep.Relationship.Contains(relation, StringComparison.OrdinalIgnoreCase))
                        {
                            dep.Relationship += $", {relation}";
                        }
                    }
                }
            }

            // Sort line numbers
            foreach (var dep in result.Values)
            {
                dep.LineNumbers = dep.LineNumbers
                    .Distinct()
                    .OrderBy(n => n)
                    .ToList();
            }

            return result.Values.ToList();
        }

        private static string NormalizePath(string path)
        {
            return path.Replace('\\', '/');
        }

        /// <summary>
        /// Finds the Roslyn document that matches a given path (absolute or relative).
        /// </summary>
        private Document? FindDocumentForPath(Solution solution, string filePath)
        {
            string normalizedFull = NormalizePath(Path.GetFullPath(filePath));
            string normalizedInputEnding = NormalizePath(filePath);

            foreach (var proj in solution.Projects)
            {
                foreach (var doc in proj.Documents)
                {
                    if (doc.FilePath == null)
                        continue;

                    string docPath = NormalizePath(doc.FilePath);

                    // Full match
                    if (string.Equals(docPath, normalizedFull, StringComparison.OrdinalIgnoreCase))
                        return doc;

                    // Relative match
                    if (docPath.EndsWith(normalizedInputEnding, StringComparison.OrdinalIgnoreCase))
                        return doc;
                }
            }

            return null;
        }
    }
}
