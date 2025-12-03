using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace RequirementValidator.Services
{
    /// <summary>
    /// Validates test coverage for code files
    /// </summary>
    public class TestCoverageValidator
    {
        /// <summary>
        /// Gets test coverage for implementation files
        /// </summary>
        public double GetCoverageForFiles(List<string> implementationFiles, List<string> testFiles, string solutionPath)
        {
            if (implementationFiles.Count == 0)
            {
                return 0.0;
            }

            if (testFiles.Count == 0)
            {
                return 0.0;
            }

            // This is a simplified coverage calculation
            // In a real implementation, you would use code coverage tools like:
            // - dotCover
            // - Visual Studio Code Coverage
            // - Coverlet
            // - OpenCover

            // For now, we'll do a simple check:
            // 1. Check if test files exist
            // 2. Check if test files test the implementation files
            // 3. Return estimated coverage

            var solutionDir = Path.GetDirectoryName(solutionPath);
            if (solutionDir == null)
            {
                return 0.0;
            }

            int testedMethods = 0;
            int totalMethods = 0;

            foreach (var implFile in implementationFiles)
            {
                var fullPath = Path.Combine(solutionDir, implFile);
                if (!File.Exists(fullPath))
                {
                    continue;
                }

                var methods = ExtractMethods(fullPath);
                totalMethods += methods.Count;

                // Check if methods are tested
                foreach (var method in methods)
                {
                    if (IsMethodTested(method, testFiles, solutionDir))
                    {
                        testedMethods++;
                    }
                }
            }

            if (totalMethods == 0)
            {
                return 0.0;
            }

            return (double)testedMethods / totalMethods * 100.0;
        }

        /// <summary>
        /// Extracts method names from a C# file
        /// </summary>
        private List<string> ExtractMethods(string filePath)
        {
            var methods = new List<string>();

            try
            {
                var content = File.ReadAllText(filePath);
                // Simple regex to find method declarations
                var pattern = @"(?:public|private|protected|internal)\s+(?:static\s+)?(?:async\s+)?\w+\s+(\w+)\s*\(";
                var matches = Regex.Matches(content, pattern);

                foreach (Match match in matches)
                {
                    if (match.Groups.Count > 1)
                    {
                        methods.Add(match.Groups[1].Value);
                    }
                }
            }
            catch
            {
                // Return empty list if file can't be read
            }

            return methods;
        }

        /// <summary>
        /// Checks if a method is tested
        /// </summary>
        private bool IsMethodTested(string methodName, List<string> testFiles, string solutionDir)
        {
            foreach (var testFile in testFiles)
            {
                var fullPath = Path.Combine(solutionDir, testFile);
                if (!File.Exists(fullPath))
                {
                    continue;
                }

                try
                {
                    var content = File.ReadAllText(fullPath);
                    // Check if test file contains the method name
                    // This is simplified - real implementation would be more sophisticated
                    if (content.Contains(methodName))
                    {
                        return true;
                    }
                }
                catch
                {
                    // Skip files that can't be read
                }
            }

            return false;
        }

        /// <summary>
        /// Validates that test files exist and are properly structured
        /// </summary>
        public bool ValidateTestFiles(List<string> testFiles, string solutionPath)
        {
            if (testFiles.Count == 0)
            {
                return false;
            }

            var solutionDir = Path.GetDirectoryName(solutionPath);
            if (solutionDir == null)
            {
                return false;
            }

            foreach (var testFile in testFiles)
            {
                var fullPath = Path.Combine(solutionDir, testFile);
                if (!File.Exists(fullPath))
                {
                    return false;
                }

                // Check if file contains test methods (simplified)
                var content = File.ReadAllText(fullPath);
                if (!content.Contains("[Fact]") && !content.Contains("[Test]") && !content.Contains("[TestMethod]"))
                {
                    return false;
                }
            }

            return true;
        }
    }
}

