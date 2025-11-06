using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaipaCodeAnalyzer.Domain.Entities
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string LeaderName { get; set; } = "";
        public string? LeaderImageUrl { get; set; }
        public int CodeScore { get; set; }
        public List<Issue> Issues { get; set; } = new();
    }
}
