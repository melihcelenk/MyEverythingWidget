using System.Diagnostics;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.UIA3;
using MyEverythingWidget.UiTests.Infrastructure;
using Wait = MyEverythingWidget.UiTests.Infrastructure.Wait;

namespace MyEverythingWidget.UiTests;

/// <summary>
/// MEW-5: My Everything Widget as the widget family hub with Task Timer Widget as a member. Both MSIX packages must be
/// installed (the sandbox runner installs them and sets <see cref="AppUserModelIdVariable"/> and
/// <see cref="MemberUserModelIdVariable"/>); elsewhere the tests are skipped.
/// </summary>
public sealed class WidgetFamilyTests
{
    private const string AppUserModelIdVariable = "MEW_APP_AUMID";
    private const string MemberUserModelIdVariable = "MEW_MEMBER_AUMID";
    private const string MemberPackageVariable = "MEW_MEMBER_MSIX";
    private const string MemberName = "Task Timer Widget";
    private const string MemberProcess = "TaskTimerWidget";

    /// <summary>The member looks for the hub every 2 seconds; this leaves room for a slow sandbox.</summary>
    private static readonly TimeSpan HubNoticed = TimeSpan.FromSeconds(15);

    private static (string Hub, string Member) Packages()
    {
        var hub = Environment.GetEnvironmentVariable(AppUserModelIdVariable);
        var member = Environment.GetEnvironmentVariable(MemberUserModelIdVariable);
        Assert.SkipWhen(
            string.IsNullOrWhiteSpace(hub) || string.IsNullOrWhiteSpace(member),
            "The hub and member MSIX packages are not installed here.");
        return (hub!, member!);
    }

    /// <summary>
    /// The packaged hub keeps its settings in the package folder, shared with <see cref="PackagedAppTests"/>; these
    /// tests leave it in compact mode, so its settings are removed afterwards.
    /// </summary>
    private static void ResetHubSettings(string hubUserModelId)
    {
        var settings = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Packages", hubUserModelId.Split('!')[0], "LocalState", "settings.json");
        foreach (var process in Process.GetProcessesByName("MyEverythingWidget"))
        {
            process.Kill();
            process.WaitForExit(5000);
        }

        File.Delete(settings);
    }

    private static void StopMember()
    {
        foreach (var process in Process.GetProcessesByName(MemberProcess))
        {
            process.Kill();
            process.WaitForExit(5000);
        }
    }

    private static Window LaunchMember(string appUserModelId, UIA3Automation automation)
    {
        var member = FlaUI.Core.Application.LaunchStoreApp(appUserModelId);
        return member.GetMainWindow(automation, TimeSpan.FromSeconds(30))
            ?? throw new TimeoutException("Task Timer Widget did not show its window.");
    }

    private static AutomationElement EnterCompactMode(AppSession hub)
    {
        if (hub.TryFind("CompactIcon") is not { IsOffscreen: false })
        {
            RealMouse.Click(hub.Find("CompactButton").BoundingRectangle.Center());
        }

        var icon = Wait.ForElement(() => hub.TryFind("CompactIcon"));
        GridDriver.WaitForUi();
        return icon;
    }

    /// <summary>Moves the compact icon so that its left edge is at <paramref name="left"/> and it is centred vertically.</summary>
    private static void MoveIconTo(AppSession hub, int left)
    {
        var workArea = Win32.WorkAreaOf(hub.WindowHandle);
        var bounds = Win32.GetBounds(hub.WindowHandle);
        Win32.MoveTo(hub.WindowHandle, left, workArea.Top + ((workArea.Height - (bounds.Bottom - bounds.Top)) / 2));
        GridDriver.WaitForUi();
    }

    private static nint WaitForMemberWindow()
    {
        nint handle = 0;
        Assert.True(
            Wait.Until(
                () => (handle = Process.GetProcessesByName(MemberProcess).Select(process => process.MainWindowHandle).FirstOrDefault(window => window != 0)) != 0,
                TimeSpan.FromSeconds(30)),
            "Task Timer Widget did not open.");
        return handle;
    }

