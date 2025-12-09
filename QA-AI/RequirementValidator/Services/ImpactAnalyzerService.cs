//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text.RegularExpressions;
//using CodeAnalyzer.Models;
//using CodeAnalyzer.Services;
//using RequirementValidator.Models;

//namespace RequirementValidator.Services
//{
//    /// <summary>
//    /// Analyzes impact of code changes
//    /// </summary>
//    public class ImpactAnalyzerService
//    {
//        private readonly RoslynCodeAnalyzer _codeAnalyzer;
//        private readonly string _solutionPath;

//        public ImpactAnalyzerService(string solutionPath)
//        {
//            _codeAnalyzer = new RoslynCodeAnalyzer();
//            _solutionPath = solutionPath;
//        }

//        /// <summary>
//        /// Analyzes impact of changes to a file
//        /// </summary>
//        public ImpactAnalysis AnalyzeImpact(string filePath, List<string> changedFiles = null)
//        {
//            var analysis = new ImpactAnalysis
//            {
//                ModifiedFiles = changedFiles ?? new List<string> { filePath }
//            };

//            if (!File.Exists(filePath))
//            {
//                return analysis;
//            }

//            // Analyze the file
//            var codeContext = _codeAnalyzer.AnalyzeFile(filePath);

//            // Find reverse dependencies (what uses this code)
//            analysis.ReverseDependencies = FindReverseDependencies(codeContext, filePath);

//            // Find direct dependencies (what this code uses)
//            analysis.DirectDependencies = FindDirectDependencies(codeContext);

//            // Assess risk
//            analysis.RiskLevel = AssessRisk(analysis);

//            // Identify affected features
//            analysis.AffectedFeatures = IdentifyAffectedFeatures(analysis);

//            return analysis;
//        }

//        /// <summary>
//        /// Finds components that use the code in the given file
//        /// </summary>
//        private List<Dependency> FindReverseDependencies(CodeContext codeContext, string filePath)
//        {
//            var dependencies = new List<Dependency>();
//            var solutionDir = Path.GetDirectoryName(_solutionPath);

//            if (solutionDir == null)
//            {
//                return dependencies;
//            }

//            // For each class in the file, find where it's used
//            foreach (var classInfo in codeContext.Classes)
//            {
//                var className = classInfo.Name;
//                var usages = FindUsages(className, solutionDir, filePath);

//                foreach (var usage in usages)
//                {
//                    dependencies.Add(new Dependency
//                    {
//                        ComponentName = className,
//                        FilePath = usage,
//                        Relationship = "Uses class",
//                        RiskLevel = RiskLevel.Medium
//                    });
//                }

//                // Also check for public methods
//                foreach (var method in classInfo.Methods.Where(m => m.IsPublic))
//                {
//                    var methodUsages = FindMethodUsages(className, method.Name, solutionDir, filePath);
//                    foreach (var usage in methodUsages)
//                    {
//                        dependencies.Add(new Dependency
//                        {
//                            ComponentName = $"{className}.{method.Name}",
//                            FilePath = usage,
//                            Relationship = "Calls method",
//                            RiskLevel = RiskLevel.High
//                        });
//                    }
//                }
//            }

//            return dependencies.Distinct().ToList();
//        }

//        /// <summary>
//        /// Finds direct dependencies (what the code uses)
//        /// </summary>
//        private List<Dependency> FindDirectDependencies(CodeContext codeContext)
//        {
//            var dependencies = new List<Dependency>();

//            foreach (var classInfo in codeContext.Classes)
//            {
//                foreach (var dep in classInfo.Dependencies)
//                {
//                    dependencies.Add(new Dependency
//                    {
//                        ComponentName = dep,
//                        Relationship = "Depends on",
//                        RiskLevel = RiskLevel.Low
//                    });
//                }
//            }

//            return dependencies.Distinct().ToList();
//        }

//        /// <summary>
//        /// Finds files that use a class name
//        /// </summary>
//        private List<string> FindUsages(string className, string solutionDir, string excludeFile)
//        {
//            var usages = new List<string>();
//            var excludeFileName = Path.GetFileName(excludeFile);

//            var csFiles = Directory.GetFiles(solutionDir, "*.cs", SearchOption.AllDirectories)
//                .Where(f => !f.Contains("\\bin\\") && !f.Contains("\\obj\\") && 
//                           Path.GetFileName(f) != excludeFileName);

