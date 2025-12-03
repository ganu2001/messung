using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequirementValidator.Models
{
    public class FileDependency
    {
        public string FilePath { get; set; }
        public string Relationship { get; set; }
    }
}
