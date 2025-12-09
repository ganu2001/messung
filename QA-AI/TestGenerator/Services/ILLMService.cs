using System.Threading.Tasks;

namespace TestGenerator.Services
{
    public interface ILLMService
    {
        /// <summary>
        /// Given a prompt, returns the generated text. Options can include model name, temperature, etc.
        /// </summary>
        Task<string> GenerateAsync(string prompt, int maxTokens = 2000);
    }
}