//            foreach (var file in csFiles)
//            {
//                try
//                {
//                    var content = File.ReadAllText(file);
//                    // Simple pattern matching - could be enhanced with Roslyn
//                    if (content.Contains(className) && !content.Contains($"class {className}"))
//                    {
//                        var relativePath = Path.GetRelativePath(solutionDir, file);
//                        usages.Add(relativePath);
//                    }
//                }
//                catch
//                {
//                    // Skip files that can't be read
//                }
//            }

//            return usages;
//        }

//        /// <summary>
//        /// Finds files that call a specific method
//        /// </summary>
//        private List<string> FindMethodUsages(string className, string methodName, string solutionDir, string excludeFile)
//        {
//            var usages = new List<string>();
//            var excludeFileName = Path.GetFileName(excludeFile);

//            var csFiles = Directory.GetFiles(solutionDir, "*.cs", SearchOption.AllDirectories)
//                .Where(f => !f.Contains("\\bin\\") && !f.Contains("\\obj\\") && 
//                           Path.GetFileName(f) != excludeFileName);

//            var pattern = $@"\b{Regex.Escape(methodName)}\s*\(";

//            foreach (var file in csFiles)
//            {
//                try
//                {
//                    var content = File.ReadAllText(file);
//                    if (Regex.IsMatch(content, pattern))
//                    {
//                        var relativePath = Path.GetRelativePath(solutionDir, file);
//                        usages.Add(relativePath);
//                    }
//                }
//                catch
//                {
//                    // Skip files that can't be read
//                }
//            }

//            return usages;
//        }

//        /// <summary>
//        /// Assesses risk level based on impact analysis
//        /// </summary>
//        private RiskLevel AssessRisk(ImpactAnalysis analysis)
//        {
//            var riskScore = 0;

//            // High risk if many reverse dependencies
//            if (analysis.ReverseDependencies.Count > 5)
//            {
//                riskScore += 2;
//            }
//            else if (analysis.ReverseDependencies.Count > 0)
//            {
//                riskScore += 1;
//            }

//            // High risk if public methods are affected
//            var publicMethodDeps = analysis.ReverseDependencies.Count(d => d.Relationship.Contains("method"));
//            if (publicMethodDeps > 0)
//            {
//                riskScore += 2;
//            }

//            // High risk if many files affected
//            if (analysis.ModifiedFiles.Count > 10)
//            {
//                riskScore += 1;
//            }

//            if (riskScore >= 4)
//            {
//                return RiskLevel.High;
//            }
//            else if (riskScore >= 2)
//            {
//                return RiskLevel.Medium;
//            }

//            return RiskLevel.Low;
//        }

//        /// <summary>
//        /// Identifies features that might be affected
//        /// </summary>
//        private List<string> IdentifyAffectedFeatures(ImpactAnalysis analysis)
//        {
//            var features = new List<string>();

//            // This is a simplified version - could be enhanced with feature mapping
//            foreach (var dep in analysis.ReverseDependencies)
//            {
//                var fileName = Path.GetFileName(dep.FilePath);
//                if (!features.Contains(fileName))
//                {
//                    features.Add(fileName);
//                }
//            }

//            return features;
//        }
//    }
//}


using System;
using System.Collections.Generic;
<<<<<<< Updated upstream
=======
using System.IO;
using System.Linq;
>>>>>>> Stashed changes
using RequirementValidator.Models;

namespace RequirementValidator.Services
{
    public class ImpactAnalyzerService
    {
        private readonly DependencyAnalyzer _dependencyAnalyzer;
<<<<<<< Updated upstream