    private static bool Inside(System.Drawing.Rectangle area, System.Drawing.Rectangle bounds) =>
        bounds.Left >= area.Left && bounds.Top >= area.Top && bounds.Right <= area.Right && bounds.Bottom <= area.Bottom;

    [Fact]
    public void Member_LeavesTheTaskbarWhileTheHubRuns_OpensNextToItsIcon_AndComesBackWhenTheHubCrashes()
    {
        var (hubId, memberId) = Packages();
        StopMember();
        using var automation = new UIA3Automation();
        try
        {
            // Alone, the member has its own taskbar button (this also shows the taskbar is readable here).
            var memberWindow = LaunchMember(memberId, automation);
            Assert.True(
                Wait.Until(() => Taskbar.HasButtonFor(MemberName), TimeSpan.FromSeconds(10)),
                "Task Timer Widget alone should be on the taskbar. Buttons: " + string.Join(" | ", Taskbar.ButtonNames()));

            using var hub = AppSession.LaunchPackaged(hubId);
            Assert.True(
                Wait.Until(() => !Taskbar.HasButtonFor(MemberName), HubNoticed),
                "With the hub running, Task Timer Widget should leave the taskbar. Buttons: " + string.Join(" | ", Taskbar.ButtonNames()));

            // Right-click on the compact icon shows the member on its preferred side; clicking it places it there.
            var icon = EnterCompactMode(hub);
            var workArea = Win32.WorkAreaOf(hub.WindowHandle);
            MoveIconTo(hub, workArea.Left + (workArea.Width / 2));
            RealMouse.RightClick(icon.BoundingRectangle.Center());
            var slot = Wait.ForElement(() => hub.FindInPopups("FamilySlot_Right"));
            Artifacts.CaptureScreen("family-menu");
            Assert.Equal(MemberName, slot.Name);
            RealMouse.Click(slot.BoundingRectangle.Center());

            var iconBounds = Win32.GetBounds(hub.WindowHandle);
            var memberHandle = memberWindow.Properties.NativeWindowHandle.Value;
            Assert.True(
                Wait.Until(() =>
                {
                    var placed = Win32.GetBounds(memberHandle);
                    return placed.Left >= iconBounds.Right && placed.Left - iconBounds.Right <= 40;
                }, TimeSpan.FromSeconds(10)),
                $"Task Timer Widget should open right of the icon {iconBounds.Left},{iconBounds.Top}-{iconBounds.Right},{iconBounds.Bottom}; it is at {Win32.GetBounds(memberHandle).Left},{Win32.GetBounds(memberHandle).Top}.");
            Artifacts.CaptureScreen("family-member-placed");

            // Faz 4: dragging the icon moves the member along.
            var start = Win32.GetBounds(hub.WindowHandle);
            RealMouse.MoveTo(new System.Drawing.Point(start.Left + 32, start.Top + 32));
            RealMouse.LeftDown();
            for (var step = 1; step <= 10; step++)
            {
                RealMouse.MoveTo(new System.Drawing.Point(start.Left + 32 - (step * 20), start.Top + 32 + (step * 10)));
                Thread.Sleep(30);
            }

            RealMouse.LeftUp();
            var moved = Win32.GetBounds(hub.WindowHandle);
            Assert.True(moved.Left < start.Left, "The drag should have moved the icon.");
            Assert.True(
                Wait.Until(() =>
                {
                    var placed = Win32.GetBounds(memberHandle);
                    return placed.Left >= moved.Right && placed.Left - moved.Right <= 40;
                }, TimeSpan.FromSeconds(10)),
                $"Task Timer Widget should follow the icon to {moved.Right}; it is at {Win32.GetBounds(memberHandle).Left}.");

            // S04 → A: the hub crashing leaves the member open, back on the taskbar.
            Process.GetProcessById(hub.ProcessId).Kill();
            Assert.True(
                Wait.Until(() => Taskbar.HasButtonFor(MemberName), HubNoticed),
                "After the hub is gone, Task Timer Widget should be back on the taskbar. Buttons: " + string.Join(" | ", Taskbar.ButtonNames()));
            Assert.True(Win32.IsVisible(memberHandle), "Task Timer Widget should stay open.");
        }
        finally
        {
            StopMember();
            ResetHubSettings(hubId);
        }
    }

