using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using RequirementValidator.Models;

namespace RequirementValidator.Services
{
    /// <summary>
    /// Tracks requirements and their implementation status
    /// </summary>
    public class RequirementTracker
    {
        private readonly string _requirementsPath;
        private readonly string _requirementPrefix;

        public RequirementTracker(string requirementsPath = "docs/requirements", string requirementPrefix = "REQ-")
        {
            _requirementsPath = requirementsPath;
            _requirementPrefix = requirementPrefix;

            // Ensure directory exists
            if (!Directory.Exists(_requirementsPath))
            {
                Directory.CreateDirectory(_requirementsPath);
            }
        }

        /// <summary>
        /// Creates a new requirement
        /// </summary>
        public Requirement CreateRequirement(string title, string description, List<string> acceptanceCriteria = null)
        {
            var requirement = new Requirement
            {
                Id = GenerateRequirementId(),
                Title = title,
                Description = description,
                Status = RequirementStatus.New
            };

            if (acceptanceCriteria != null)
            {
                int index = 1;
                foreach (var criterion in acceptanceCriteria)
                {
                    requirement.AcceptanceCriteria.Add(new AcceptanceCriterion
                    {
                        Id = $"{requirement.Id}-AC{index++}",
                        Description = criterion,
                        IsMet = false
                    });
                }
            }

            SaveRequirement(requirement);
            return requirement;
        }

        /// <summary>
        /// Loads a requirement by ID
        /// </summary>
        public Requirement LoadRequirement(string requirementId)
        {
            var filePath = GetRequirementFilePath(requirementId);
            if (!File.Exists(filePath))
            {
                return null;
            }

            var json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<Requirement>(json);
        }

        /// <summary>
        /// Saves a requirement
        /// </summary>
        public void SaveRequirement(Requirement requirement)
        {
            var filePath = GetRequirementFilePath(requirement.Id);
            var json = JsonConvert.SerializeObject(requirement, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        /// <summary>
        /// Gets all requirements
        /// </summary>
        public List<Requirement> GetAllRequirements()
        {
            var requirements = new List<Requirement>();

            if (!Directory.Exists(_requirementsPath))
            {
                return requirements;
            }

            var files = Directory.GetFiles(_requirementsPath, "*.json");
            foreach (var file in files)
            {
                try
                {
                    var json = File.ReadAllText(file);
                    var requirement = JsonConvert.DeserializeObject<Requirement>(json);
                    if (requirement != null)
                    {
                        requirements.Add(requirement);
                    }
                }
                catch
                {
                    // Skip invalid files
                }
            }

            return requirements;
        }

        /// <summary>
        /// Links a file to a requirement
        /// </summary>
        public void LinkFileToRequirement(string requirementId, string filePath, bool isTestFile = false)
        {
            var requirement = LoadRequirement(requirementId);
            if (requirement == null)
            {
                throw new InvalidOperationException($"Requirement {requirementId} not found");
            }

            var normalizedPath = NormalizePath(filePath);

            if (isTestFile)
            {
                if (!requirement.TestFiles.Contains(normalizedPath))
                {
                    requirement.TestFiles.Add(normalizedPath);
                }
            }
            else
            {
                if (!requirement.ImplementationFiles.Contains(normalizedPath))
                {
                    requirement.ImplementationFiles.Add(normalizedPath);
                }
            }

            SaveRequirement(requirement);
        }

        /// <summary>
        /// Finds requirement ID in code comments
        /// </summary>
        public string FindRequirementIdInCode(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return null;
            }

            var content = File.ReadAllText(filePath);
            var pattern = $@"{_requirementPrefix}\d+";
            var match = System.Text.RegularExpressions.Regex.Match(content, pattern);
            
            return match.Success ? match.Value : null;
        }

        /// <summary>
        /// Gets requirement for a file
        /// </summary>
        public Requirement GetRequirementForFile(string filePath)
        {
            // First, try to find requirement ID in code
            var requirementId = FindRequirementIdInCode(filePath);
            if (!string.IsNullOrEmpty(requirementId))
            {
                return LoadRequirement(requirementId);
            }

            // Otherwise, search all requirements for this file
            var allRequirements = GetAllRequirements();
            var normalizedPath = NormalizePath(filePath);

            return allRequirements.FirstOrDefault(r => 
                r.ImplementationFiles.Contains(normalizedPath) || 
                r.TestFiles.Contains(normalizedPath));
        }

        private string GenerateRequirementId()
        {
            var allRequirements = GetAllRequirements();
            var maxNumber = 0;

            foreach (var req in allRequirements)
            {
                if (req.Id.StartsWith(_requirementPrefix))
                {
                    var numberPart = req.Id.Substring(_requirementPrefix.Length);
                    if (int.TryParse(numberPart, out int number))
                    {
                        maxNumber = Math.Max(maxNumber, number);
                    }
                }
            }

            return $"{_requirementPrefix}{maxNumber + 1:D3}";
        }

        private string GetRequirementFilePath(string requirementId)
        {
            return Path.Combine(_requirementsPath, $"{requirementId}.json");
        }

        private string NormalizePath(string path)
        {
            return path.Replace('\\', '/').TrimStart('/');
        }
    }
}

