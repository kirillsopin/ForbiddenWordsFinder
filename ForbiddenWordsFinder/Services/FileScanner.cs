using ForbiddenWordsFinder.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ForbiddenWordsFinder.Services
{
    public class FileScanner
    {
        private readonly List<string> forbiddenWords;
        private readonly string outputFolder;

        private readonly CopyService copyService = new CopyService();

        private readonly CancellationToken token;

        private readonly ManualResetEventSlim pauseEvent;

        public SearchStatistics Statistics { get; } = new SearchStatistics();

        public ConcurrentBag<SearchResult> Results { get; }
            = new ConcurrentBag<SearchResult>();

        public event Action<int>? ProgressChanged;

        public event Action<string>? CurrentFileChanged;

        public FileScanner(
            List<string> forbiddenWords,
            string outputFolder,
            CancellationToken token,
            ManualResetEventSlim pauseEvent)
        {
            this.forbiddenWords = forbiddenWords;
            this.outputFolder = outputFolder;
            this.token = token;
            this.pauseEvent = pauseEvent;
        }

        public async Task StartScanAsync()
        {
            await Task.Run(() =>
            {
                List<string> files = GetAllFiles();

                Statistics.TotalFiles = files.Count;

                int processed = 0;

                Parallel.ForEach(files,
                    new ParallelOptions()
                    {
                        CancellationToken = token,
                        MaxDegreeOfParallelism = Environment.ProcessorCount
                    },
                    file =>
                    {
                        token.ThrowIfCancellationRequested();

                        pauseEvent.Wait();

                        CurrentFileChanged?.Invoke(file);

                        ProcessFile(file);

                        int value = Interlocked.Increment(ref processed);

                        Statistics.ProcessedFiles = value;

                        int percent = 0;

                        if (Statistics.TotalFiles > 0)
                        {
                            percent = value * 100 / Statistics.TotalFiles;
                        }

                        ProgressChanged?.Invoke(percent);
                    });
            });
        }
            private List<string> GetAllFiles()
        {
            List<string> files = new List<string>();

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (!drive.IsReady)
                    continue;

                try
                {
                    files.AddRange(GetFilesFromDirectory(drive.RootDirectory.FullName));
                }
                catch
                {
                    // Игнорируем недоступные диски
                }
            }

            return files;
        }

        private List<string> GetFilesFromDirectory(string path)
        {
            List<string> result = new List<string>();

            try
            {
                result.AddRange(Directory.GetFiles(path, "*.txt"));

                result.AddRange(Directory.GetFiles(path, "*.md"));

                foreach (string dir in Directory.GetDirectories(path))
                {
                    try
                    {
                        result.AddRange(GetFilesFromDirectory(dir));
                    }
                    catch
                    {
                        // Нет доступа к папке
                    }
                }
            }
            catch
            {
                // Ошибка чтения папки
            }

            return result;
        }
        private void ProcessFile(string filePath)
        {
            try
            {
                string text = File.ReadAllText(filePath);

                bool found = false;
                int replacements = 0;
                string censoredText = text;

                foreach (string word in forbiddenWords)
                {
                    if (string.IsNullOrWhiteSpace(word))
                        continue;

                    int count = CountOccurrences(censoredText, word);

                    if (count > 0)
                    {
                        found = true;
                        replacements += count;

                        Statistics.WordStatistics.AddOrUpdate(
                            word,
                            count,
                            (key, oldValue) => oldValue + count);

                        censoredText = ReplaceWord(censoredText, word);
                    }
                }

                if (!found)
                    return;

                Statistics.FoundFiles++;

                copyService.CopyOriginal(filePath, outputFolder);

                copyService.SaveCensored(filePath, outputFolder, censoredText);

                Results.Add(new SearchResult
                {
                    FileName = Path.GetFileName(filePath),
                    FilePath = filePath,
                    FileSize = new FileInfo(filePath).Length,
                    ReplacementsCount = replacements
                });
            }
            catch
            {
                // Пропускаем файл при ошибке чтения
            }
        }

        private int CountOccurrences(string text, string word)
        {
            int count = 0;
            int index = 0;

            while ((index = text.IndexOf(word, index, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                count++;
                index += word.Length;
            }

            return count;
        }

        private string ReplaceWord(string text, string word)
        {
            return System.Text.RegularExpressions.Regex.Replace(
                text,
                System.Text.RegularExpressions.Regex.Escape(word),
                "*******",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }
    }
}