    [Fact]
    public void SecondStartOfTheMember_DoesNotOpenASecondWindow()
    {
        var (_, memberId) = Packages();
        StopMember();
        using var automation = new UIA3Automation();
        try
        {
            LaunchMember(memberId, automation);
            Process.Start(new ProcessStartInfo("explorer.exe", $"shell:AppsFolder\\{memberId}") { UseShellExecute = false });

            // The second start hands its activation to the running one and exits.
            Thread.Sleep(TimeSpan.FromSeconds(2));
            Assert.True(
                Wait.Until(() => Process.GetProcessesByName(MemberProcess).Length == 1, TimeSpan.FromSeconds(20)),
                $"A second start should not stay open; {Process.GetProcessesByName(MemberProcess).Length} processes run.");
        }
        finally
        {
            StopMember();
        }
    }

    [Fact]
    public void IconAtTheRightEdgeOfTheScreen_ShowsTheMenuOnTheScreen_AndOpensTheMemberOnTheLeft()
    {
        var (hubId, _) = Packages();
        StopMember();
        try
        {
            using var hub = AppSession.LaunchPackaged(hubId);
            var icon = EnterCompactMode(hub);
            var workArea = Win32.WorkAreaOf(hub.WindowHandle);
            var iconBounds = Win32.GetBounds(hub.WindowHandle);
            MoveIconTo(hub, workArea.Right - (iconBounds.Right - iconBounds.Left) - 4);

            RealMouse.RightClick(icon.BoundingRectangle.Center());
            var slot = Wait.ForElement(() => hub.FindInPopups("FamilySlot_Right"));
            GridDriver.WaitForUi();
            Artifacts.CaptureScreen("family-menu-at-edge");
            Assert.True(Inside(workArea, slot.BoundingRectangle), $"The menu should stay on the screen {workArea}; it is at {slot.BoundingRectangle}.");

            RealMouse.Click(slot.BoundingRectangle.Center());
            var member = WaitForMemberWindow();
            var placedIcon = Win32.GetBounds(hub.WindowHandle);
            Assert.True(
                Wait.Until(() => Win32.GetBounds(member).Right <= placedIcon.Left + 16, TimeSpan.FromSeconds(10)),
                $"With no room on the right, Task Timer Widget should open left of the icon at {placedIcon.Left}; it ends at {Win32.GetBounds(member).Right}.");
        }
        finally
        {
            StopMember();
            ResetHubSettings(hubId);
        }
    }

    private static void RunPowerShell(string command)
    {
        var start = new ProcessStartInfo("powershell.exe") { UseShellExecute = false, CreateNoWindow = true };
        foreach (var argument in new[] { "-NoProfile", "-Command", command })
        {
            start.ArgumentList.Add(argument);
        }

        using var process = Process.Start(start) ?? throw new InvalidOperationException("PowerShell did not start.");
        process.WaitForExit();
        Assert.True(process.ExitCode == 0, $"PowerShell failed: {command}");
    }

    [Fact]
    public void FamilyWidgetThatIsNotInstalled_IsOfferedForDownload()
    {
        var package = Environment.GetEnvironmentVariable(MemberPackageVariable);
        Assert.SkipWhen(string.IsNullOrWhiteSpace(package), "The member MSIX package is not available here.");
        StopMember();

        // Task Timer Widget is taken away for this test and put back afterwards.
        RunPowerShell("Get-AppxPackage -Name MelihCelenk.TaskTimerWidget | Remove-AppxPackage");
        try
        {
            ShowsTheDownloadOffer();
        }
        finally
        {
            RunPowerShell($"Add-AppxPackage -AllowUnsigned -Path '{package}'");
        }
    }

