using System.Collections.Generic;

namespace RequirementValidator.Models
{
    public class MethodImpact
    {
        public string MethodName { get; set; } = "";
        public List<CallSite> CallSites { get; set; } = new();

        public int Count => CallSites.Count;
    }
}
