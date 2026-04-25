namespace Client.Application.Interfaces;

public interface IMessageBoxService
{
    void ShowInfo(string message, string title = "Information");

    void ShowError(string message, string title = "Error");

    bool Confirm(string message, string title = "Confirmation");
}