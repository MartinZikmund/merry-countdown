using FluentAssertions;
using SkiaSharp;

namespace MerryCountdown.Scenes.Tests;

[TestClass]
public class ScenePreviewTests
{
    public static IEnumerable<object[]> Ids => Scene.AllIds.Select(id => new object[] { id });

    [TestMethod]
    [DynamicData(nameof(Ids))]
    public void RenderPreviewPng_IsAPictureOfTheRequestedSize(string id)
    {
        var png = Scene.RenderPreviewPng(id, 272, 152);

        using var bitmap = SKBitmap.Decode(png);
        bitmap.Width.Should().Be(272);
        bitmap.Height.Should().Be(152);
        bitmap.Pixels.Distinct().Should().HaveCountGreaterThan(16, "a scene is more than a flat fill");
    }

    [TestMethod]
    public void RenderPreviewPng_IsTheSameEveryTime()
    {
        Scene.RenderPreviewPng("village", 120, 80).Should().Equal(Scene.RenderPreviewPng("village", 120, 80));
    }
}
