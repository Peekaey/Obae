using CommunityToolkit.Mvvm.Input;
using Obae.Shared.Models;

namespace Obae.Features.Features.ImportOsuDirectory;

public partial class ImportOsuDirectoryViewModel : ViewModelBase
{
    private readonly IImportOsuDirectoryHandler _importOsuDirectoryHandler;
    
    public ImportOsuDirectoryViewModel(IImportOsuDirectoryHandler importOsuDirectoryHandler)
    {
        _importOsuDirectoryHandler = importOsuDirectoryHandler;
    }
    
    public string OsuDirectoryPath { get; set; } = string.Empty;
    
    [RelayCommand]
    private async Task SubmitOsuDirectory()
    {
        try
        {
            SetStartProcessing();
            var isValid = await _importOsuDirectoryHandler.ValidateOsuDirectory(OsuDirectoryPath);
            if (!isValid)
            {
                SetFinishProcessing("Invalid osu! lazer directory (Hint, we require the client.realm)");
            }
        }
        catch (Exception ex)
        {
            throw new NotImplementedException();
        }
    }
    
    
}
