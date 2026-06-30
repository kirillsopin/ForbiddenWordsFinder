namespace ForbiddenWordsFinder.Models
{
    public class ReportItem
    {
        public string FilePath { get; set; }

        public long FileSize { get; set; }

        public int ReplacementsCount { get; set; }
    }
}