using CodeAnalyzer.Models;
using System.Collections.Generic;

namespace TestGenerator.Models
{
    /// <summary>
    /// Request model used by the TestGenerator pipeline
    /// </summary>
    public class TestGenerationRequest
    {
        // CodeContext produced by CodeAnalyzer (serialized or object)
        public CodeContext CodeContext { get; set; }

        // Information about the change (optional) - commit, change type, etc.
        public string ChangeType { get; set; }
        public string CommitHash { get; set; }

        // Target test framework (xunit / nunit)
        public string TestFramework { get; set; } = "xunit";

        // Target test project namespace / output path
        public string TestNamespace { get; set; } = "XMPS2000.UnitTests";
        public string OutputDirectory { get; set; } = "GeneratedTests";

        // Options to instruct LLM (e.g., max scenarios)
        public int MaxScenarios { get; set; } = 5;
    }
}
