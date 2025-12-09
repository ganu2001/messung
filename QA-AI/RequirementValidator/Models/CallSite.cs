namespace RequirementValidator.Models
{
    public class CallSite
    {
        public string FilePath { get; set; } = "";
        public string CallerMethod { get; set; } = "";
        public int LineNumber { get; set; }
        public string? TargetMethod { get; set; }
    }
}
