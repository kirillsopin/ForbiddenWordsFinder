using System;

namespace ForbiddenWordsFinder.Models
{
    public class SearchResult
    {
        public string FileName { get; set; }

        public string FilePath { get; set; }

        public long FileSize { get; set; }

        public int ReplacementsCount { get; set; }
    }
}
