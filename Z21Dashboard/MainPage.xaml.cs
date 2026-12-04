using Microsoft.UI.Xaml.Controls;
using System.ComponentModel.Design;

namespace Z21Dashboard;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        Loaded += MainPage_Loaded;
    }

    private async void MainPage_Loaded(object? sender, EventArgs e)
    {
#if WINDOWS
        if (blazorWebView.Handler is null)
        {
            return;
        }
        var webView = (blazorWebView.Handler.PlatformView as Microsoft.UI.Xaml.Controls.WebView2);
        if (webView is null)
        {
            return;
        }
        await webView.EnsureCoreWebView2Async();
        DisableWebViewFeatures(webView);
#endif
    }

#if WINDOWS
    private static void DisableWebViewFeatures(WebView2 webView)
    {
        var settings = webView.CoreWebView2.Settings;
        settings.AreBrowserAcceleratorKeysEnabled = false;
        settings.AreDefaultContextMenusEnabled = false;
        settings.AreDevToolsEnabled = false;
        settings.IsGeneralAutofillEnabled = false;
        settings.IsPasswordAutosaveEnabled = false;
        settings.IsPinchZoomEnabled = false;
        settings.IsSwipeNavigationEnabled = false;
#if DEBUG
        settings.AreBrowserAcceleratorKeysEnabled = true;  // I need this for F12 to display dev tools,
                                                           // but that results in that F5 also works in dev mode. I accept that.
        settings.AreDevToolsEnabled = true;
#endif
    }
#endif
}
