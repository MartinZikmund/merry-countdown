using MerryCountdown.Core.ViewModels;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace MerryCountdown.Views;

/// <summary>The Family Display. A plain control, not a page: it covers the whole shell, navigation included.</summary>
public sealed partial class DisplayView : UserControl
{
    public DisplayView(DisplayViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
#if __ANDROID__ || __IOS__
        // A phone has no Esc or arrow keys.
        HintText.Text = Services.Localization.Localizer.Instance.GetString("DisplayHintTouch");
#endif

        Loaded += (_, _) =>
        {
            ViewModel.Start();
            Focus(FocusState.Programmatic);
        };
        Unloaded += (_, _) =>
        {
            ViewModel.Stop();

            // The backdrop outlives this view, and its x:Bind subscription would keep the view model alive with it.
            Bindings.StopTracking();
        };
    }

    public DisplayViewModel ViewModel { get; }

    private void OnSizeChanged(object sender, SizeChangedEventArgs e) =>
        VisualStateManager.GoToState(this, e.NewSize.Height > e.NewSize.Width ? "Portrait" : "Landscape", false);

    private void Scene_Tapped(object sender, TappedRoutedEventArgs e) => ViewModel.SceneTapped();

    private void OnPointerMoved(object sender, PointerRoutedEventArgs e) => ViewModel.ShowHint();

    private void OnKeyDown(object sender, KeyRoutedEventArgs e)
    {
        ViewModel.ShowHint();

        switch (e.Key)
        {
            case VirtualKey.Escape or VirtualKey.GoBack or VirtualKey.GamepadB:
                ViewModel.ExitCommand.Execute(null);
                e.Handled = true;
                break;
            case VirtualKey.Right or VirtualKey.Left or VirtualKey.GamepadDPadRight or VirtualKey.GamepadDPadLeft or VirtualKey.Space:
                ViewModel.NextScene();
                e.Handled = true;
                break;
        }
    }
}
