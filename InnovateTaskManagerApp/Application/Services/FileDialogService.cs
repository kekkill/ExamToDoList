using Client.Application.Interfaces;
using Microsoft.Win32;

namespace Client.Application.Services;

public sealed class FileDialogService : IFileDialogService
{
    public string? SelectImageFile()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select employee avatar",
            Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp;*.gif",
            CheckFileExists = true,
            Multiselect = false
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}