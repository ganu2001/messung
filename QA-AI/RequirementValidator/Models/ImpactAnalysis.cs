<<<<<<< Updated upstream
//using System;
//using System.Collections.Generic;

//namespace RequirementValidator.Models
//{
//    /// <summary>
//    /// Impact analysis for a code change
//    /// </summary>
//    public class ImpactAnalysis
//    {
//        /// <summary>
//        /// Requirement ID this analysis is for
//        /// </summary>
//        public string RequirementId { get; set; }

//        /// <summary>
//        /// Files that will be modified
//        /// </summary>
//        public List<string> ModifiedFiles { get; set; }

//        /// <summary>
//        /// Files that will be created
//        /// </summary>
//        public List<string> NewFiles { get; set; }

//        /// <summary>
//        /// Files that will be deleted
//        /// </summary>
//        public List<string> DeletedFiles { get; set; }

//        /// <summary>
//        /// Components that depend on the changed code
//        /// </summary>
//        public List<Dependency> ReverseDependencies { get; set; }

//        /// <summary>
//        /// Components that the changed code depends on
//        /// </summary>
//        public List<Dependency> DirectDependencies { get; set; }

//        /// <summary>
//        /// Features that might be affected (regression risk)
//        /// </summary>
//        public List<string> AffectedFeatures { get; set; }

//        /// <summary>
//        /// Integration points that might be affected
//        /// </summary>
//        public List<string> AffectedIntegrations { get; set; }

//        /// <summary>
//        /// Risk level (Low, Medium, High)
//        /// </summary>
//        public RiskLevel RiskLevel { get; set; }

//        /// <summary>
//        /// Date analysis was performed
//        /// </summary>
//        public DateTime AnalysisDate { get; set; }

//        /// <summary>
//        /// Whether regression tests were planned
//        /// </summary>
//        public bool RegressionTestsPlanned { get; set; }

//        public ImpactAnalysis()
//        {
//            ModifiedFiles = new List<string>();
//            NewFiles = new List<string>();
//            DeletedFiles = new List<string>();
//            ReverseDependencies = new List<Dependency>();
//            DirectDependencies = new List<Dependency>();
//            AffectedFeatures = new List<string>();
//            AffectedIntegrations = new List<string>();
//            AnalysisDate = DateTime.Now;
//            RiskLevel = RiskLevel.Low;
//        }
//    }

//    /// <summary>
//    /// Represents a dependency relationship
//    /// </summary>
//    public class Dependency
//    {
//        /// <summary>
//        /// Component/class name
//        /// </summary>
//        public string ComponentName { get; set; }

//        /// <summary>
//        /// File path
//        /// </summary>
//        public string FilePath { get; set; }

//        /// <summary>
//        /// How it's used/related
//        /// </summary>
//        public string Relationship { get; set; }

//        /// <summary>
//        /// Risk level of this dependency
//        /// </summary>
//        public RiskLevel RiskLevel { get; set; }
//    }

//    /// <summary>
//    /// Risk level
//    /// </summary>
//    public enum RiskLevel
//    {
//        Low,
//        Medium,
//        High
//    }
//}

=======
>>>>>>> Stashed changes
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
<<<<<<< Updated upstream
    }

    //public class FileDependency
    //{
    //    public string FilePath { get; set; }
    //    public string Relationship { get; set; }
    //}
=======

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
>>>>>>> Stashed changes

    public enum RiskLevel
    {
        Low,
        Medium,
        High
    }
}
