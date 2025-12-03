using System;
using System.Collections.Generic;

namespace RequirementValidator.Models
{
    /// <summary>
    /// Represents a requirement that needs to be implemented
    /// </summary>
    public class Requirement
    {
        /// <summary>
        /// Unique requirement identifier (e.g., REQ-001)
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Requirement title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Detailed requirement description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// List of acceptance criteria
        /// </summary>
        public List<AcceptanceCriterion> AcceptanceCriteria { get; set; }

        /// <summary>
        /// Status of the requirement
        /// </summary>
        public RequirementStatus Status { get; set; }

        /// <summary>
        /// Developer assigned to this requirement
        /// </summary>
        public string AssignedTo { get; set; }

        /// <summary>
        /// Files that implement this requirement
        /// </summary>
        public List<string> ImplementationFiles { get; set; }

        /// <summary>
        /// Test files that verify this requirement
        /// </summary>
        public List<string> TestFiles { get; set; }

        /// <summary>
        /// Test coverage percentage for this requirement
        /// </summary>
        public double TestCoverage { get; set; }

        /// <summary>
        /// Whether impact analysis was performed
        /// </summary>
        public bool ImpactAnalysisDone { get; set; }

        /// <summary>
        /// Impact analysis result
        /// </summary>
        public ImpactAnalysis ImpactAnalysis { get; set; }

        /// <summary>
        /// Date requirement was created
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Date requirement was completed
        /// </summary>
        public DateTime? CompletedDate { get; set; }

        public Requirement()
        {
            AcceptanceCriteria = new List<AcceptanceCriterion>();
            ImplementationFiles = new List<string>();
            TestFiles = new List<string>();
            Status = RequirementStatus.New;
            CreatedDate = DateTime.Now;
        }
    }

    /// <summary>
    /// Represents an acceptance criterion for a requirement
    /// </summary>
    public class AcceptanceCriterion
    {
        /// <summary>
        /// Criterion identifier
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Criterion description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Whether this criterion is met
        /// </summary>
        public bool IsMet { get; set; }

        /// <summary>
        /// Test that verifies this criterion
        /// </summary>
        public string TestReference { get; set; }
    }

    /// <summary>
    /// Status of a requirement
    /// </summary>
    public enum RequirementStatus
    {
        New,
        InProgress,
        UnderReview,
        Completed,
        Rejected
    }
}

