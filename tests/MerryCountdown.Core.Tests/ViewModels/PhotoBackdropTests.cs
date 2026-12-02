using FluentAssertions;
using MerryCountdown.Core.Family;
using MerryCountdown.Core.Season;
using MerryCountdown.Core.Tests.Fakes;
using MerryCountdown.Core.ViewModels;

namespace MerryCountdown.Core.Tests.ViewModels;

[TestClass]
public class PhotoBackdropTests
{
    private static (PhotoBackdrop Backdrop, FamilyService Family, FakeFullVersion Full, FakeTicker Ticker, FakePhotoLibrary Library) Create(bool isFull = true, params string[] photos)
    {
        FamilyService family = new(new FakeFamilyStore(), "en-US");
        FakeFullVersion full = new(isFull);
        FakeTicker ticker = new();
        FakePhotoLibrary library = new();
        foreach (var photo in photos)
        {
            library.Seed(photo);
            family.Settings.PhotoIds.Add(photo);
        }

        family.Settings.UsesPhotos = photos.Length > 0;
        return (new PhotoBackdrop(family, full, library, ticker), family, full, ticker, library);
    }

    private static void Tick(FakeTicker ticker, int seconds)
    {
        for (var i = 0; i < seconds; i++)
        {
            ticker.Fire();
        }
    }

    [TestMethod]
    public void NoPhotos_IsInactive()
    {
        var (backdrop, _, _, _, _) = Create();

        backdrop.IsActive.Should().BeFalse();
        backdrop.Photo.Should().BeNull();
        backdrop.ShowForeground.Should().BeTrue();
    }

    [TestMethod]
    public void WithPhotos_ShowsTheFirst()
    {
        var (backdrop, _, _, _, library) = Create(true, "a", "b");

        backdrop.IsActive.Should().BeTrue();
        backdrop.Photo.Should().BeSameAs(library.Bytes("a"));
    }

    [TestMethod]
    public void FreeVersion_NeverShowsPhotos()
    {
        var (backdrop, _, _, _, _) = Create(false, "a");

        backdrop.IsActive.Should().BeFalse();
        backdrop.Photo.Should().BeNull();
    }

    [TestMethod]
    public void Buying_TurnsPhotosOn_AndRefundTurnsThemOffWithoutLosingThem()
    {
        var (backdrop, family, full, _, _) = Create(false, "a");

        full.PurchaseAsync().Wait();
        backdrop.IsActive.Should().BeTrue();

        full.Revoke();
        backdrop.IsActive.Should().BeFalse();
        family.Settings.PhotoIds.Should().ContainSingle();
    }

    [TestMethod]
    public void Slideshow_ChangesAtTheChosenIntervalAndWraps()
    {
        var (backdrop, family, _, ticker, library) = Create(true, "a", "b");
        family.Settings.PhotoIntervalSeconds = 30;

        Tick(ticker, 29);
        backdrop.Photo.Should().BeSameAs(library.Bytes("a"));

        Tick(ticker, 1);
        backdrop.Photo.Should().BeSameAs(library.Bytes("b"));

        Tick(ticker, 30);
        backdrop.Photo.Should().BeSameAs(library.Bytes("a"));
    }

    [TestMethod]
    public void Next_RestartsTheInterval()
    {
        var (backdrop, family, _, ticker, library) = Create(true, "a", "b");
        family.Settings.PhotoIntervalSeconds = 30;
        Tick(ticker, 29);

        backdrop.Next();
        Tick(ticker, 29);

        backdrop.Photo.Should().BeSameAs(library.Bytes("b"));
    }

    [TestMethod]
    public void OnePhoto_DoesNotReloadItAtEveryInterval()
    {
        var (backdrop, family, _, ticker, library) = Create(true, "a");
        family.Settings.PhotoIntervalSeconds = 30;
        var loads = library.Loads;

        Tick(ticker, 90);

        library.Loads.Should().Be(loads);
    }

    [TestMethod]
    public void MissingFile_IsSkipped()
    {
        var (backdrop, family, _, ticker, library) = Create(true, "a", "b", "c");
        family.Settings.PhotoIntervalSeconds = 30;
        library.Lose("b");

        Tick(ticker, 30);

        backdrop.Photo.Should().BeSameAs(library.Bytes("c"));
    }

