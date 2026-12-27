using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

using NotepadManagement.UI.Commands;
using NotepadManagement.UI.Interfaces;

namespace NotepadManagement.UI.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly INotepadClient _notepadClient;

        private string _fileName;
        private string _content;
        private string _statusMessage;
        private string _serviceStatus;

        public string FileName
        {
            get => _fileName;
            set
            {
                _fileName = value;
                OnPropertyChanged();
            }
        }

        public string Content
        {
            get => _content;
            set
            {
                _content = value;
                OnPropertyChanged();
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        public string ServiceStatus
        {
            get => _serviceStatus;
            set
            {
                _serviceStatus = value;
                OnPropertyChanged();
            }
        }

        public ICommand CreateCommand { get; }

        public ICommand SaveCommand { get; }

        public ICommand ReadCommand { get; }

        public ICommand DeleteCommand { get; }

        public ICommand OpenNotepadCommand { get; }

        public ICommand CheckStatusCommand { get; }

        public MainViewModel(INotepadClient notepadClient)
        {
            _notepadClient = notepadClient;

            FileName = "Demo.txt";
            Content = "";
            StatusMessage = "Ready";
            ServiceStatus = "Checking...";

            CreateCommand = new AsyncRelayCommand(CreateFileAsync);

            SaveCommand = new AsyncRelayCommand(SaveTextAsync);

            ReadCommand = new AsyncRelayCommand(ReadTextAsync);

            DeleteCommand = new AsyncRelayCommand(DeleteFileAsync);

            OpenNotepadCommand = new AsyncRelayCommand(OpenNotepadAsync);

            CheckStatusCommand = new AsyncRelayCommand(CheckServiceStatusAsync);

            _ = CheckServiceStatusAsync();
        }

        private bool IsValidFileName()
        {
            return !string.IsNullOrWhiteSpace(FileName) &&
                   FileName == Path.GetFileName(FileName) &&
                   string.Equals(
                       Path.GetExtension(FileName),
                       ".txt",
                       StringComparison.OrdinalIgnoreCase);
        }

        private async Task CreateFileAsync()
        {
            try
            {
                if (!IsValidFileName())
                {
                    StatusMessage = "Enter a valid .txt file name.";
                    return;
                }

                bool result = await _notepadClient.CreateFileAsync(FileName);

                StatusMessage = result
                    ? "File created successfully."
                    : "File already exists.";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        private async Task SaveTextAsync()
        {
            try
            {
                if (!IsValidFileName())
                {
                    StatusMessage = "Enter a valid .txt file name.";
                    return;
                }

                bool result = await _notepadClient.SaveTextAsync(
                    FileName,
                    Content);

                StatusMessage = result
                    ? "File saved successfully."
                    : "File save failed.";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        private async Task ReadTextAsync()
        {
            try
            {
                if (!IsValidFileName())
                {
                    StatusMessage = "Enter a valid .txt file name.";
                    return;
                }

                Content = await _notepadClient.ReadTextAsync(FileName);

                StatusMessage = "File read successfully.";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        private async Task DeleteFileAsync()
        {
            try
            {
                if (!IsValidFileName())
                {
                    StatusMessage = "Enter a valid .txt file name.";
                    return;
                }

                bool result = await _notepadClient.DeleteFileAsync(FileName);

                if (result)
                {
                    Content = "";
                    StatusMessage = "File deleted successfully.";
                }
                else
                {
                    StatusMessage = "File not found.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        private async Task OpenNotepadAsync()
        {
            try
            {
                if (!IsValidFileName())
                {
                    StatusMessage = "Enter a valid .txt file name.";
                    return;
                }

                string path = await _notepadClient.GetFilePathAsync(FileName);

                if (!File.Exists(path))
                {
                    StatusMessage = "Create or save the file first.";
                    return;
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = "notepad.exe",
                    Arguments = $"\"{path}\"",
                    UseShellExecute = true
                });

                StatusMessage = "Notepad opened successfully.";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        private async Task CheckServiceStatusAsync()
        {
            try
            {
                bool isRunning =
                    await _notepadClient.CheckServiceStatusAsync();

                ServiceStatus = isRunning ? "Connected" : "Disconnected";
            }
            catch
            {
                ServiceStatus = "Disconnected";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
