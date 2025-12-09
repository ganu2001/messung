using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RequirementValidator.Models;

namespace RequirementValidator.Services
{
    public static class MethodImpactAnalyzer
    {
        /// <summary>
        /// Build method → call sites map, but ONLY for methods whose bodies intersect changed lines.
        /// </summary>
        public static List<MethodImpact> BuildMethodImpactMap(
            List<FileDependency> deps,
            SemanticModel semantic,
            List<CodeChange> codeChanges)
        {
            var result = new List<MethodImpact>();

            var root = semantic.SyntaxTree.GetRoot();

            // Find methods that intersect with any changed range
            var candidateMethods = root.DescendantNodes()
                .OfType<MethodDeclarationSyntax>()
                .Where(m => IntersectsChanges(m, codeChanges))
                .Select(m => semantic.GetDeclaredSymbol(m))
                .Where(s => s != null)
                .Cast<IMethodSymbol>()
                .ToList();

            foreach (var methodSymbol in candidateMethods)
            {
                string methodName = methodSymbol.Name;

                var impact = new MethodImpact
                {
                    MethodName = methodName
                };

                foreach (var dep in deps)
                {
                    foreach (var call in dep.CallSites)
                    {
                        if (call.TargetMethod == methodName)
                        {
                            impact.CallSites.Add(new CallSite
                            {
                                FilePath = dep.FilePath,
                                CallerMethod = call.CallerMethod,
                                LineNumber = call.LineNumber,
                                TargetMethod = methodName
                            });
                        }
                    }
                }

                if (impact.CallSites.Count > 0)
                    result.Add(impact);
            }

            return result;
        }

        private static bool IntersectsChanges(MethodDeclarationSyntax method, List<CodeChange> changes)
        {
            var span = method.SyntaxTree.GetLineSpan(method.Span);
            int methodStart = span.StartLinePosition.Line + 1;
            int methodEnd = span.EndLinePosition.Line + 1;

            foreach (var c in changes)
            {
                if (c.StartLine <= methodEnd && c.EndLine >= methodStart)
                    return true;
            }

            return false;
        }
    }
}
