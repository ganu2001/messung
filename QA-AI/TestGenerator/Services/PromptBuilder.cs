using System;
using System.IO;
using System.Linq;
using System.Text;
using TestGenerator.Models;

namespace TestGenerator.Services
{
    public class PromptBuilder
    {
        private readonly string _templatesPath;

        public PromptBuilder(string templatesPath)
        {
            _templatesPath = templatesPath;
        }

        public string BuildUnitTestPrompt(TestGenerationRequest request)
        {
            // Load template
            var template = File.ReadAllText(Path.Combine(_templatesPath, "UnitTestPrompt.txt"));

            // Fill placeholders with code context summary
            var classes = request.CodeContext.Classes;
            var classList = string.Join("\n\n", classes.Select(c =>
            {
                var methods = string.Join("\n", c.Methods.Select(m => $"- {m.ReturnType} {m.Name}({string.Join(", ", m.Parameters.Select(p => $"{p.Type} {p.Name}"))})"));
                return $"Class: {c.FullName}\nBase: {c.BaseType}\nMethods:\n{methods}\nSource:\n{c.SourceCode}";
            }));

            var sb = new StringBuilder();
            sb.AppendLine(template.Replace("{TestFramework}", request.TestFramework)
                                  .Replace("{TestNamespace}", request.TestNamespace)
                                  .Replace("{ClassContext}", classList)
                                  .Replace("{MaxScenarios}", request.MaxScenarios.ToString()));

            return sb.ToString();
        }

        // Additional builders for integration/UI can be added similarly
    }
}
