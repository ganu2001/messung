using System;
using System.Collections.Generic;

namespace RequirementValidator.Models
{
    public class ImpactAnalysis
    {
        public string RequirementId { get; set; }
        public List<string> ModifiedFiles { get; set; } = new();
        public List<string> NewFiles { get; set; } = new();
        public List<string> DeletedFiles { get; set; } = new();
        public List<FileDependency> ReverseDependencies { get; set; } = new();
        public List<string> DirectDependencies { get; set; } = new();
        public List<string> AffectedFeatures { get; set; } = new();
        public List<string> AffectedIntegrations { get; set; } = new();
        public RiskLevel RiskLevel { get; set; }
        public DateTime AnalysisDate { get; set; }
        public bool RegressionTestsPlanned { get; set; }

        /// <summary>
        /// Changed blocks detected using git diff.
        /// Example: StartLine: 120, EndLine: 138.
        /// </summary>
        public List<CodeChange> CodeChanges { get; set; } = new();

        /// <summary>
        /// Exact mapping: which changed line impacts which line in other files.
        /// </summary>
        public List<LineImpact> LineImpacts { get; set; } = new();
    }

    public class CodeChange
    {
        public string FilePath { get; set; }
        public int StartLine { get; set; }
        public int EndLine { get; set; }
        public string Kind { get; set; }
        public string Summary { get; set; }
    }

    public class LineImpact
    {
        public int ChangedLine { get; set; }
        public List<ImpactedLocation> Impacts { get; set; } = new();
    }

    public class ImpactedLocation
    {
        public string FilePath { get; set; }
        public int LineNumber { get; set; }
        public string Relationship { get; set; }
    }

    public enum RiskLevel
    {
        Low,
        Medium,
        High
    }
}
