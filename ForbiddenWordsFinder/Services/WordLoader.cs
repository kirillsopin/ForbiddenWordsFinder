using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ForbiddenWordsFinder.Services
{
    public class WordLoader
    {
        // Загрузка слов из TextBox
        public List<string> LoadFromText(string text)
        {
            return text
                .Split(new[] { '\r', '\n', ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(w => w.Trim().ToLower())
                .Distinct()
                .ToList();
        }

        // Загрузка слов из txt-файла
        public List<string> LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                return new List<string>();

            return File.ReadAllLines(filePath)
                .Select(w => w.Trim().ToLower())
                .Where(w => !string.IsNullOrWhiteSpace(w))
                .Distinct()
                .ToList();
        }
    }
}