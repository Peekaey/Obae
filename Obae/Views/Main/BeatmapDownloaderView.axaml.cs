using System;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Microsoft.Extensions.DependencyInjection;
using Obae.Interfaces;
using Obae.Models;
using Obae.ViewModels;
using Obae.Views.Settings;

namespace Obae.Views.Main;

public partial class BeatmapDownloaderView : UserControl
{
    private BeatmapDownloaderViewModel? ViewModel => DataContext as BeatmapDownloaderViewModel;

    public BeatmapDownloaderView()
    {
        InitializeComponent();
    }

    private void RenderSettingsPage(object? sender, RoutedEventArgs eventArgs)
    {
        var appSettings = App.ServiceProvider.GetRequiredService<CachedAppSettings>();
        var fileService = App.ServiceProvider.GetRequiredService<IFileSystemService>();
        var dataService = App.ServiceProvider.GetRequiredService<IDataService>();
        var settingsViewModel = new SettingsWindowViewModel(appSettings, fileService, dataService);
        var settingsWindow = new SettingsWindow
        {
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            DataContext = settingsViewModel
        };

        if (TopLevel.GetTopLevel(this) is Window owner)
        {
            settingsWindow.ShowDialog(owner);
        }
        else
        {
            settingsWindow.Show();
        }
    }

    private async void GetBeatmapForDownload(object? sender, KeyEventArgs e)
    {
        try
        {
            if (e.Key == Key.Enter && sender is TextBox { Text: { } userInput } && ViewModel is not null)
            {
                await ViewModel.DownloadBeatmap(userInput);
            }
        }
        catch (Exception)
        {
            // Swallow for now
        }
    }

    public async void SaveImageToDisk_MenuItem(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (sender is MenuItem { Parent: ContextMenu { Parent: Popup { Parent: Image { Source: Bitmap bitmap } } } } && ViewModel is not null)
            {
                await ViewModel.SaveImageToDisk(bitmap);
            }
        }
        catch (Exception)
        {
            // Swallow for now
        }
    }

    public async void CopyImageToClipboard_MenuItem(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (sender is MenuItem { Parent: ContextMenu { Parent: Popup { Parent: Image { Source: Bitmap bitmap } } } } && ViewModel is not null)
            {
                await ViewModel.CopyImageToClipboard(bitmap);
            }
        }
        catch (Exception)
        {
            // Swallow for now
        }
    }
}
