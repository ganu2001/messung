using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using RequirementValidator.Models;
using RequirementValidator.Services;

namespace RequirementValidator
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                ShowHelp();
                return;
            }

            var command = args[0].ToLower();

            try
            {
                switch (command)
                {
                    case "create":
                        CreateRequirement(args);
                        break;

                    case "validate":
                        ValidateRequirement(args);
                        break;

                    case "validate-all":
                        ValidateAllRequirements(args);
                        break;

                    case "validate-changes":
                        ValidateChanges(args);
                        break;

                    case "analyze-impact":
                        AnalyzeImpact(args);
                        break;

                    case "link":
                        LinkFileToRequirement(args);
                        break;

                    case "status":
                        ShowStatus();
                        break;

                    default:
                        Console.WriteLine($"Unknown command: {command}");
                        ShowHelp();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                if (args.Contains("--debug"))
                    Console.WriteLine(ex.StackTrace);
                Environment.Exit(1);
            }
        }

<<<<<<< Updated upstream
=======
        // ---------------------------------------
        // PATH HELPERS
        // ---------------------------------------
>>>>>>> Stashed changes
        private static string GetSolutionPath(string[] args, int slnArgIndex)
        {
            if (args.Length > slnArgIndex && args[slnArgIndex].EndsWith(".sln"))
                return args[slnArgIndex];

            return FindSolutionFile();
        }

        private static string FindSolutionFile()
        {
            var dir = Directory.GetCurrentDirectory();

            while (dir != null)
            {
                var sln = Directory.GetFiles(dir, "*.sln").FirstOrDefault();
                if (sln != null)
                {
                    Console.WriteLine($"Using detected solution: {Path.GetFileName(sln)}");
                    return sln;
                }

                dir = Directory.GetParent(dir)?.FullName;
            }

            throw new FileNotFoundException("Solution file not found. Pass a .sln file explicitly.");
        }

<<<<<<< Updated upstream
=======
        // ---------------------------------------
        // COMMAND IMPLEMENTATIONS
        // ---------------------------------------

>>>>>>> Stashed changes
        private static void CreateRequirement(string[] args)
        {
            if (args.Length < 3)
            {
                Console.WriteLine("Usage: RequirementValidator create <title> <description> [acceptance-criteria...]");
                return;
            }

            var tracker = new RequirementTracker();
            var title = args[1];
            var description = args[2];
            var acceptanceCriteria = args.Length > 3 ? args.Skip(3).ToList() : null;

            var requirement = tracker.CreateRequirement(title, description, acceptanceCriteria);

            Console.WriteLine($"✔ Requirement created: {requirement.Id}");
            Console.WriteLine($"  Title: {requirement.Title}");
            Console.WriteLine($"  File: docs/requirements/{requirement.Id}.json");
        }

        private static void ValidateRequirement(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Usage: RequirementValidator validate <requirement-id> [solution.sln]");
                return;
            }

            var requirementId = args[1];
            var solutionPath = GetSolutionPath(args, 2);

            var tracker = new RequirementTracker();
            var validator = new RequirementValidatorService(
<<<<<<< Updated upstream
                tracker,
                new TestCoverageValidator(),
                new ImpactAnalyzerService(solutionPath)
            );
=======
                tracker, new TestCoverageValidator(), new ImpactAnalyzerService(solutionPath));
>>>>>>> Stashed changes

            var result = validator.ValidateRequirement(requirementId, solutionPath);

            PrintResult(requirementId, result);
            Environment.Exit(result.IsValid ? 0 : 1);
        }

        private static void ValidateAllRequirements(string[] args)
        {
            var solutionPath = GetSolutionPath(args, 1);

            var tracker = new RequirementTracker();
            var validator = new RequirementValidatorService(
<<<<<<< Updated upstream
                tracker,
                new TestCoverageValidator(),
                new ImpactAnalyzerService(solutionPath)
            );
=======
                tracker, new TestCoverageValidator(), new ImpactAnalyzerService(solutionPath));