    private static void ShowsTheDownloadOffer()
    {
        using var data = new AppDataFolder();
        StateFiles.Seed(data, new Dictionary<string, MyEverythingWidget.Core.Grid.GridPlacement>());
        using var hub = AppSession.Launch(data);
        var icon = EnterCompactMode(hub);
        var workArea = Win32.WorkAreaOf(hub.WindowHandle);
        MoveIconTo(hub, workArea.Left + (workArea.Width / 2));

        RealMouse.RightClick(icon.BoundingRectangle.Center());
        var download = Wait.ForElement(() => hub.FindInPopups("FamilyGet_tasktimer"));
        GridDriver.WaitForUi();
        Artifacts.CaptureScreen("family-menu-download");

        // T16: the notice stays, with a button that leads to the download.
        Assert.Equal("Get " + MemberName, download.Name);
        Assert.NotNull(hub.FindInPopups("FamilyEmpty"));
        Assert.Null(hub.FindInPopups("FamilySlot_Right") is { IsOffscreen: false } slot ? slot : null);
    }

    private static bool Overlap(Win32.Rect first, Win32.Rect second) =>
        first.Left < second.Right && second.Left < first.Right && first.Top < second.Bottom && second.Top < first.Bottom;

    [Fact]
    public void OpeningTheWidget_MovesTheMemberBesideIt_AndClosingItBringsTheMemberBackToTheIcon()
    {
        // S06 → A: the opened widget must not end up under the family widget next to the icon.
        var (hubId, _) = Packages();
        StopMember();
        try
        {
            using var hub = AppSession.LaunchPackaged(hubId);
            var icon = EnterCompactMode(hub);
            var workArea = Win32.WorkAreaOf(hub.WindowHandle);
            MoveIconTo(hub, workArea.Left + 40);
            RealMouse.RightClick(icon.BoundingRectangle.Center());
            RealMouse.Click(Wait.ForElement(() => hub.FindInPopups("FamilySlot_Right")).BoundingRectangle.Center());
            var member = WaitForMemberWindow();
            var iconBounds = Win32.GetBounds(hub.WindowHandle);
            Assert.True(Wait.Until(() => Win32.GetBounds(member).Left >= iconBounds.Right, TimeSpan.FromSeconds(10)), "Task Timer Widget should first sit right of the icon.");

            RealMouse.Click(hub.Find("CompactIcon").BoundingRectangle.Center());
            Wait.ForElement(() => hub.TryFind("WidgetGrid"));
            GridDriver.WaitForUi();
            var widget = Win32.GetBounds(hub.WindowHandle);
            var moved = Wait.Until(() => !Overlap(widget, Win32.GetBounds(member)), TimeSpan.FromSeconds(10));
            Artifacts.CaptureScreen("family-widget-opened");
            Assert.True(moved, $"Task Timer Widget should move beside the opened widget {widget.Left},{widget.Top}-{widget.Right},{widget.Bottom}; it is at {Win32.GetBounds(member).Left},{Win32.GetBounds(member).Top}.");
            Assert.Equal(hub.WindowHandle, Win32.ForegroundWindow());

            RealMouse.Click(hub.Find("CompactButton").BoundingRectangle.Center());
            Wait.ForElement(() => hub.TryFind("CompactIcon"));
            var back = Win32.GetBounds(hub.WindowHandle);
            Assert.True(
                Wait.Until(() => Win32.GetBounds(member).Left >= back.Right && Win32.GetBounds(member).Left - back.Right <= 40, TimeSpan.FromSeconds(10)),
                $"Task Timer Widget should come back next to the icon at {back.Right}; it is at {Win32.GetBounds(member).Left}.");
        }
        finally
        {
            StopMember();
            ResetHubSettings(hubId);
        }
    }

