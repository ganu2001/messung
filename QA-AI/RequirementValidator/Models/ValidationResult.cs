using System;
using System.Collections.Generic;

namespace RequirementValidator.Models
{
    /// <summary>
    /// Result of requirement validation
    /// </summary>
    public class ValidationResult
    {
        /// <summary>
        /// Whether validation passed
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Requirement being validated
        /// </summary>
        public string RequirementId { get; set; }

        /// <summary>
        /// Validation errors
        /// </summary>
        public List<ValidationError> Errors { get; set; }

        /// <summary>
        /// Validation warnings
        /// </summary>
        public List<ValidationWarning> Warnings { get; set; }

        /// <summary>
        /// Test coverage percentage
        /// </summary>
        public double TestCoverage { get; set; }

        /// <summary>
        /// Whether impact analysis was done
        /// </summary>
        public bool ImpactAnalysisDone { get; set; }

        /// <summary>
        /// Number of acceptance criteria met
        /// </summary>
        public int AcceptanceCriteriaMet { get; set; }

        /// <summary>
        /// Total number of acceptance criteria
        /// </summary>
        public int TotalAcceptanceCriteria { get; set; }

        public ValidationResult()
        {
            Errors = new List<ValidationError>();
            Warnings = new List<ValidationWarning>();
        }
    }

    /// <summary>
    /// Represents a validation error
    /// </summary>
    public class ValidationError
    {
        /// <summary>
        /// Error code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Error message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// File where error was found (if applicable)
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// Line number (if applicable)
        /// </summary>
        public int? LineNumber { get; set; }
    }

    /// <summary>
    /// Represents a validation warning
    /// </summary>
    public class ValidationWarning
    {
        /// <summary>
        /// Warning code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Warning message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// File where warning was found (if applicable)
        /// </summary>
        public string FilePath { get; set; }
    }
}

