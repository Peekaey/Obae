using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Input.Platform;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Obae.Helpers;
using Obae.Interfaces;
using Obae.Models;
using Obae.Shared.Models;

namespace Obae.ViewModels;

public partial class BeatmapDownloaderViewModel : ViewModelBase
{
    private readonly IBeatmapService _beatmapService;
    private readonly IImageHelpers _imageHelpers;
    private readonly CachedAppSettings _cachedAppSettings;
    private readonly IFileSystemService _fileSystemService;

    public BeatmapDownloaderViewModel(
        IBeatmapService beatmapService,
        CachedAppSettings cachedAppSettings,
        IImageHelpers imageHelpers,
        IFileSystemService fileSystemService)
    {
        _beatmapService = beatmapService;
        _cachedAppSettings = cachedAppSettings;
        _imageHelpers = imageHelpers;
        _fileSystemService = fileSystemService;
        IsBusy = false;
    }

    public string BeatmapId { get; set; } = string.Empty;

    public ObservableCollection<MemoryStream>? BeatmapImages { get; set; }

    private ObservableCollection<Bitmap>? _beatmapImagesBitmap;
    public ObservableCollection<Bitmap>? BeatmapImagesBitmap
    {
        get => _beatmapImagesBitmap;
        set => SetProperty(ref _beatmapImagesBitmap, value);
    }

    public async Task DownloadBeatmap(string userInput)
    {
        StatusMessage = "Downloading Beatmap...";
        IsBusy = true;

        var beatmapId = userInput.ValidateBeatmapInput();

        if (string.IsNullOrEmpty(beatmapId))
        {
            StatusMessage = "Invalid Beatmap ID or Beatmap link provided!";
        }

        var beatmapImagesResult = await _beatmapService.DownloadBeatmapOrchestrator(
            beatmapId,
            _cachedAppSettings.DefaultFolderPath,
            _cachedAppSettings.OsuCookieValue);

        if (!beatmapImagesResult.Success)
        {
            StatusMessage = $"Error downloading beatmap: {beatmapImagesResult.StatusMessage}";
        }

        if (beatmapImagesResult.Success && !beatmapImagesResult.Artworks.Any())
        {
            StatusMessage = $"No Artwork found for Beatmap: {beatmapImagesResult.StatusMessage}";
        }

        if (beatmapImagesResult.Success && beatmapImagesResult.Artworks.Any())
        {
            BeatmapImages = new ObservableCollection<MemoryStream>(beatmapImagesResult.Artworks);
            var convertedBitmaps = _imageHelpers.ConvertMemoryStreamToBitmap(beatmapImagesResult.Artworks);
            BeatmapImagesBitmap = new ObservableCollection<Bitmap>(convertedBitmaps);
            StatusMessage = $"Showing artwork for : {beatmapImagesResult.StatusMessage}";
        }
    }

    public async Task SaveImageToDisk(IStorageFile saveFilePath, Bitmap bitmap)
    {
        await _fileSystemService.SaveImageToDisk(saveFilePath, bitmap);
    }

    public async Task SaveImageToDisk(Bitmap bitmap)
    {
        var locationSavePrompt = new FilePickerSaveOptions
        {
            Title = "Save As",
            SuggestedFileName = "osu-artwork",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("PNG Image") { Patterns = new[] { "*.png" } },
                new FilePickerFileType("JPEG Image") { Patterns = new[] { "*.jpg", "*.jpeg" } },
                new FilePickerFileType("All Files") { Patterns = new[] { "*.*" } }
            }
        };

        var storageProvider = Application.Current?.GetTopLevel()?.StorageProvider;
        if (storageProvider is null) return;

        var filePickerResult = await storageProvider.SaveFilePickerAsync(locationSavePrompt);
        if (filePickerResult is null) return;

        await SaveImageToDisk(filePickerResult, bitmap);
    }

    public async Task CopyImageToClipboard(Bitmap bitmap)
    {
        var clipboard = Application.Current?.GetTopLevel()?.Clipboard;
        if (clipboard is null) return;

        await clipboard.SetBitmapAsync(bitmap);
        await clipboard.FlushAsync();
    }
}