    [Fact]
    public void MinimizedMember_IsOnTheTaskbar_AndOpensNextToTheIconFromTheMenu()
    {
        // S07 → B: a minimized family widget is never lost, and opening it from the hub places it next to the icon.
        var (hubId, _) = Packages();
        StopMember();
        try
        {
            using var hub = AppSession.LaunchPackaged(hubId);
            var icon = EnterCompactMode(hub);
            var workArea = Win32.WorkAreaOf(hub.WindowHandle);
            MoveIconTo(hub, workArea.Left + (workArea.Width / 2));
            RealMouse.RightClick(icon.BoundingRectangle.Center());
            RealMouse.Click(Wait.ForElement(() => hub.FindInPopups("FamilySlot_Right")).BoundingRectangle.Center());
            var member = WaitForMemberWindow();
            Assert.True(Wait.Until(() => !Taskbar.HasButtonFor(MemberName), HubNoticed), "Task Timer Widget should leave the taskbar first.");

            // Minimized somewhere else, as the user's own minimize button would.
            Win32.MoveTo(member, workArea.Left + 20, workArea.Top + 20);
            Win32.Minimize(member);
            Assert.True(
                Wait.Until(() => Taskbar.HasButtonFor(MemberName), TimeSpan.FromSeconds(10)),
                "A minimized Task Timer Widget should be on the taskbar. Buttons: " + string.Join(" | ", Taskbar.ButtonNames()));

            RealMouse.RightClick(icon.BoundingRectangle.Center());
            RealMouse.Click(Wait.ForElement(() => hub.FindInPopups("FamilySlot_Right")).BoundingRectangle.Center());
            var iconBounds = Win32.GetBounds(hub.WindowHandle);
            Assert.True(
                Wait.Until(() => !Win32.IsMinimized(member) && Win32.GetBounds(member).Left >= iconBounds.Right && Win32.GetBounds(member).Left - iconBounds.Right <= 40, TimeSpan.FromSeconds(10)),
                $"Task Timer Widget should open next to the icon at {iconBounds.Right}; it is at {Win32.GetBounds(member).Left} (minimized: {Win32.IsMinimized(member)}).");
            Assert.True(
                Wait.Until(() => !Taskbar.HasButtonFor(MemberName), TimeSpan.FromSeconds(10)),
                "Opened again, Task Timer Widget should leave the taskbar. Buttons: " + string.Join(" | ", Taskbar.ButtonNames()));
        }
        finally
        {
            StopMember();
            ResetHubSettings(hubId);
        }
    }

    [Fact]
    public void MenuOpenedAgain_IsAboveTheMemberOpenedNextToTheIcon()
    {
        // S10 → A: with Task Timer Widget open next to the icon, the menu still opens on top of it.
        var (hubId, _) = Packages();
        StopMember();
        try
        {
            using var hub = AppSession.LaunchPackaged(hubId);
            var icon = EnterCompactMode(hub);
            var workArea = Win32.WorkAreaOf(hub.WindowHandle);
            MoveIconTo(hub, workArea.Left + (workArea.Width / 2));
            RealMouse.RightClick(icon.BoundingRectangle.Center());
            RealMouse.Click(Wait.ForElement(() => hub.FindInPopups("FamilySlot_Right")).BoundingRectangle.Center());
            var member = WaitForMemberWindow();
            var iconBounds = Win32.GetBounds(hub.WindowHandle);
            Assert.True(Wait.Until(() => Win32.GetBounds(member).Left >= iconBounds.Right, TimeSpan.FromSeconds(10)), "Task Timer Widget should open next to the icon.");
            GridDriver.WaitForUi();

            // Each round: open the menu, check it is on top, then use it to bring Task Timer Widget to the front.
            // Round 2: the member came to the front while MEW stayed active. Rounds 3 and 4: the user worked in
            // Task Timer Widget first, so it is the active window when the icon is right-clicked.
            for (var round = 1; round <= 4; round++)
            {
                if (round >= 3)
                {
                    var bounds = Win32.GetBounds(member);
                    RealMouse.Click(new System.Drawing.Point((bounds.Left + bounds.Right) / 2, (bounds.Top + bounds.Bottom) / 2));
                    Assert.True(Wait.Until(() => Win32.ForegroundWindow() == member, TimeSpan.FromSeconds(10)), $"Round {round}: clicking Task Timer Widget should make it the active window.");
                    GridDriver.WaitForUi();
                }

                RealMouse.RightClick(icon.BoundingRectangle.Center());
                var slot = Wait.ForElement(() => hub.FindInPopups("FamilySlot_Right"));
                GridDriver.WaitForUi();
                Artifacts.CaptureScreen($"family-menu-over-member-{round}");

                var slotCenter = slot.BoundingRectangle.Center();
                var memberBounds = Win32.GetBounds(member);
                Assert.True(slotCenter.X >= memberBounds.Left && slotCenter.X < memberBounds.Right && slotCenter.Y >= memberBounds.Top && slotCenter.Y < memberBounds.Bottom, "The slot should overlap Task Timer Widget, or the check proves nothing.");
                Assert.True(hub.ProcessId == Win32.ProcessAt(slotCenter), $"Round {round}: the menu should be above Task Timer Widget. On top there: {Win32.DescribeAt(slotCenter)}");

                RealMouse.Click(slotCenter);
                Assert.True(Wait.Until(() => Win32.ProcessAt(slotCenter) == Win32.ProcessOf(member), TimeSpan.FromSeconds(10)), $"Round {round}: Task Timer Widget should come to the front.");
                GridDriver.WaitForUi();
            }
        }
        finally
        {
            StopMember();
            ResetHubSettings(hubId);
        }
    }