    [TestMethod]
    public void AllFilesMissing_FallsBackToTheScene()
    {
        var (backdrop, family, _, _, library) = Create(false, "a");
        library.Lose("a");

        family.SaveSettings();

        backdrop.Photo.Should().BeNull();
        backdrop.ShowForeground.Should().BeTrue();
    }

    [TestMethod]
    public void RemovingTheShownPhoto_MovesOnToAnother()
    {
        var (backdrop, family, _, _, library) = Create(true, "a", "b");

        family.Settings.PhotoIds.Remove("a");
        family.SaveSettings();

        backdrop.Photo.Should().BeSameAs(library.Bytes("b"));
    }

    [TestMethod]
    public void Foreground_StaysInFrontOfPhotosBehindAScene()
    {
        var (backdrop, _, _, _, _) = Create(true, "a");

        backdrop.IsActive.Should().BeTrue();
        backdrop.ShowForeground.Should().BeTrue();
    }

    [TestMethod]
    public void Foreground_GoesAwayForThePhotosScene()
    {
        var (backdrop, family, _, _, _) = Create(true, "a");

        family.Settings.SceneId = SceneCatalog.PhotosId;
        family.SaveSettings();

        backdrop.ShowForeground.Should().BeFalse();
    }

    [TestMethod]
    public void PhotosScene_ShowsPhotosEvenWithTheToggleOff()
    {
        var (backdrop, family, _, _, _) = Create(true, "a");

        family.Settings.UsesPhotos = false;
        family.Settings.SceneId = SceneCatalog.PhotosId;
        family.SaveSettings();

        backdrop.IsActive.Should().BeTrue();
    }

    [TestMethod]
    public void LoadCover_WhileShowingAPhoto_IsThatPhoto()
    {
        var (backdrop, _, _, _, _) = Create(true, "a", "b");
        backdrop.Next();

        backdrop.LoadCover().Should().BeSameAs(backdrop.Photo);
    }

    [TestMethod]
    public void LoadCover_InTheFreeVersion_IsTheFirstChosenPhoto()
    {
        var (backdrop, _, _, _, library) = Create(false, "a");

        backdrop.LoadCover().Should().BeSameAs(library.Bytes("a"));
    }

    [TestMethod]
    public void LoadCover_SkipsPhotosThatAreGone()
    {
        var (backdrop, _, _, _, library) = Create(false, "a", "b");
        library.Lose("a");

        backdrop.LoadCover().Should().BeSameAs(library.Bytes("b"));
    }

    [TestMethod]
    public void LoadCover_WithNoPhotos_IsNull()
    {
        var (backdrop, _, _, _, _) = Create();

        backdrop.LoadCover().Should().BeNull();
    }
}

[TestClass]
public class PhotoFeatureViewModelTests
{
    private static (ParentZoneViewModel Vm, FamilyService Family, FakePhotoLibrary Library, FakeMessages Messages) CreateParentZone(bool isFull = true)
    {
        FamilyService family = new(new FakeFamilyStore(), "en-US");
        FakePhotoLibrary library = new();
        FakeMessages messages = new();
        return (new ParentZoneViewModel(family, new FakeFullVersion(isFull), new FakeStringLocalizer(), messages, new FakeClock(new DateTime(2026, 11, 5)), library), family, library, messages);
    }

    [TestMethod]
    public async Task AddPhotos_FirstOnesTurnThePhotosOn()
    {
        var (vm, family, library, _) = CreateParentZone();
        library.NextPick = ["a", "b"];

        await vm.AddPhotosCommand.ExecuteAsync(null);

        family.Settings.PhotoIds.Should().Equal("a", "b");
        family.Settings.UsesPhotos.Should().BeTrue();
        vm.UsesPhotos.Should().BeTrue();
        vm.Photos.Should().HaveCount(2);
    }

    [TestMethod]
    public async Task AddPhotos_CancelledPicker_ChangesNothing()
    {
        var (vm, family, _, messages) = CreateParentZone();

        await vm.AddPhotosCommand.ExecuteAsync(null);

        family.Settings.UsesPhotos.Should().BeFalse();
        messages.Shown.Should().Be(0);
    }

    [TestMethod]
    public async Task AddPhotos_UnreadableFiles_SaySo()
    {
        var (vm, _, library, messages) = CreateParentZone();
        library.NextFailures = 1;

        await vm.AddPhotosCommand.ExecuteAsync(null);

        messages.Shown.Should().Be(1);
    }

