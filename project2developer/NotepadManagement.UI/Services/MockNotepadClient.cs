using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotepadManagement.UI.Services
{
    internal class MockNotepadClient
    {
        private readonly string _folderPath =
                    Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.MyDocuments),
                        "NotepadManagementDemo");

        public MockNotepadClient()
        {
            Directory.CreateDirectory(_folderPath);
        }

        public async Task<bool> CreateFileAsync(string fileName)
        {
            string path = GetSafePath(fileName);

            if (File.Exists(path))
                return false;

            await File.WriteAllTextAsync(path, "");

            return true;
        }

        public async Task<bool> SaveTextAsync(
            string fileName,
            string content)
        {
            string path = GetSafePath(fileName);

            await File.WriteAllTextAsync(path, content);

            return true;
        }

        public async Task<string> ReadTextAsync(string fileName)
        {
            string path = GetSafePath(fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException("File not found.");

            return await File.ReadAllTextAsync(path);
        }

        public async Task<bool> DeleteFileAsync(string fileName)
        {
            string path = GetSafePath(fileName);

            if (!File.Exists(path))
                return false;

            await Task.Run(() => File.Delete(path));

            return true;
        }

        public Task<string> GetFilePathAsync(string fileName)
        {
            return Task.FromResult(GetSafePath(fileName));
        }

        public Task<bool> CheckServiceStatusAsync()
        {
            // Temporary mock response.
            return Task.FromResult(true);
        }

        private string GetSafePath(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) ||
                fileName != Path.GetFileName(fileName) ||
                !string.Equals(
                    Path.GetExtension(fileName),
                    ".txt",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Invalid text file name.");
            }

            return Path.Combine(_folderPath, fileName);
        }
    }
}
