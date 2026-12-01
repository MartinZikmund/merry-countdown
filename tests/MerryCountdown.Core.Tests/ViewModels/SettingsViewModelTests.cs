using MerryCountdown.Core.Family;
using MerryCountdown.Core.Tests.Fakes;
using MerryCountdown.Core.ViewModels;
using FluentAssertions;

namespace MerryCountdown.Core.Tests.ViewModels;

[TestClass]
public class SettingsViewModelTests
{
    private const string WorktreeFormatKey = "WorktreeFormat";

    [TestMethod]
    public void WorktreeLabel_WhenNotInWorktree_ReturnsNull()
    {
        var viewModel = CreateViewModel(worktreeName: null);

        viewModel.WorktreeLabel.Should().BeNull();
    }

    [TestMethod]
    public void WorktreeLabel_WhenWorktreeNameIsEmpty_ReturnsNull()
    {
        var viewModel = CreateViewModel(worktreeName: string.Empty);

        viewModel.WorktreeLabel.Should().BeNull();
    }

    [TestMethod]
    public void WorktreeLabel_WhenInWorktree_IncludesTheWorktreeName()
    {
        var viewModel = CreateViewModel(
            worktreeName: "identity",
            strings: new Dictionary<string, string> { [WorktreeFormatKey] = "Worktree: {0}" });

        viewModel.WorktreeLabel.Should().Be("Worktree: identity");
    }

    [TestMethod]
    public void WorktreeLabel_WhenInWorktree_UsesTheLocalizedFormatString()
    {
        var viewModel = CreateViewModel(
            worktreeName: "identity",
            strings: new Dictionary<string, string> { [WorktreeFormatKey] = "Pracovni strom: {0}" });

        viewModel.WorktreeLabel.Should().Be("Pracovni strom: identity");
    }

    [TestMethod]
    public void KeepScreenOn_WhenToggled_IsPassedToScreenWake()
    {
        FakeScreenWake wake = new();
        var viewModel = CreateViewModel(worktreeName: null, screenWake: wake);
        viewModel.OnNavigatedTo(null);

        viewModel.KeepScreenOn = true;

        wake.KeepScreenOn.Should().BeTrue();
    }

    [TestMethod]
    public void OnNavigatedTo_ShowsTheSavedKeepScreenOn()
    {
        var viewModel = CreateViewModel(worktreeName: null, screenWake: new FakeScreenWake { KeepScreenOn = true });

        viewModel.OnNavigatedTo(null);

        viewModel.KeepScreenOn.Should().BeTrue();
    }

    [TestMethod]
    public void OnNavigatedTo_ShowsTheSavedFamilyDisplayOptions()
    {
        FamilyService family = new(new FakeFamilyStore(), "en-US");
        family.Settings.DisplayShowsFact = false;
        family.Settings.DisplayShowsWishes = true;
        var viewModel = CreateViewModel(worktreeName: null, family: family);

        viewModel.OnNavigatedTo(null);

        viewModel.DisplayShowsFact.Should().BeFalse();
        viewModel.DisplayShowsWishes.Should().BeTrue();
    }

    [TestMethod]
    public void FamilyDisplayOptions_WhenToggled_AreSaved()
    {
        FamilyService family = new(new FakeFamilyStore(), "en-US");
        var viewModel = CreateViewModel(worktreeName: null, family: family);
        viewModel.OnNavigatedTo(null);

        viewModel.DisplayShowsFact = false;
        viewModel.DisplayShowsWishes = true;

        family.Settings.DisplayShowsFact.Should().BeFalse();
        family.Settings.DisplayShowsWishes.Should().BeTrue();
    }

    [TestMethod]
    public async Task OpenGitHubCommand_WhenGatePasses_LaunchesTheRepository()
    {
        FakeLauncher launcher = new();
        var viewModel = CreateViewModel(worktreeName: null, launcher: launcher);

        await viewModel.OpenGitHubCommand.ExecuteAsync(null);

        launcher.Launched.Should().ContainSingle()
            .Which.Should().Be(new Uri("https://github.com/MartinZikmund/merry-countdown"));
    }

    [TestMethod]
    public async Task OpenGitHubCommand_WhenGateFails_DoesNotLaunch()
    {
        FakeLauncher launcher = new();
        FakeGate gate = new(passes: false);
        var viewModel = CreateViewModel(worktreeName: null, gate: gate, launcher: launcher);

        await viewModel.OpenGitHubCommand.ExecuteAsync(null);

        gate.Asked.Should().Be(1);
        launcher.Launched.Should().BeEmpty();
    }

    private static SettingsViewModel CreateViewModel(
        string? worktreeName,
        IDictionary<string, string>? strings = null,
        FakeScreenWake? screenWake = null,
        FamilyService? family = null,
        FakeGate? gate = null,
        FakeLauncher? launcher = null) =>
        new(
            new FakeStringLocalizer(strings),
            new FakeAppPreferences(),
            new FakeThemeManager(),
            new FakePreferences(),
            new FakeApplication { WorktreeName = worktreeName },
            family ?? new FamilyService(new FakeFamilyStore(), "en-US"),
            gate ?? new FakeGate(),
            new FakeNavigation(),
            new FakeDisplayMode(),
            launcher ?? new FakeLauncher(),
            screenWake ?? new FakeScreenWake());
}
