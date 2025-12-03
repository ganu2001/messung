using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RequirementValidator.Models;

namespace RequirementValidator.Services
{
    /// <summary>
    /// Validates that requirements are properly implemented
    /// </summary>
    public class RequirementValidatorService
    {
        private readonly RequirementTracker _tracker;
        private readonly TestCoverageValidator _coverageValidator;
        private readonly ImpactAnalyzerService _impactAnalyzer;
        private readonly double _minTestCoverage;

        public RequirementValidatorService(
            RequirementTracker tracker,
            TestCoverageValidator coverageValidator,
            ImpactAnalyzerService impactAnalyzer,
            double minTestCoverage = 80.0)
        {
            _tracker = tracker;
            _coverageValidator = coverageValidator;
            _impactAnalyzer = impactAnalyzer;
            _minTestCoverage = minTestCoverage;
        }

        /// <summary>
        /// Validates a requirement implementation
        /// </summary>
        public ValidationResult ValidateRequirement(string requirementId, string solutionPath)
        {
            var result = new ValidationResult
            {
                RequirementId = requirementId
            };

            var requirement = _tracker.LoadRequirement(requirementId);
            if (requirement == null)
            {
                result.Errors.Add(new ValidationError
                {
                    Code = "REQ_NOT_FOUND",
                    Message = $"Requirement {requirementId} not found"
                });
                result.IsValid = false;
                return result;
            }

            // Check if requirement has implementation files
            if (requirement.ImplementationFiles.Count == 0)
            {
                result.Warnings.Add(new ValidationWarning
                {
                    Code = "NO_IMPLEMENTATION",
                    Message = "No implementation files linked to requirement"
                });
            }

            // Check if requirement has test files
            if (requirement.TestFiles.Count == 0)
            {
                result.Errors.Add(new ValidationError
                {
                    Code = "NO_TESTS",
                    Message = "No test files linked to requirement"
                });
                result.IsValid = false;
            }

            // Check acceptance criteria
            result.TotalAcceptanceCriteria = requirement.AcceptanceCriteria.Count;
            result.AcceptanceCriteriaMet = requirement.AcceptanceCriteria.Count(c => c.IsMet);

            if (result.AcceptanceCriteriaMet < result.TotalAcceptanceCriteria)
            {
                result.Warnings.Add(new ValidationWarning
                {
                    Code = "INCOMPLETE_AC",
                    Message = $"Only {result.AcceptanceCriteriaMet} of {result.TotalAcceptanceCriteria} acceptance criteria are met"
                });
            }

            // Check test coverage
            if (requirement.TestFiles.Count > 0)
            {
                result.TestCoverage = _coverageValidator.GetCoverageForFiles(
                    requirement.ImplementationFiles, 
                    requirement.TestFiles,
                    solutionPath);

                if (result.TestCoverage < _minTestCoverage)
                {
                    result.Errors.Add(new ValidationError
                    {
                        Code = "LOW_COVERAGE",
                        Message = $"Test coverage is {result.TestCoverage:F1}%, minimum required is {_minTestCoverage}%"
                    });
                    result.IsValid = false;
                }
            }

            // Check impact analysis
            result.ImpactAnalysisDone = requirement.ImpactAnalysisDone;
            if (!requirement.ImpactAnalysisDone)
            {
                result.Warnings.Add(new ValidationWarning
                {
                    Code = "NO_IMPACT_ANALYSIS",
                    Message = "Impact analysis has not been performed"
                });
            }

            // Overall validation
            result.IsValid = result.Errors.Count == 0;

            return result;
        }

        /// <summary>
        /// Validates all requirements in a solution
        /// </summary>
        public List<ValidationResult> ValidateAllRequirements(string solutionPath)
        {
            var results = new List<ValidationResult>();
            var requirements = _tracker.GetAllRequirements();

            foreach (var requirement in requirements)
            {
                if (requirement.Status == RequirementStatus.InProgress || 
                    requirement.Status == RequirementStatus.UnderReview)
                {
                    var result = ValidateRequirement(requirement.Id, solutionPath);
                    results.Add(result);
                }
            }

            return results;
        }

        /// <summary>
        /// Validates changed files against requirements
        /// </summary>
        public List<ValidationResult> ValidateChangedFiles(List<string> changedFiles, string solutionPath)
        {
            var results = new List<ValidationResult>();
            var validatedRequirements = new HashSet<string>();

            foreach (var file in changedFiles)
            {
                var requirement = _tracker.GetRequirementForFile(file);
                if (requirement != null && !validatedRequirements.Contains(requirement.Id))
                {
                    var result = ValidateRequirement(requirement.Id, solutionPath);
                    results.Add(result);
                    validatedRequirements.Add(requirement.Id);
                }
            }

            return results;
        }
    }
}

