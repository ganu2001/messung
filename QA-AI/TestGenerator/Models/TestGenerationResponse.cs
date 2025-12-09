namespace TestGenerator.Models
{
    public class TestGenerationResponse
    {
        // Raw text returned by LLM (C# source)
        public string GeneratedCode { get; set; }

        // Whether the generated code passed basic validation (syntax)
        public bool IsValid { get; set; }

        // If invalid, compiler/diagnostic messages
        public string ValidationMessage { get; set; }

        public string FileName { get; set; }
    }
}
