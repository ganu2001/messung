using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RequirementValidator.Models;

namespace RequirementValidator.Services
{
    public class ImpactAnalyzerService
    {
        private readonly DependencyAnalyzer _dependencyAnalyzer;
        private readonly CodeChangeAnalyzer _codeChangeAnalyzer;
        private readonly string _solutionPath;

        public ImpactAnalyzerService(string solutionPath)
        {
            _solutionPath = Path.GetFullPath(solutionPath);
            _dependencyAnalyzer = new DependencyAnalyzer(_solutionPath);
            _codeChangeAnalyzer = new CodeChangeAnalyzer(_solutionPath);
        }

        public ImpactAnalysis AnalyzeImpact(string changedFile)
        {
            var analysis = new ImpactAnalysis
            {
                ModifiedFiles = new List<string> { changedFile },
                AnalysisDate = DateTime.Now
            };

            // 1?? Detect exact changed lines via git diff
            var codeChanges = _codeChangeAnalyzer.AnalyzeChangesRelativeToHead(changedFile);

            // If no diff found, fallback to treating entire file as changed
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

            // 2?? Find ALL reverse dependencies using Roslyn symbol analysis
            var reverseDeps = _dependencyAnalyzer.GetReverseDependencies(changedFile);
            analysis.ReverseDependencies.AddRange(reverseDeps);

            // 3?? Map each changed line to impacted locations in dependent files
            MapChangedLinesToImpacts(analysis, reverseDeps);

            // 4?? Compute overall risk level
            analysis.RiskLevel = CalculateRisk(reverseDeps.Count);

            return analysis;
        }

        // ----------------------------------------------------
        //  Map changed lines ? affected files and line numbers
        // ----------------------------------------------------
        private void MapChangedLinesToImpacts(
            ImpactAnalysis analysis, List<FileDependency> reverseDeps)
        {
            foreach (var block in analysis.CodeChanges)
            {
                for (int changedLine = block.StartLine; changedLine <= block.EndLine; changedLine++)
                {
                    var lineImpact = new LineImpact { ChangedLine = changedLine };

                    foreach (var dep in reverseDeps)
                    {
                        foreach (int impactedLine in dep.LineNumbers)
                        {
                            lineImpact.Impacts.Add(new ImpactedLocation
                            {
                                FilePath = dep.FilePath,
                                LineNumber = impactedLine,
                                Relationship = dep.Relationship
                            });
                        }
                    }

                    analysis.LineImpacts.Add(lineImpact);
                }
            }
        }

        // ----------------------------------------------------
        //               Risk Calculation
        // ----------------------------------------------------
        private RiskLevel CalculateRisk(int dependencyCount)
        {
            if (dependencyCount >= 10) return RiskLevel.High;
            if (dependencyCount >= 3) return RiskLevel.Medium;
            return RiskLevel.Low;
        }
    }
}
