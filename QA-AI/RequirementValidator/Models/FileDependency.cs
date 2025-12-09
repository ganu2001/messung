<<<<<<< Updated upstream
﻿using System;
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
=======
﻿using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace RequirementValidator.Models
{
    /// <summary>
    /// Represents that one file depends on another file.
    /// </summary>
    public class FileDependency
    {
        /// <summary>
        /// Path of the dependent file (usually relative to the solution directory).
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// High-level description, e.g. "Calls method X, Uses type Y".
        /// </summary>
        public string Relationship { get; set; }

        /// <summary>
        /// Line numbers in the dependent file where the relationship occurs.
        /// (1-based line numbers.)
        /// </summary>
        public List<int> LineNumbers { get; set; } = new();

        /// <summary>
        /// Detailed call-site information: exact method + line number.
        /// </summary>
        public List<CallSite> CallSites { get; set; } = new();
>>>>>>> Stashed changes
    }
}
