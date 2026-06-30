using System.IO;

namespace ForbiddenWordsFinder.Services
{
    public class CopyService
    {
        public void CopyOriginal(string sourceFile, string destinationFolder)
        {
            if (!Directory.Exists(destinationFolder))
                Directory.CreateDirectory(destinationFolder);

            string destination = Path.Combine(destinationFolder, Path.GetFileName(sourceFile));

            File.Copy(sourceFile, destination, true);
        }

        public void SaveCensored(string sourceFile, string destinationFolder, string content)
        {
            if (!Directory.Exists(destinationFolder))
                Directory.CreateDirectory(destinationFolder);

            string fileName = Path.GetFileNameWithoutExtension(sourceFile);
            string extension = Path.GetExtension(sourceFile);

            string destination = Path.Combine(destinationFolder,
                $"{fileName}_censored{extension}");

            File.WriteAllText(destination, content);
        }
    }
}