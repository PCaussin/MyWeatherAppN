using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Platform.Storage;
using Avalonia.Media;
using Avalonia.Threading;
using MyWeatherAppN.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Net;

namespace MyWeatherAppN
{
    internal class MyWeatherAppUIDefinition
    {
        internal static Grid? MainGrid;
        internal static void InitializeApplication(Grid mainGrid, IStorageProvider? storageProvider)
        {
            MainGrid = mainGrid;
            // Further UI initialization logic can be added here.

            Persistence.Initialize(storageProvider);
            if (!Persistence.Initialized)
            {
                mainGrid.Children.Add(new TextBlock
                {
                    Text = "Error: Unable to initialize storage for MyWeatherApp.",
                    Foreground = Brushes.Red,
                    FontSize = 16,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                });
                return;
            }
            if (!Persistence.ReadIniFile())
            {
                mainGrid.Children.Add(new TextBlock
                {
                    Text = "Error: Unable to read settings file.",
                    Foreground = Brushes.Red,
                    FontSize = 14,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                });
                return;
            }
            if (!Persistence.Settings.TryGetValue("Token", out string? token) || string.IsNullOrWhiteSpace(token))
            {
                SetupScreen();
                meteoWatch = new Thread(static () => {
                    while (true)
                    {
                        if (!string.IsNullOrWhiteSpace(code))
                        {
                            // Here you would exchange the code for an access token
                            // and save it using Persistence.
                            break;
                        }
                        Thread.Sleep(1000);
                    }
                });
            }
        }

        private static Thread? meteoWatch;

        private static readonly Thickness margin = new(2);

        private static readonly Button runButton = new()
        {
            Content = "Connect",
            Margin = margin,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            FontSize = 16,
            Background = Brushes.Yellow,
            Foreground = Brushes.Black
        };

        private static string clientId = "6980cc38a99d136a5a036806";
        private static string clientSecret = "BE4qQKmadkDM4hB0mz0KsekeNYaqYwYZFxaGXUsxCDk";

        private static void SetupScreen()
        {
            if (MainGrid == null) return;
            MainGrid.Children.Clear();
            MainGrid.RowDefinitions.Clear();
            MainGrid.ColumnDefinitions.Clear();
            runButton.Click += static (s, e) => Connect();
            MainGrid.Children.Add(runButton);
        }

        static Task<WebAuthenticationResult>? result;
        static Thread resultThread;
        static string? code;

        static readonly string redirect_uri = "https://pk-soft.fr";     // any site can be used. This one just decodes the redirect URI
                                                                        // displays the code reurned and stores it in the clipboard.

        private static void Connect()
        {
            string target = "https://api.netatmo.com/oauth2/authorize?" +       // other OAUTH2 compliant server can be used here, just change the URL and parameters as needed
            $"client_id={clientId}&redirect_uri={redirect_uri}" +
            "&scope=read_station&state=authorization_string_myweatherapp";
            var authOptions = new WebAuthenticatorOptions(
                RequestUri: new Uri(target),
                RedirectUri: new Uri(redirect_uri))
            { PreferNativeWebDialog = true };   // unneeded?
            result = WebAuthenticationBroker.AuthenticateAsync(App.MainWindow, authOptions);    // App.MainWindow is the Avalonia top-level window (App.axaml.cs).
            resultThread = new Thread(static () => WaitAuth()); // We need to wait for the authentication result without blocking the UI thread, hence we use a separate thread.
            resultThread.Start();
        }

        private static async Task WaitAuth()
        {
            WebAuthenticationResult res = await result;
            if (res.CallbackUri != null)
            {
                // Process authentication result
                code = HttpUtility.ParseQueryString(res.CallbackUri.Query)["code"];
                Dispatcher.UIThread.Invoke(static () =>
                {
                    if (MainGrid != null)
                    {
                        MainGrid.Children.Clear();
                        MainGrid.Children.Add(new TextBlock
                        {
                            Text = $"Authorization code {code?? "null"}",
                            Foreground = Brushes.Green,
                            FontSize = 16,
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center,
                            TextWrapping = TextWrapping.Wrap
                        });
                    }
                });
            }
        }
    }
}