    [TestMethod]
    public async Task RemovePhoto_DeletesItAndTheLastOneTurnsPhotosOff()
    {
        var (vm, family, library, _) = CreateParentZone();
        library.NextPick = ["a"];
        await vm.AddPhotosCommand.ExecuteAsync(null);

        await vm.RemovePhotoCommand.ExecuteAsync(vm.Photos[0]);

        library.Deleted.Should().Contain("a");
        family.Settings.PhotoIds.Should().BeEmpty();
        family.Settings.UsesPhotos.Should().BeFalse();
        vm.Photos.Should().BeEmpty();
    }

    [TestMethod]
    public async Task RemovePhoto_AsksFirst()
    {
        var (vm, family, library, messages) = CreateParentZone();
        library.NextPick = ["a"];
        await vm.AddPhotosCommand.ExecuteAsync(null);
        messages.ConfirmResult = false;

        await vm.RemovePhotoCommand.ExecuteAsync(vm.Photos[0]);

        family.Settings.PhotoIds.Should().ContainSingle();
    }

    [TestMethod]
    public void Interval_SavesTheChosenSeconds()
    {
        var (vm, family, _, _) = CreateParentZone();

        vm.PhotoIntervalIndex = 0;

        family.Settings.PhotoIntervalSeconds.Should().Be(ParentZoneViewModel.PhotoIntervals[0]);
    }

    [TestMethod]
    public void Interval_DefaultsToFiveMinutes()
    {
        var (vm, _, _, _) = CreateParentZone();

        ParentZoneViewModel.PhotoIntervals[vm.PhotoIntervalIndex].Should().Be(300);
    }

    [TestMethod]
    public async Task RemovePhoto_TheLastOne_LeavesThePhotosScene()
    {
        var (vm, family, library, _) = CreateParentZone();
        library.NextPick = ["a"];
        await vm.AddPhotosCommand.ExecuteAsync(null);
        family.Settings.SceneId = SceneCatalog.PhotosId;

        await vm.RemovePhotoCommand.ExecuteAsync(vm.Photos[0]);

        family.Settings.SceneId.Should().Be(SceneCatalog.All[0].Id);
    }

    [TestMethod]
    public void BigDay_AnotherDay_SavesTheDateAndKeepsTheHour()
    {
        var (vm, family, _, _) = CreateParentZone();
        family.Settings.UseBigDay(BigDay.ChristmasEve);
        var hour = family.Settings.ArrivalMinutes;

        vm.BigDayIndex = (int)BigDay.Custom;
        vm.CustomBigDate = new DateTimeOffset(new DateTime(2028, 1, 6));

        vm.IsCustomBigDay.Should().BeTrue();
        family.Settings.BigDay.Should().Be(BigDay.Custom);
        family.Settings.BigDate().Should().Be((1, 6));
        family.Settings.ArrivalMinutes.Should().Be(hour);
    }

    [TestMethod]
    public void BigDay_ChristmasEve_BringsItsEveningHour()
    {
        var (vm, family, _, _) = CreateParentZone();

        vm.BigDayIndex = (int)BigDay.ChristmasEve;

        family.Settings.BigDay.Should().Be(BigDay.ChristmasEve);
        vm.ArrivalTime.Should().Be(TimeSpan.FromMinutes(family.Settings.ArrivalMinutes));
        vm.ArrivalTime.Should().BeGreaterThan(TimeSpan.Zero);
    }

    [TestMethod]
    public void Bringer_IsChosenInTheGrownUpsCorner()
    {
        var (vm, family, _, _) = CreateParentZone();

        vm.BringerIndex = (int)GiftBringer.Jezisek;

        family.Settings.GiftBringer.Should().Be(GiftBringer.Jezisek);
        vm.BringerOptions.Should().HaveCount(Enum.GetValues<GiftBringer>().Length);
    }

    [TestMethod]
    public void KeepUnlocked_IsSavedForTheGate()
    {
        var (vm, family, _, _) = CreateParentZone();
        vm.KeepUnlocked.Should().BeFalse();

        vm.KeepUnlocked = true;

        family.Settings.KeepGrownUpsUnlocked.Should().BeTrue();
    }

