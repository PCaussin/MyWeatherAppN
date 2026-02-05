using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Platform.Storage;
using System.Linq;
using Avalonia.Markup.Xaml;
using MyWeatherAppN.ViewModels;
using MyWeatherAppN.Views;
using System.Collections.Generic;
using Avalonia.LogicalTree;
using System.Diagnostics;

namespace MyWeatherAppN;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public static TopLevel? MainWindow;

    public override void OnFrameworkInitializationCompleted()
    {
        Grid? mainGrid = null;
        IStorageProvider? storageProvider = null;
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
            // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
            DisableAvaloniaDataAnnotationValidation();
            MainWindow = desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel()
            };
            storageProvider = desktop.MainWindow.StorageProvider;
            IEnumerable<ILogical> test = desktop.MainWindow.GetLogicalChildren();
            foreach (var item in test)
            {
                if (item is MainView mv)
                {
                    mainGrid = mv.FindControl<Grid>("MainGrid");
                    break;
                }
            }
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainView
            {
                DataContext = new MainViewModel()
            };
            mainGrid = singleViewPlatform.MainView.FindControl<Grid>("MainGrid");
            var top = TopLevel.GetTopLevel(singleViewPlatform.MainView);
            MainWindow = top;
            storageProvider = top?.StorageProvider;

        }
        Debug.Assert(mainGrid != null);
        if (mainGrid != null)
            MyWeatherAppUIDefinition.InitializeApplication(mainGrid, storageProvider);

        base.OnFrameworkInitializationCompleted();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}