>>>>>>> Stashed changes

            var results = validator.ValidateAllRequirements(solutionPath);

            Console.WriteLine($"\nValidating {results.Count} requirements...\n");

            int passed = results.Count(r => r.IsValid);
            int failed = results.Count - passed;

            foreach (var result in results)
<<<<<<< Updated upstream
            {
                PrintResult(result.RequirementId, result);
            }
=======
                PrintResult(result.RequirementId, result);
>>>>>>> Stashed changes

            Console.WriteLine($"\nSummary: {passed} passed, {failed} failed");
            Environment.Exit(failed > 0 ? 1 : 0);
        }

        private static void ValidateChanges(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Usage: RequirementValidator validate-changes <file1> [file2] [file3]... [solution.sln]");
                return;
            }

            var changedFiles = args.Skip(1).Where(a => !a.EndsWith(".sln")).ToList();
            var solutionPath = args.Last().EndsWith(".sln") ? args.Last() : GetSolutionPath(args, 99);

            var tracker = new RequirementTracker();
            var validator = new RequirementValidatorService(
<<<<<<< Updated upstream
                tracker,
                new TestCoverageValidator(),
                new ImpactAnalyzerService(solutionPath)
            );
=======
                tracker, new TestCoverageValidator(), new ImpactAnalyzerService(solutionPath));
>>>>>>> Stashed changes

            var results = validator.ValidateChangedFiles(changedFiles, solutionPath);

            if (!results.Any())
            {
                Console.WriteLine("No requirements found for changed files.");
                return;
            }

            Console.WriteLine($"\nValidating impacted requirements...\n");

            foreach (var result in results)
<<<<<<< Updated upstream
            {
                PrintResult(result.RequirementId, result);
            }
=======
                PrintResult(result.RequirementId, result);
>>>>>>> Stashed changes

            Environment.Exit(results.Any(r => !r.IsValid) ? 1 : 0);
        }

<<<<<<< Updated upstream
=======
        // -------------------------------------------------------
        // UPDATED analyze-impact WITH EXACT LINE MAPPING OUTPUT
        // -------------------------------------------------------
>>>>>>> Stashed changes
        private static void AnalyzeImpact(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Usage: RequirementValidator analyze-impact <file-path> [solution.sln]");
                return;
            }

            var filePath = args[1];
            var solutionPath = GetSolutionPath(args, 2);

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            var analyzer = new ImpactAnalyzerService(solutionPath);
            var analysis = analyzer.AnalyzeImpact(filePath);

            Console.WriteLine($"\nImpact Analysis for: {filePath}");
            Console.WriteLine(new string('=', 60));
            Console.WriteLine($"Risk Level: {analysis.RiskLevel}");

<<<<<<< Updated upstream
            if (analysis.ReverseDependencies.Any())
            {
                Console.WriteLine("\nDependent code paths:");
                foreach (var dep in analysis.ReverseDependencies.Take(10))
                    Console.WriteLine($"  - {dep.FilePath} ({dep.Relationship})");

                if (analysis.ReverseDependencies.Count > 10)
                    Console.WriteLine($"  ... and {analysis.ReverseDependencies.Count - 10} more");
            }

            var outputFile = $"impact-analysis-{Path.GetFileNameWithoutExtension(filePath)}.json";
            File.WriteAllText(outputFile, JsonConvert.SerializeObject(analysis, Formatting.Indented));
            Console.WriteLine($"\n✔ Analysis saved to: {outputFile}");
        }