    private static (CountdownViewModel Vm, FamilyService Family, FakeNavigation Nav, FakeGate Gate) CreateCountdown(bool isFull, params string[] photos)
    {
        FamilyService family = new(new FakeFamilyStore(), "en-US");
        FakeTicker ticker = new();
        FakePhotoLibrary library = new();
        foreach (var photo in photos)
        {
            library.Seed(photo);
            family.Settings.PhotoIds.Add(photo);
        }

        FakeFullVersion full = new(isFull);
        FakeNavigation nav = new();
        FakeGate gate = new();
        return (new CountdownViewModel(family, full, new FakeClock(new DateTime(2026, 11, 5)), ticker, new FakeStringLocalizer(), nav, new FakeDisplayMode(), new PhotoBackdrop(family, full, library, ticker), gate, new FakeSounds(), new FakeCompactOverlay(), new FakeMessages(), new FakeShakes()), family, nav, gate);
    }

    private static SceneOptionViewModel PhotosOption(CountdownViewModel vm) => vm.Scenes.Single(s => s.Id == CountdownViewModel.PhotosOptionId);

    [TestMethod]
    public void SceneMenu_MyPhotos_IsLockedInTheFreeVersion()
    {
        PhotosOption(CreateCountdown(false).Vm).IsLocked.Should().BeTrue();
        PhotosOption(CreateCountdown(true).Vm).IsLocked.Should().BeFalse();
    }

    [TestMethod]
    public async Task SceneMenu_PhotosCover_FollowsTheSlideshow()
    {
        var (vm, _, _, _) = CreateCountdown(true, "a", "b");
        vm.ViewLoaded();
        await vm.SelectSceneCommand.ExecuteAsync(PhotosOption(vm));
        var first = PhotosOption(vm).Photo;

        vm.Backdrop.Next();

        PhotosOption(vm).Photo.Should().NotBeSameAs(first).And.BeSameAs(vm.Backdrop.Photo);
    }

    [TestMethod]
    public async Task SceneMenu_Photos_WithPhotos_BecomesTheSceneAndTurnsThemOn()
    {
        var (vm, family, nav, _) = CreateCountdown(true, "a");

        await vm.SelectSceneCommand.ExecuteAsync(PhotosOption(vm));

        family.Settings.SceneId.Should().Be(SceneCatalog.PhotosId);
        family.Settings.UsesPhotos.Should().BeTrue();
        nav.Visited.Should().BeEmpty();
    }

    [TestMethod]
    public async Task SceneMenu_Photos_IsTheOnlyOneMarkedAndLocksTheToggleOn()
    {
        var (vm, _, _, _) = CreateCountdown(true, "a");
        vm.ViewLoaded();

        await vm.SelectSceneCommand.ExecuteAsync(PhotosOption(vm));

        vm.Scenes.Where(s => s.IsSelected).Select(s => s.Id).Should().Equal(SceneCatalog.PhotosId);
        vm.PhotosBehindScene.Should().BeTrue();
        vm.CanTogglePhotos.Should().BeFalse();
    }

    [TestMethod]
    public async Task PhotosToggle_On_PutsPhotosBehindTheChosenScene()
    {
        var (vm, family, _, _) = CreateCountdown(true, "a");
        family.Settings.SceneId = "globe";
        vm.ViewLoaded();

        await vm.SetPhotosBehindSceneAsync(true);

        family.Settings.UsesPhotos.Should().BeTrue();
        family.Settings.SceneId.Should().Be("globe");
        vm.PhotosBehindScene.Should().BeTrue();
        vm.Backdrop.ShowForeground.Should().BeTrue();
        vm.Scenes.Where(s => s.IsSelected).Select(s => s.Id).Should().Equal("globe");
    }

    [TestMethod]
    public async Task PhotosToggle_Off_ShowsThePaintedSceneAgain()
    {
        var (vm, family, _, _) = CreateCountdown(true, "a");
        family.Settings.UsesPhotos = true;
        vm.ViewLoaded();

        await vm.SetPhotosBehindSceneAsync(false);

        family.Settings.UsesPhotos.Should().BeFalse();
        vm.PhotosBehindScene.Should().BeFalse();
    }

