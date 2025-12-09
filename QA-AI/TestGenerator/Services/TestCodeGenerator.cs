//using System;
//using System.IO;
//using System.Threading.Tasks;
//using TestGenerator.Models;

//namespace TestGenerator.Services
//{
//    /// <summary>
//    /// Coordinates building prompts, calling LLM and writing generated tests to disk.
//    /// </summary>
//    public class TestCodeGenerator
//    {
//        private readonly ILLMService _llm;
//        private readonly PromptBuilder _promptBuilder;
//        private readonly CodeValidator _validator;

//        public TestCodeGenerator(ILLMService llm, PromptBuilder promptBuilder, CodeValidator validator)
//        {
//            _llm = llm;
//            _promptBuilder = promptBuilder;
//            _validator = validator;
//        }

//        public async Task<TestGenerationResponse> GenerateUnitTestsAsync(TestGenerationRequest request)
//        {
//            var prompt = _promptBuilder.BuildUnitTestPrompt(request);
//            var raw = await _llm.GenerateAsync(prompt);

//            var fileName = $"{request.CodeContext.Classes[0].Name}Tests.cs";
//            var result = new TestGenerationResponse
//            {
//                GeneratedCode = raw,
//                FileName = fileName
//            };

//            // Validate syntax
//            var (isValid, message) = _validator.ValidateCSharpCode(raw);
//            result.IsValid = isValid;
//            result.ValidationMessage = message;

//            // If valid, write to disk
//            if (isValid)
//            {
//                Directory.CreateDirectory(request.OutputDirectory);
//                var filePath = Path.Combine(request.OutputDirectory, fileName);
//                await File.WriteAllTextAsync(filePath, raw);
//            }

//            return result;
//        }
//    }
//}



using System;
using System.IO;
using System.Threading.Tasks;
using TestGenerator.Models;

namespace TestGenerator.Services
{
    /// <summary>
    /// Coordinates building prompts, calling LLM and writing generated tests to disk.
    /// </summary>
    public class TestCodeGenerator
    {
        private readonly ILLMService _llm;
        private readonly PromptBuilder _promptBuilder;
        private readonly CodeValidator _validator;

        public TestCodeGenerator(ILLMService llm, PromptBuilder promptBuilder, CodeValidator validator)
        {
            _llm = llm;
            _promptBuilder = promptBuilder;
            _validator = validator;
        }

        public async Task<TestGenerationResponse> GenerateUnitTestsAsync(TestGenerationRequest request)
        {
            var prompt = _promptBuilder.BuildUnitTestPrompt(request);
            var raw = await _llm.GenerateAsync(prompt);

            var fileName = $"{request.CodeContext.Classes[0].Name}Tests.cs";
            var result = new TestGenerationResponse
            {
                GeneratedCode = raw,
                FileName = fileName
            };

            // Validate syntax
            var (isValid, message) = _validator.ValidateCSharpCode(raw);
            result.IsValid = isValid;
            result.ValidationMessage = message;

            // If valid, write to disk
            if (isValid)
            {
                Directory.CreateDirectory(request.OutputDirectory);
                var filePath = Path.Combine(request.OutputDirectory, fileName);

                // .NET Framework doesn't support File.WriteAllTextAsync, so we use StreamWriter instead
                using (var writer = new StreamWriter(filePath, false))
                {
                    await writer.WriteAsync(raw);
                }
            }

            return result;
        }
    }
}
