using System;
using Microsoft.Extensions.DependencyInjection;
using Obae.Features.Features.ImportOsuDirectory;
using Obae.Models;
using Obae.Shared.Models;

namespace Obae.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly CachedAppSettings _cachedAppSettings;
    private readonly IServiceProvider _serviceProvider;

    public MainWindowViewModel(CachedAppSettings cachedAppSettings, IServiceProvider serviceProvider)
    {
        _cachedAppSettings = cachedAppSettings;
        _serviceProvider = serviceProvider;

        _isOsuDirectoryProvided = _cachedAppSettings.IsOsuDirectorySaved;
        UpdateCurrentView();
    }

    private bool _isOsuDirectoryProvided;
    public bool IsOsuDirectoryProvided
    {
        get => _isOsuDirectoryProvided;
        set
        {
            if (SetProperty(ref _isOsuDirectoryProvided, value))
            {
                UpdateCurrentView();
            }
        }
    }

    private object? _currentView;
    public object? CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    private void UpdateCurrentView()
    {
        CurrentView = _isOsuDirectoryProvided
            ? _serviceProvider.GetRequiredService<BeatmapDownloaderViewModel>()
            : _serviceProvider.GetRequiredService<ImportOsuDirectoryViewModel>();
    }
}