    [TestMethod]
    public async Task PhotosToggle_WhileThePhotosSceneIsChosen_StaysOn()
    {
        var (vm, family, _, _) = CreateCountdown(true, "a");
        vm.ViewLoaded();
        await vm.SelectSceneCommand.ExecuteAsync(PhotosOption(vm));

        await vm.SetPhotosBehindSceneAsync(false);

        family.Settings.UsesPhotos.Should().BeTrue();
    }

    [TestMethod]
    public async Task PhotosToggle_WithNoPhotosYet_GoesToTheGrownUpsThroughTheGate()
    {
        var (vm, family, nav, gate) = CreateCountdown(true);

        await vm.SetPhotosBehindSceneAsync(true);

        gate.Asked.Should().Be(1);
        nav.Visited.Should().Contain(typeof(ParentZoneViewModel));
        family.Settings.UsesPhotos.Should().BeFalse();
    }

    [TestMethod]
    public async Task PhotosToggle_InTheFreeVersion_StaysOff()
    {
        var (vm, family, _, _) = CreateCountdown(false, "a");

        vm.PhotosNeedSetup.Should().BeTrue();
        await vm.SetPhotosBehindSceneAsync(true);

        family.Settings.UsesPhotos.Should().BeFalse();
    }

    [TestMethod]
    public async Task SceneMenu_MyPhotos_WithNoneYet_GoesToTheGrownUpsThroughTheGate()
    {
        var (vm, _, nav, gate) = CreateCountdown(true);

        await vm.SelectSceneCommand.ExecuteAsync(PhotosOption(vm));

        gate.Asked.Should().Be(1);
        nav.Visited.Should().Contain(typeof(ParentZoneViewModel));
    }

    [TestMethod]
    public async Task SceneMenu_PickingAScene_KeepsThePhotosBehindIt()
    {
        var (vm, family, _, _) = CreateCountdown(true, "a");
        family.Settings.UsesPhotos = true;
        vm.ViewLoaded();

        await vm.SelectSceneCommand.ExecuteAsync(vm.Scenes.First(s => s.Id == "globe"));

        family.Settings.UsesPhotos.Should().BeTrue();
        vm.SceneId.Should().Be("globe");
        vm.CanTogglePhotos.Should().BeTrue();
    }

    [TestMethod]
    public void FamilyDisplay_NextMovesThroughPhotosInsteadOfScenes()
    {
        FamilyService family = new(new FakeFamilyStore(), "en-US");
        FakeTicker ticker = new();
        FakePhotoLibrary library = new();
        library.Seed("a");
        library.Seed("b");
        family.Settings.PhotoIds.AddRange(["a", "b"]);
        family.Settings.UsesPhotos = true;
        FakeFullVersion full = new(true);
        PhotoBackdrop backdrop = new(family, full, library, ticker);
        DisplayViewModel vm = new(family, full, new FakeClock(new DateTime(2026, 11, 5)), ticker, new FakeStringLocalizer(), new FakeDisplayMode(), backdrop, new FakeSounds());
        var scene = vm.SceneId;

        vm.NextScene();

        backdrop.Photo.Should().BeSameAs(library.Bytes("b"));
        vm.SceneId.Should().Be(scene);
    }

    [TestMethod]
    public void FamilyDisplay_PhotosTakeOverFromSceneRotation()
    {
        FamilyService family = new(new FakeFamilyStore(), "en-US");
        FakeTicker ticker = new();
        FakePhotoLibrary library = new();
        library.Seed("a");
        family.Settings.PhotoIds.Add("a");
        family.Settings.UsesPhotos = true;
        FakeFullVersion full = new(true);
        DisplayViewModel vm = new(family, full, new FakeClock(new DateTime(2026, 11, 5)), ticker, new FakeStringLocalizer(), new FakeDisplayMode(), new PhotoBackdrop(family, full, library, ticker), new FakeSounds());
        vm.Start();
        var scene = vm.SceneId;

        for (var i = 0; i < 1800; i++)
        {
            ticker.Fire();
        }

        vm.SceneId.Should().Be(scene);
    }

    [TestMethod]
    public void SceneMenu_MyPhotos_CarriesTheCover_OtherScenesDoNot()
    {
        var vm = CreateCountdown(false, "a").Vm;

        PhotosOption(vm).Photo.Should().NotBeNull();
        vm.Scenes.Where(s => s.Id != CountdownViewModel.PhotosOptionId).Should().OnlyContain(s => s.Photo == null);
    }
}
