using UIKit;
using Uno.UI.Composition.Managed;
using Uno.UI.Composition.Skia;
using Uno.UI.Composition.WebGpu;
using Uno.UI.Hosting;

namespace MerryCountdown.iOS;

public class EntryPoint
{
    // This is the main entry point of the application.
    public static void Main(string[] args)
    {
        // WebGPU first: Skia on Metal compiles a shader mid-frame for every new kind of content, which stutters the
        // first scroll of each page. See docs/ios-renderer.md. Skia stays as the fallback if WebGPU can't start.
        var host = UnoPlatformHostBuilder.Create()
            .App(() => new App())
            .UseAppleUIKit()
            .GraphicsBackend(WebGpuBackend.CreateGraphicsProvider())
            .GraphicsBackend(SkiaBackend.CreateGraphicsProvider())
            .GeometryFactory(ManagedBackend.CreateGeometryFactory())
            .FontProvider(SkiaBackend.CreateFontProvider())
            .ImageEncoderDecoder(SkiaBackend.CreateImageDecoder())
            .Build();

        host.Run();
    }
}
