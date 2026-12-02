using System.Collections.Concurrent;
using MerryCountdown.Core.ViewModels;
using MerryCountdown.Scenes;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace MerryCountdown.Controls;

/// <summary>A still picture of a scene for the picker. The family photos tile shows a photo instead.</summary>
/// <remarks>Drawn from the real scene, so a preview never goes stale when a scene changes.</remarks>
public sealed partial class ScenePreview : Grid
{
    // Twice the tile size, so the picture stays sharp on high-DPI screens.
    private const int PixelWidth = 272;
    private const int PixelHeight = 152;

    private static readonly ConcurrentDictionary<string, Task<byte[]>> _cache = new();

    public static readonly DependencyProperty SceneIdProperty = DependencyProperty.Register(
        nameof(SceneId), typeof(string), typeof(ScenePreview), new PropertyMetadata(null, (d, _) => ((ScenePreview)d).Refresh()));

    public static readonly DependencyProperty PhotoProperty = DependencyProperty.Register(
        nameof(Photo), typeof(byte[]), typeof(ScenePreview), new PropertyMetadata(null, (d, _) => ((ScenePreview)d).Refresh()));

    private readonly Image _image = new() { Stretch = Stretch.UniformToFill };
    private readonly FontIcon _placeholder = new() { Glyph = "", FontSize = 32 };

    public ScenePreview()
    {
        Children.Add(_image);
        Children.Add(_placeholder);
        _placeholder.Visibility = Visibility.Collapsed;
    }

    public string? SceneId
    {
        get => (string?)GetValue(SceneIdProperty);
        set => SetValue(SceneIdProperty, value);
    }

    public byte[]? Photo
    {
        get => (byte[]?)GetValue(PhotoProperty);
        set => SetValue(PhotoProperty, value);
    }

    private async void Refresh()
    {
        var id = SceneId;
        if (id is null)
        {
            return;
        }

        if (id == CountdownViewModel.PhotosOptionId)
        {
            _placeholder.Visibility = Photo is null ? Visibility.Visible : Visibility.Collapsed;
            _image.Source = Photo is null ? null : Stickers.Photo(Photo);
            return;
        }

        _placeholder.Visibility = Visibility.Collapsed;
        var png = await _cache.GetOrAdd(id, key => Task.Run(() => Scene.RenderPreviewPng(key, PixelWidth, PixelHeight)));
        if (SceneId == id)
        {
            BitmapImage image = new();
            await image.SetSourceAsync(new MemoryStream(png).AsRandomAccessStream());
            if (SceneId == id)
            {
                _image.Source = image;
            }
        }
    }
}
