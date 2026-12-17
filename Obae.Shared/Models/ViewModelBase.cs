using CommunityToolkit.Mvvm.ComponentModel;

namespace Obae.Shared.Models;

public class ViewModelBase : ObservableObject
{
    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    private string _statusMessage = string.Empty;

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public void SetStartProcessing()
    {
        IsBusy = true;
        StatusMessage = string.Empty;
    }

    public void SetFinishProcessing(string? statusMessage)
    {
        IsBusy = false;
        StatusMessage = statusMessage ?? string.Empty;
    }



}
