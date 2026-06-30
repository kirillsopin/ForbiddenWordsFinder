using System.Collections.Concurrent;

namespace ForbiddenWordsFinder.Models
{
    public class SearchStatistics
    {
        public int TotalFiles { get; set; }

        public int ProcessedFiles { get; set; }

        public int FoundFiles { get; set; }

        public ConcurrentDictionary<string, int> WordStatistics { get; set; }
            = new ConcurrentDictionary<string, int>();
    }
}