    [Fact]
    public void MenuInDarkTheme_HidesTheMemberBehindIt()
    {
        // 6.8 (T49): in the dark theme the menu button was nearly see-through, so Task Timer Widget under it showed
        // through and the menu looked as if it lay behind. Over the member, the button must be dark and solid.
        var (hubId, _) = Packages();
        StopMember();
        ResetHubSettings(hubId);
        WriteHubSettings(hubId, """{ "theme": "Dark" }""");
        try
        {
            using var hub = AppSession.LaunchPackaged(hubId);
            var icon = EnterCompactMode(hub);
            var workArea = Win32.WorkAreaOf(hub.WindowHandle);
            MoveIconTo(hub, workArea.Left + (workArea.Width / 2));
            RealMouse.RightClick(icon.BoundingRectangle.Center());
            RealMouse.Click(Wait.ForElement(() => hub.FindInPopups("FamilySlot_Right")).BoundingRectangle.Center());
            var member = WaitForMemberWindow();
            var iconBounds = Win32.GetBounds(hub.WindowHandle);
            Assert.True(Wait.Until(() => Win32.GetBounds(member).Left >= iconBounds.Right, TimeSpan.FromSeconds(10)), "Task Timer Widget should open next to the icon.");
            GridDriver.WaitForUi();

            RealMouse.RightClick(icon.BoundingRectangle.Center());
            var slot = Wait.ForElement(() => hub.FindInPopups("FamilySlot_Right")).BoundingRectangle;
            RealMouse.MoveTo(new System.Drawing.Point(iconBounds.Left - 40, iconBounds.Top - 40));
            GridDriver.WaitForUi();
            Artifacts.CaptureScreen("family-menu-dark");

            // A row inside the button's top padding, above its text, where the button lies over the member.
            var memberLeft = Win32.GetBounds(member).Left;
            var row = slot.Top + 4;
            using var screen = Capture.Screen().Bitmap;
            var samples = Enumerable.Range(Math.Max(slot.Left, memberLeft) + 10, Math.Max(1, slot.Right - Math.Max(slot.Left, memberLeft) - 20))
                .Select(x => screen.GetPixel(x, row))
                .ToList();
            var brightness = samples.Average(colour => colour.GetBrightness());
            Assert.True(brightness < 0.4, $"The menu button over Task Timer Widget should be dark and solid; its brightness is {brightness:0.00}.");
        }
        finally
        {
            StopMember();
            ResetHubSettings(hubId);
        }
    }

    private static void WriteHubSettings(string hubUserModelId, string json)
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Packages", hubUserModelId.Split('!')[0], "LocalState");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "settings.json"), json);
    }
}
