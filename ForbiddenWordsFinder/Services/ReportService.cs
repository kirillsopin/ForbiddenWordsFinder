using ForbiddenWordsFinder.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ForbiddenWordsFinder.Services
{
    public class ReportService
    {
        public void GenerateReport(
            string folder,
            List<SearchResult> results,
            SearchStatistics statistics)
        {
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("========== REPORT ==========");
            sb.AppendLine();

            foreach (var item in results)
            {
                sb.AppendLine($"Файл: {item.FileName}");
                sb.AppendLine($"Шлях: {item.FilePath}");
                sb.AppendLine($"Розмір: {item.FileSize} байт");
                sb.AppendLine($"Замін: {item.ReplacementsCount}");
                sb.AppendLine("----------------------------");
            }

            sb.AppendLine();
            sb.AppendLine("TOP-10 заборонених слів");

            foreach (var word in statistics.WordStatistics
                         .OrderByDescending(x => x.Value)
                         .Take(10))
            {
                sb.AppendLine($"{word.Key} - {word.Value}");
            }

            File.WriteAllText(Path.Combine(folder, "Report.txt"), sb.ToString());
        }
    }
}