        public ImpactAnalyzerService(string solutionPath)
        {
            _dependencyAnalyzer = new DependencyAnalyzer(solutionPath);
=======
        private readonly CodeChangeAnalyzer _codeChangeAnalyzer;
        private readonly string _solutionPath;

        public ImpactAnalyzerService(string solutionPath)
        {
            _solutionPath = Path.GetFullPath(solutionPath);
            _dependencyAnalyzer = new DependencyAnalyzer(_solutionPath);
            _codeChangeAnalyzer = new CodeChangeAnalyzer(_solutionPath);
>>>>>>> Stashed changes
        }

        public ImpactAnalysis AnalyzeImpact(string changedFile)
        {
            var analysis = new ImpactAnalysis
            {
                ModifiedFiles = new List<string> { changedFile },
                AnalysisDate = DateTime.Now
            };

<<<<<<< Updated upstream
            // 1. Reverse dependencies: who is using this file's symbols?
            var reverseDeps = _dependencyAnalyzer.GetReverseDependencies(changedFile);
            analysis.ReverseDependencies.AddRange(reverseDeps);

            // 2. Risk calculation based on how many components depend on this file
            analysis.RiskLevel = CalculateRisk(reverseDeps.Count);

            // 3. (Optional) Infer high-level features from file names & relationships
            analysis.AffectedFeatures.AddRange(InferFeaturesFromDependencies(reverseDeps, changedFile));
=======
            // 1 ? Detect exact changed lines using git diff
            var codeChanges = _codeChangeAnalyzer.AnalyzeChangesRelativeToHead(changedFile);

            // If no diff found, fallback to entire file
            if (codeChanges.Count == 0)
            {
                int totalLines = File.ReadAllLines(changedFile).Length;
                codeChanges.Add(new CodeChange
                {
                    FilePath = changedFile,
                    StartLine = 1,
                    EndLine = totalLines,
                    Kind = "Modified",
                    Summary = "Entire file considered changed (git diff returned nothing)"
                });
            }

            analysis.CodeChanges.AddRange(codeChanges);

            // 2 ? Find all dependent files using Roslyn deep analysis
            var reverseDeps = _dependencyAnalyzer.GetReverseDependencies(changedFile);
            analysis.ReverseDependencies.AddRange(reverseDeps);

            // 3 ? Map each changed line ? impacted files + impacted lines
            MapChangedLinesToImpacts(analysis, reverseDeps);

            // 4 ? Risk level
            analysis.RiskLevel = CalculateRisk(reverseDeps.Count);
>>>>>>> Stashed changes

            return analysis;
        }

<<<<<<< Updated upstream
        private RiskLevel CalculateRisk(int dependencyCount)
        {
            if (dependencyCount >= 8) return RiskLevel.High;
            if (dependencyCount >= 3) return RiskLevel.Medium;
            return RiskLevel.Low;
        }

        private IEnumerable<string> InferFeaturesFromDependencies(
            List<FileDependency> reverseDeps,
            string changedFile)
        {
            var features = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Very generic heuristics based on names (still dynamic, no hardcoded files)
            string fileLower = changedFile.ToLowerInvariant();
            if (fileLower.Contains("save")) features.Add("Save functionality");
            if (fileLower.Contains("grid")) features.Add("Grid / layout management");
            if (fileLower.Contains("setting")) features.Add("Settings management");
            if (fileLower.Contains("monitor")) features.Add("Monitoring / device status");

            foreach (var dep in reverseDeps)
            {
                var lower = dep.FilePath.ToLowerInvariant();

                if (lower.Contains("startup") || lower.Contains("main"))
                    features.Add("Application startup / main workflow");
                if (lower.Contains("project"))
                    features.Add("Project handling");
                if (lower.Contains("online") || lower.Contains("remote"))
                    features.Add("Online / remote operations");
            }

            return features;
=======
        private void MapChangedLinesToImpacts(
            ImpactAnalysis analysis, List<FileDependency> reverseDeps)
        {
            foreach (var block in analysis.CodeChanges)
            {
                for (int changedLine = block.StartLine; changedLine <= block.EndLine; changedLine++)
                {
                    var li = new LineImpact { ChangedLine = changedLine };

                    foreach (var dep in reverseDeps)
                    {
                        foreach (int impactLine in dep.LineNumbers)
                        {
                            li.Impacts.Add(new ImpactedLocation
                            {
                                FilePath = dep.FilePath,
                                LineNumber = impactLine,
                                Relationship = dep.Relationship
                            });
                        }
                    }

                    analysis.LineImpacts.Add(li);
                }
            }
        }

        private RiskLevel CalculateRisk(int count)
        {
            if (count >= 10) return RiskLevel.High;
            if (count >= 3) return RiskLevel.Medium;
            return RiskLevel.Low;
>>>>>>> Stashed changes
        }
    }
}



<<<<<<< Updated upstream
=======



>>>>>>> Stashed changes
