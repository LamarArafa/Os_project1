using System;
using System.IO;

namespace OSFileManager
{
    public class FileOperations
    {
        public void CreateFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                throw new IOException("File already exists.");
            }

            using (File.Create(filePath))
            {
            }
        }

        public void CreateFolder(string folderPath)
        {
            if (Directory.Exists(folderPath))
            {
                throw new IOException("Folder already exists.");
            }

            Directory.CreateDirectory(folderPath);
        }
        public void DeleteFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found.");
            }

            File.Delete(filePath);
        }

        public void DeleteFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException("Folder not found.");
            }
            Directory.Delete(folderPath, true);
        }
        public string ReadFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found.");
            }
            return File.ReadAllText(filePath);
        }
        public void WriteFile(string filePath, string content)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found.");
            }
            File.WriteAllText(filePath, content);
        }
    }
}
