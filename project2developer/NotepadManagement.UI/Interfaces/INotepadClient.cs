using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotepadManagement.UI.Interfaces
{
    public interface INotepadClient
    {
        Task<bool> CreateFileAsync(string fileName);

        Task<bool> SaveTextAsync(string fileName, string content);

        Task<string> ReadTextAsync(string fileName);

        Task<bool> DeleteFileAsync(string fileName);

        Task<string> GetFilePathAsync(string fileName);

        Task<bool> CheckServiceStatusAsync();
    }
}
