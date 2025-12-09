using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System;
using System.Linq;
using System.Collections.Generic;

namespace TestGenerator.Services
{
    public class CodeValidator
    {
        /// <summary>
        /// Validates that the provided C# source compiles (basic check).
        /// Returns (isValid, diagnosticsMessage)
        /// </summary>
        public (bool, string) ValidateCSharpCode(string source)
        {
            try
            {
                var syntaxTree = CSharpSyntaxTree.ParseText(source);
                var refs = new List<MetadataReference>
                {
                    MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
                    // Add references to common assemblies used in tests (xUnit, FluentAssertions) if available
                };

                var compilation = CSharpCompilation.Create(
                    assemblyName: "GeneratedTestsAssembly",
                    syntaxTrees: new[] { syntaxTree },
                    references: refs,
                    options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                );

                var diagnostics = compilation.GetDiagnostics();
                var errors = diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToList();

                if (!errors.Any())
                    return (true, "OK");

                var message = string.Join(Environment.NewLine, errors.Select(e => e.ToString()));
                return (false, message);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
