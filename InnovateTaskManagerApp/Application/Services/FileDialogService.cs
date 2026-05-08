using Client.Application.Interfaces;
using Client.Resources;
using Microsoft.Win32;

namespace Client.Application.Services;

public sealed class FileDialogService : IFileDialogService
{
    public string? SelectImageFile()
    {
        var dialog = new OpenFileDialog
        {
            Title = Strings.FileDialog_SelectEmployeeAvatar,
            Filter = Strings.FileDialog_ImageFilesFilter,
            CheckFileExists = true,
            Multiselect = false
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