=======
            // ----------------------------
            // Print reverse dependencies
            // ----------------------------
            if (analysis.ReverseDependencies.Any())
            {
                Console.WriteLine("\nDependent code paths (files that use this code):");

                foreach (var dep in analysis.ReverseDependencies.Take(10))
                {
                    var lines = dep.LineNumbers?.Distinct().OrderBy(n => n).Take(12).ToList() ?? new List<int>();

                    string lineInfo = lines.Count > 0
                        ? "lines " + string.Join(", ", lines)
                        : "line(s) unknown";

                    Console.WriteLine($"  - {dep.FilePath} [{lineInfo}] ({dep.Relationship})");
                }
            }

            // ----------------------------
            // PRINT EXACT CHANGED LINES
            // ----------------------------
            Console.WriteLine("\nChanged Line Blocks:");
            foreach (var block in analysis.CodeChanges)
            {
                Console.WriteLine($"  • {block.FilePath}: {block.StartLine} → {block.EndLine}   ({block.Summary})");
            }

            // ----------------------------------------
            // PRINT EXACT LINE-TO-LINE IMPACT MAPPING
            // ----------------------------------------
            Console.WriteLine("\nLine-Level Impact Mapping:");

            if (analysis.LineImpacts.Count == 0)
            {
                Console.WriteLine("  (No line-level impacts computed)");
            }
            else
            {
                foreach (var li in analysis.LineImpacts)
                {
                    Console.WriteLine($"\nChanged line {li.ChangedLine}:");

                    foreach (var imp in li.Impacts)
                    {
                        Console.WriteLine(
                            $"   → {imp.FilePath} @ line {imp.LineNumber} ({imp.Relationship})"
                        );
                    }
                }
            }

            // ----------------------------
            // Save JSON output
            // ----------------------------
            var outputFile = $"impact-analysis-{Path.GetFileNameWithoutExtension(filePath)}.json";
            File.WriteAllText(outputFile,
                JsonConvert.SerializeObject(analysis, Formatting.Indented));

            Console.WriteLine($"\n✔ Detailed analysis saved to: {outputFile}");
        }

        // ---------------------------------------
        // HELPER COMMANDS
        // ---------------------------------------

>>>>>>> Stashed changes
        private static void LinkFileToRequirement(string[] args)
        {
            if (args.Length < 3)
            {
                Console.WriteLine("Usage: RequirementValidator link <requirement-id> <file-path> [--test]");
                return;
            }

            var tracker = new RequirementTracker();
            tracker.LinkFileToRequirement(args[1], args[2], args.Contains("--test"));

            Console.WriteLine("✔ File linked to requirement successfully");
        }

        private static void PrintResult(string requirementId, ValidationResult result)
        {
            Console.WriteLine($"\nRequirement: {requirementId}");
            Console.WriteLine(new string('-', 50));

<<<<<<< Updated upstream
            if (result.IsValid)
                Console.WriteLine("✔ VALID");
            else
                Console.WriteLine("❌ INVALID");
=======
            Console.WriteLine(result.IsValid ? "✔ VALID" : "❌ INVALID");
>>>>>>> Stashed changes

            if (result.Errors.Any())
            {
                Console.WriteLine("\nErrors:");
                foreach (var error in result.Errors)
                    Console.WriteLine($"  - [{error.Code}] {error.Message}");
            }
        }

        private static void ShowStatus()
        {
            var tracker = new RequirementTracker();
            var requirements = tracker.GetAllRequirements();

            Console.WriteLine($"\nRequirement Status Summary:");
            Console.WriteLine(new string('=', 60));
            Console.WriteLine($"Total: {requirements.Count}");

            foreach (var group in requirements.GroupBy(r => r.Status))
                Console.WriteLine($"  {group.Key}: {group.Count()}");
        }

        private static void ShowHelp()
        {
            Console.WriteLine("RequirementValidator - Automated Requirement Validation System");
            Console.WriteLine();
            Console.WriteLine("Usage: RequirementValidator <command> [arguments]");
            Console.WriteLine();
            Console.WriteLine("Commands:");
            Console.WriteLine("  create <title> <description> [ac1] [ac2]...");
            Console.WriteLine("  validate <requirement-id> [solution.sln]");
            Console.WriteLine("  validate-all [solution.sln]");
            Console.WriteLine("  validate-changes <file1> [file2] [file3]... [solution.sln]");
            Console.WriteLine("  analyze-impact <file-path> [solution.sln]");
            Console.WriteLine("  link <requirement-id> <file-path> [--test]");
            Console.WriteLine("  status");
        }
    }
}
