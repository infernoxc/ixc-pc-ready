# Taskbar

[All pages](README.md) | [Download](https://github.com/infernoxc/ixc-pc-ready/releases/latest)

Changes the taskbar settings that Windows itself has, one by one or as a ready-made style.

**What it does not do:** It does not inject anything into Explorer or replace system files, so it cannot move the taskbar to the top or bring back the old Start menu.

**How to undo:** Reset on a setting, a section, or Reset all taskbar changes.

## On this page

**Buttons:** [Restart taskbar](#btn-tbrestart), [Open StartAllBack settings](#btn-startallback)

**Ready-made styles:** [Windows 11 style](#tbstyle-windows-11), [Classic style](#tbstyle-classic), [Clean style](#tbstyle-clean), [Gaming style](#tbstyle-gaming)

**Taskbar settings:** [Icon position](#tb-align), [Search](#tb-search), [Task view button](#tb-taskview), [Hide the taskbar automatically](#tb-autohide), [Group the buttons of one app](#tb-combine), [Unread badges on buttons](#tb-badges), [Flashing buttons](#tb-flash), [End task in the right-click menu](#tb-endtask), [Taskbar animations](#tb-animations), [Seconds in the clock](#tb-seconds), [Show desktop corner](#tb-desktopcorner), [Taskbar on every screen](#tb-monitors), [Where app buttons appear](#tb-monitorapps), [Taskbar and Start colour](#tb-colour), [Accent colour on the taskbar](#tb-accent), [See-through effects](#tb-transparency)

[The code that makes the changes](#code)

## Buttons

<a name="btn-tbrestart"></a>
### Restart taskbar

Closes Explorer so Windows starts it again and every taskbar setting is read fresh.

- **Does not:** Does not restart the PC or close your apps and games. Open File Explorer windows close.
- **Undo:** Nothing to undo.

[See the code that applies and undoes this](#code)

<a name="btn-startallback"></a>
### Open StartAllBack settings

Opens the settings window of StartAllBack, a separate program already on this PC.

- **Does not:** This app does not change StartAllBack's own settings, install it or license it.
- **Undo:** Nothing to undo.

[See the code that applies and undoes this](#code)

## Ready-made styles

<a name="tbstyle-windows-11"></a>
### Windows 11 style

Centred icons, search box, one button per app: how Windows 11 comes.

- **Does not:** Settings that are not part of this style stay as they are.
- **Undo:** Reset all taskbar changes.

**Exactly what changes on your PC**

```
Icon position = Centre
Search = Search box
Task view button = Show
Group the buttons of one app = Always
Unread badges on buttons = On
Flashing buttons = On
Seconds in the clock = Off
Show desktop corner = On
Hide the taskbar automatically = Off
```

[See the code that applies and undoes this](#code)

<a name="tbstyle-classic"></a>
### Classic style

Icons on the left, a button for every window, clock with seconds.

- **Does not:** Settings that are not part of this style stay as they are.
- **Undo:** Reset all taskbar changes.

**Exactly what changes on your PC**

```
Icon position = Left
Search = Icon only
Task view button = Show
Group the buttons of one app = Never
Unread badges on buttons = On
Flashing buttons = On
Seconds in the clock = On
Show desktop corner = On
Hide the taskbar automatically = Off
```

[See the code that applies and undoes this](#code)

<a name="tbstyle-clean"></a>
### Clean style

Centred and quiet: no search, no Task view, no badges.

- **Does not:** Settings that are not part of this style stay as they are.
- **Undo:** Reset all taskbar changes.

**Exactly what changes on your PC**

```
Icon position = Centre
Search = Hidden
Task view button = Hide
Group the buttons of one app = Always
Unread badges on buttons = Off
Flashing buttons = On
Seconds in the clock = Off
Show desktop corner = On
```

[See the code that applies and undoes this](#code)

<a name="tbstyle-gaming"></a>
### Gaming style

Left, no search or Task view, nothing flashing during a match, End task on right-click.

- **Does not:** Settings that are not part of this style stay as they are.
- **Undo:** Reset all taskbar changes.

**Exactly what changes on your PC**

```
Icon position = Left
Search = Hidden
Task view button = Hide
Group the buttons of one app = When full
Unread badges on buttons = Off
Flashing buttons = Off
End task in the right-click menu = On
```

[See the code that applies and undoes this](#code)

## Taskbar settings

<a name="tb-align"></a>
### Icon position

Where Start and your app icons sit.

- **Does not:** Does not move the taskbar to another edge of the screen. Windows 11 only.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced
    TaskbarAl (DWORD): 0 = Left, 1 = Centre
```

Declared in [Feature_Taskbar.cs, line 37](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L37):

```csharp
Item("align", "Layout", "Icon position", "Where Start and your app icons sit.", Adv, "TaskbarAl", 1, 22000, new[] { "Left", "Centre" }, new[] { 0, 1 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-search"></a>
### Search

The search box next to Start.

- **Does not:** Search still works from Start and with Win+S.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Search
    SearchboxTaskbarMode (DWORD): 0 = Hidden, 1 = Icon only, 2 = Search box
```

Declared in [Feature_Taskbar.cs, line 38](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L38):

```csharp
Item("search", "Layout", "Search", "The search box next to Start.", @"Software\Microsoft\Windows\CurrentVersion\Search", "SearchboxTaskbarMode", 2, 0, new[] { "Hidden", "Icon only", "Search box" }, new[] { 0, 1, 2 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-taskview"></a>
### Task view button

The button that shows all open windows and desktops.

- **Does not:** Win+Tab still works.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced
    ShowTaskViewButton (DWORD): 0 = Hide, 1 = Show
```

Declared in [Feature_Taskbar.cs, line 39](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L39):

```csharp
Item("taskview", "Layout", "Task view button", "The button that shows all open windows and desktops.", Adv, "ShowTaskViewButton", 1, 0, new[] { "Hide", "Show" }, new[] { 0, 1 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-autohide"></a>
### Hide the taskbar automatically

It slides away until you move the pointer to the screen edge.

- **Does not:** Does not remove the taskbar.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
The Windows taskbar call SHAppBarMessage(ABM_SETSTATE) with ABS_AUTOHIDE.
```

Declared in [Feature_Taskbar.cs, line 40](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L40):

```csharp
new TbItem { Id = "autohide", Group = "Layout", Title = "Hide the taskbar automatically", Detail = "It slides away until you move the pointer to the screen edge.", AutoHide = true, Labels = new[] { "Off", "On" }, Values = new[] { 0, 1 }, Default = 0 },
```

[See the code that applies and undoes this](#code)

<a name="tb-combine"></a>
### Group the buttons of one app

Whether several windows of an app share one button.

- **Does not:** Does not close or reorder windows. Needs Windows 11 version 22H2 or newer with this option.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced
    TaskbarGlomLevel (DWORD): 0 = Always, 1 = When full, 2 = Never
```

Declared in [Feature_Taskbar.cs, line 42](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L42):

```csharp
Item("combine", "Buttons", "Group the buttons of one app", "Whether several windows of an app share one button.", Adv, "TaskbarGlomLevel", 0, 22621, new[] { "Always", "When full", "Never" }, new[] { 0, 1, 2 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-badges"></a>
### Unread badges on buttons

The small counters, for example on chat apps.

- **Does not:** Does not turn off notifications.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced
    TaskbarBadges (DWORD): 0 = Off, 1 = On
```

Declared in [Feature_Taskbar.cs, line 43](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L43):

```csharp
Item("badges", "Buttons", "Unread badges on buttons", "The small counters, for example on chat apps.", Adv, "TaskbarBadges", 1, 0, new[] { "Off", "On" }, new[] { 0, 1 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-flash"></a>
### Flashing buttons

An app may flash its button to ask for attention.

- **Does not:** Does not turn off notifications or sounds.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced
    TaskbarFlashing (DWORD): 0 = Off, 1 = On
```

Declared in [Feature_Taskbar.cs, line 44](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L44):

```csharp
Item("flash", "Buttons", "Flashing buttons", "An app may flash its button to ask for attention.", Adv, "TaskbarFlashing", 1, 22000, new[] { "Off", "On" }, new[] { 0, 1 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-endtask"></a>
### End task in the right-click menu

Close a frozen app straight from its taskbar button.

- **Does not:** Ending a task loses unsaved work in that app. Needs a recent Windows 11.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced\TaskbarDeveloperSettings
    TaskbarEndTask (DWORD): 0 = Off, 1 = On
```

Declared in [Feature_Taskbar.cs, line 45](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L45):

```csharp
Item("endtask", "Buttons", "End task in the right-click menu", "Close a frozen app straight from its taskbar button.", Adv + @"\TaskbarDeveloperSettings", "TaskbarEndTask", 0, 22631, new[] { "Off", "On" }, new[] { 0, 1 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-animations"></a>
### Taskbar animations

The small movements when buttons open and close.

- **Does not:** No measurable FPS change.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced
    TaskbarAnimations (DWORD): 0 = Off, 1 = On
```

Declared in [Feature_Taskbar.cs, line 46](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L46):

```csharp
Item("animations", "Buttons", "Taskbar animations", "The small movements when buttons open and close.", Adv, "TaskbarAnimations", 1, 0, new[] { "Off", "On" }, new[] { 0, 1 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-seconds"></a>
### Seconds in the clock

Shows 12:30:45 instead of 12:30. Uses a little more power.

- **Does not:** Does not change the time or date format.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced
    ShowSecondsInSystemClock (DWORD): 0 = Off, 1 = On
```

Declared in [Feature_Taskbar.cs, line 48](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L48):

```csharp
Item("seconds", "Clock and corner", "Seconds in the clock", "Shows 12:30:45 instead of 12:30. Uses a little more power.", Adv, "ShowSecondsInSystemClock", 0, 22621, new[] { "Off", "On" }, new[] { 0, 1 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-desktopcorner"></a>
### Show desktop corner

Click the far corner of the taskbar to see the desktop.

- **Does not:** Win+D still works.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced
    TaskbarSd (DWORD): 0 = Off, 1 = On
```

Declared in [Feature_Taskbar.cs, line 49](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L49):

```csharp
Item("desktopcorner", "Clock and corner", "Show desktop corner", "Click the far corner of the taskbar to see the desktop.", Adv, "TaskbarSd", 1, 22000, new[] { "Off", "On" }, new[] { 0, 1 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-monitors"></a>
### Taskbar on every screen

A taskbar on your other monitors too.

- **Does not:** Does nothing with one screen.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced
    MMTaskbarEnabled (DWORD): 0 = Main only, 1 = Every screen
```

Declared in [Feature_Taskbar.cs, line 51](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L51):

```csharp
Item("monitors", "Second screen", "Taskbar on every screen", "A taskbar on your other monitors too.", Adv, "MMTaskbarEnabled", 1, 0, new[] { "Main only", "Every screen" }, new[] { 0, 1 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-monitorapps"></a>
### Where app buttons appear

With a taskbar on every screen.

- **Does not:** Does nothing with one screen, or with Main only.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced
    MMTaskbarMode (DWORD): 0 = All taskbars, 1 = Main and its screen, 2 = Its screen only
```

Declared in [Feature_Taskbar.cs, line 52](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L52):

```csharp
Item("monitorapps", "Second screen", "Where app buttons appear", "With a taskbar on every screen.", Adv, "MMTaskbarMode", 0, 0, new[] { "All taskbars", "Main and its screen", "Its screen only" }, new[] { 0, 1, 2 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-colour"></a>
### Taskbar and Start colour

Windows mode: changes the taskbar and Start, not your apps.

- **Does not:** Does not change the colour of your apps.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize
    SystemUsesLightTheme (DWORD): 0 = Dark, 1 = Light
```

Declared in [Feature_Taskbar.cs, line 54](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L54):

```csharp
Item("colour", "Colour", "Taskbar and Start colour", "Windows mode: changes the taskbar and Start, not your apps.", Themes, "SystemUsesLightTheme", 1, 0, new[] { "Dark", "Light" }, new[] { 0, 1 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-accent"></a>
### Accent colour on the taskbar

Paints the taskbar in your Windows accent colour. Needs the dark colour.

- **Does not:** Does not pick the accent colour itself; choose that in Windows Settings.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize
    ColorPrevalence (DWORD): 0 = Off, 1 = On
```

Declared in [Feature_Taskbar.cs, line 55](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L55):

```csharp
Item("accent", "Colour", "Accent colour on the taskbar", "Paints the taskbar in your Windows accent colour. Needs the dark colour.", Themes, "ColorPrevalence", 0, 0, new[] { "Off", "On" }, new[] { 0, 1 }),
```

[See the code that applies and undoes this](#code)

<a name="tb-transparency"></a>
### See-through effects

Transparency of the taskbar, Start and menus.

- **Does not:** Also affects menus and Start. No real FPS change.
- **Undo:** Reset writes back the value you had, or removes it if there was none.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize
    EnableTransparency (DWORD): 0 = Off, 1 = On
```

Declared in [Feature_Taskbar.cs, line 56](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L56):

```csharp
Item("transparency", "Colour", "See-through effects", "Transparency of the taskbar, Start and menus.", Themes, "EnableTransparency", 1, 0, new[] { "Off", "On" }, new[] { 0, 1 }),
```

[See the code that applies and undoes this](#code)

<a name="code"></a>
## The code that makes the changes

Copied from the source of version 1.3.0. Open a block to read it, or follow the link to the file on GitHub.

<details>
<summary><code>TaskbarKit.Stored</code> in Feature_Taskbar.cs, lines 145-154</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L145-L154)

```csharp
/// <summary>The value in Windows now, or null when it is not there.</summary>
public static int? Stored(TbItem i)
{
    if (i.AutoHide) return ReadAutoHide();
    using (RegistryKey k = Registry.CurrentUser.OpenSubKey(i.Sub))
    {
        object v = k == null ? null : k.GetValue(i.Name);
        return v is int ? (int?)(int)v : null;
    }
}
```

</details>

<details>
<summary><code>TaskbarKit.Put</code> in Feature_Taskbar.cs, lines 162-170</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L162-L170)

```csharp
static void Put(TbItem i, int? value)
{
    if (i.AutoHide) { WriteAutoHide(value ?? 0); return; }
    using (RegistryKey k = Registry.CurrentUser.CreateSubKey(i.Sub))
    {
        if (value.HasValue) k.SetValue(i.Name, value.Value, RegistryValueKind.DWord);
        else k.DeleteValue(i.Name, false);
    }
}
```

</details>

<details>
<summary><code>TaskbarKit.Set</code> in Feature_Taskbar.cs, lines 180-194</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L180-L194)

```csharp
/// <summary>Sets one value, saving what was there first. Null when Windows kept it.</summary>
public static string Set(TbItem i, int value)
{
    try
    {
        if (!Changed(i)) { int? was = Stored(i); Settings.Set(BackupKey(i), was.HasValue ? was.Value.ToString() : "none"); }
        Put(i, value);
        if (i.AutoHide) Thread.Sleep(150);
        if (Current(i) != value) return "Windows did not keep the change.";
        TuneKit.Record("Taskbar: " + i.Title + " = " + Label(i, value));
        return null;
    }
    catch (UnauthorizedAccessException) { return "Windows protects this setting on your version. Change it in Settings > Personalisation > Taskbar."; }
    catch (Exception ex) { Log.Err("taskbar " + i.Id, ex); return ex.Message; }
}
```

</details>

<details>
<summary><code>TaskbarKit.Reset</code> in Feature_Taskbar.cs, lines 196-210</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L196-L210)

```csharp
/// <summary>Puts one setting back to what it was before this app. False when there was nothing to put back.</summary>
public static bool Reset(TbItem i)
{
    string was = Settings.Get(BackupKey(i), "");
    if (was.Length == 0) return false;
    try
    {
        int v;
        Put(i, int.TryParse(was, out v) ? (int?)v : null);
        Settings.Set(BackupKey(i), "");
        TuneKit.Record("Taskbar: " + i.Title + " put back");
        return true;
    }
    catch (Exception ex) { Log.Err("taskbar reset " + i.Id, ex); return false; }
}
```

</details>

<details>
<summary><code>TaskbarKit.Notify</code> in Feature_Taskbar.cs, lines 172-178</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L172-L178)

```csharp
/// <summary>Tells Explorer and apps to read their settings again.</summary>
public static void Notify()
{
    IntPtr r;
    foreach (string what in new string[] { "TraySettings", "ImmersiveColorSet" })
        SendMessageTimeout((IntPtr)0xFFFF, 0x1A, IntPtr.Zero, what, 2, 2000, out r);   // WM_SETTINGCHANGE
}
```

</details>

<details>
<summary><code>TaskbarKit.WriteAutoHide</code> in Feature_Taskbar.cs, lines 135-141</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L135-L141)

```csharp
static void WriteAutoHide(int on)
{
    AppBarData d = Bar();
    ulong state = (ulong)SHAppBarMessage(4, ref d);
    d.lParam = (IntPtr)(long)(on == 1 ? state | 1UL : state & ~1UL);
    SHAppBarMessage(10, ref d);                                      // ABM_SETSTATE
}
```

</details>

<details>
<summary><code>TaskbarKit.RestartExplorer</code> in Feature_Taskbar.cs, lines 243-255</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Taskbar.cs#L243-L255)

```csharp
/// <summary>Closes Explorer; Windows starts it again by itself. Returns false if it did not come back.</summary>
public static bool RestartExplorer()
{
    int session = Process.GetCurrentProcess().SessionId;
    foreach (Process p in Process.GetProcessesByName("explorer"))
        try { if (p.SessionId == session) p.Kill(); } catch (Exception ex) { Log.Err("explorer", ex); }
    for (int n = 0; n < 32; n++)
    {
        Thread.Sleep(250);
        if (FindWindow("Shell_TrayWnd", null) != IntPtr.Zero) return true;
    }
    return false;
}
```

</details>
