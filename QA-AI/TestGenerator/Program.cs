using CodeAnalyzer.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using TestGenerator.Models;
using TestGenerator.Services;

namespace TestGenerator
{
    class Program
    {
        static async Task<int> Main(string[] args)
        {
            Console.WriteLine("=== AI QA Framework - TestGenerator ===");

            if (args.Length == 0)
            {
                ShowHelp();
                return 1;
            }

            // ?? Load API key (App.config first, fallback env var)
            //string apiKey =  Environment.GetEnvironmentVariable("OPENAI_API_KEY");

            //if (string.IsNullOrWhiteSpace(apiKey))
            //{
            //    Console.ForegroundColor = ConsoleColor.Red;
            //    Console.WriteLine("? ERROR: Missing OpenAI API Key.");
            //    Console.WriteLine("? Add it to App.config or run:");
            //    Console.WriteLine(@"   setx OPENAI_API_KEY ""your_key_here""");
            //    Console.ResetColor();
            //    return 2;
            //}

            //Console.ForegroundColor = ConsoleColor.Green;
            //Console.WriteLine("? OpenAI API Key Loaded");
            //Console.ResetColor();

            // TEMP: Hardcoded API Key (for testing only)
            string apiKey = "OPENAI_API_KEY";

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("? ERROR: Missing OpenAI API Key (Hardcoded value is empty).");
                Console.ResetColor();
                return 2;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("? OpenAI API Key Loaded (Hardcoded)");
            Console.ResetColor();


            var requestJson = args[0];
            string outputDir = "GeneratedTests";
            if (args.Length > 1) outputDir = args[1];

            CodeContext codeContext;

            if (File.Exists(requestJson) && Path.GetExtension(requestJson).Equals(".json", StringComparison.OrdinalIgnoreCase))
            {
                var json = File.ReadAllText(requestJson);

                // Detect single or multiple contexts
                if (json.TrimStart().StartsWith("["))
                {
                    var list = JsonConvert.DeserializeObject<List<CodeContext>>(json);

                    if (list == null || list.Count == 0)
                        throw new Exception("? No CodeContext entries found in JSON.");

                    codeContext = list[0];
                    Console.WriteLine($"Multiple contexts detected ? Using: {codeContext.FilePath}");
                }
                else
                {
                    codeContext = JsonConvert.DeserializeObject<CodeContext>(json)
                        ?? throw new Exception("? Failed to parse CodeContext JSON.");
                }
            }
            else if (File.Exists(requestJson))
            {
                throw new Exception("? Please pass a CodeAnalyzer JSON (.json) file.");
            }
            else
            {
                throw new Exception("? Input file not found.");
            }

            var req = new TestGenerationRequest
            {
                CodeContext = codeContext,
                OutputDirectory = outputDir,
                TestNamespace = "XMPS2000.UnitTests",
                TestFramework = "xunit"
            };

            var templatesPath = Path.Combine(AppContext.BaseDirectory, "Templates");
            var promptBuilder = new PromptBuilder(templatesPath);

            // ?? Pass key into service
            var llm = new OpenAIService(apiKey);

            var validator = new CodeValidator();
            var generator = new TestCodeGenerator(llm, promptBuilder, validator);

            var response = await generator.GenerateUnitTestsAsync(req);

            Console.WriteLine();
            Console.WriteLine("=== Generation Result ===");
            Console.WriteLine($"File: {response.FileName}");
            Console.WriteLine($"IsValid: {response.IsValid}");
            Console.WriteLine($"ValidationMessage: {response.ValidationMessage}");

            if (response.IsValid)
                Console.WriteLine($"?? Saved to: {Path.Combine(req.OutputDirectory, response.FileName)}");

            return response.IsValid ? 0 : 2;
        }

        static void ShowHelp()
        {
            Console.WriteLine("Usage: TestGenerator <CodeContext.json> [outputDirectory]");
            Console.WriteLine("Example: TestGenerator ./frmMain-analysis.json GeneratedTests");
        }
    }
}
