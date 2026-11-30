using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace OSFileManager
{
    public class AsyncFileOperations
    {
        public Task CopyFile(string sourcePath, string destPath, IProgress<int>? progress = null, Action<string>? onStatus = null)
        {
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("The file doesn't exist", sourcePath);

            string? destFolder = Path.GetDirectoryName(destPath);
            if (!string.IsNullOrEmpty(destFolder) && !Directory.Exists(destFolder))
                Directory.CreateDirectory(destFolder);

            onStatus?.Invoke("Copying...");
            progress?.Report(0);

            return Task.Run(() =>
            {
                byte[] buffer = new byte[81920];
                using var input = new FileStream(sourcePath, FileMode.Open, FileAccess.Read);
                using var output = new FileStream(destPath, FileMode.Create, FileAccess.Write);

                long total = input.Length;
                long copied = 0;
                int bytesRead;

                while ((bytesRead = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    output.Write(buffer, 0, bytesRead);
                    copied += bytesRead;

                    if (total > 0)
                        progress?.Report((int)((copied * 100) / total));
                }

                progress?.Report(100);
                onStatus?.Invoke("Copied");
            });
        }

        public async Task MiveFile(string sourcePath, string destPath, IProgress<int>? progress = null, Action<string>? onStatus = null)
        {
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("The file doesn't exist", sourcePath);
            onStatus?.Invoke("Moving...");
            await CopyFile(sourcePath, destPath, progress, null);

            await Task.Run(() =>
            {
                File.Delete(sourcePath);
            });

            onStatus?.Invoke("Moved");
        }

        public async Task<List<string>> SearchFile(string folderPath, string searchText, Action<string>? onStatus = null)
        {
            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException("The folder doesn't exist");

            onStatus?.Invoke("Searching...");

            List<string> results = await Task.Run(() =>
            {
                List<string> found = new List<string>();
                SearchInFolder(folderPath, searchText ?? "", found);
                return found;
            });

            onStatus?.Invoke($"Found {results.Count}");
            return results;
        }

        private void SearchInFolder(string currentFolder, string searchText, List<string> found)
        {
            try
            {
                foreach (string file in Directory.GetFiles(currentFolder))
                {
                    string fileName = Path.GetFileName(file);
                    if (fileName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                        found.Add(file);
                }

                foreach (string subFolder in Directory.GetDirectories(currentFolder))
                {
                    SearchInFolder(subFolder, searchText, found);
                }
            }
            catch (UnauthorizedAccessException)
            { 

            }
        }
    }
 }
