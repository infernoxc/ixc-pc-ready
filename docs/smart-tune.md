# Smart Tune

[All pages](README.md) | [Download](https://github.com/infernoxc/ixc-pc-ready/releases/latest)

Windows settings for gaming, chosen for your hardware. Each one is read back from Windows so you see what is really set.

**What it does not do:** It does not overclock, and it does not turn off Defender, Firewall, UAC or anti-cheat.

**How to undo:** Switch a setting off, or press Revert all. The original value is restored.

## On this page

**Sections of this page:** [Profiles](#sec-profiles), [DNS speed test](#sec-dns-speed-test), [Virtual memory](#sec-virtual-memory), [For your hardware (manual steps)](#sec-for-your-hardware--manual-steps), [History](#sec-history)

**Buttons:** [Apply all recommended](#btn-applyall)

**Settings:** [Foreground boost for games](#tune-prio), [Reserve less CPU for background media](#tune-sysresp), [Remove network throttling](#tune-netthr), [Games get high scheduling priority](#tune-gamestask), [Turn off power throttling](#tune-pthrottle), [No delay for startup apps](#tune-startdelay), [Windows Game Mode on](#tune-gamemode), [Turn off Xbox Game Bar background capture](#tune-dvr), [Stop Store apps running in the background](#tune-bgapps), [Full shutdown instead of Fast Startup](#tune-faststart), [Mouse acceleration off](#tune-mouse), [Fewer animations and no transparency](#tune-visualfx), [Ultimate Performance power plan](#tune-plan), [No Game Bar pop-ups](#tune-gamebar), [Fullscreen optimizations off (all games)](#tune-fso), [Honour game timer requests](#tune-timer), [TCP no-delay on your active network adapter](#tune-nagle), [Turn off Windows Copilot](#tune-copilot), [Turn off Recall and AI data analysis](#tune-recall), [No web results in Start search](#tune-bingsearch), [Turn off the advertising ID](#tune-adid), [No app suggestions, tips or ads in Windows](#tune-suggest), [Stop Windows installing sponsored apps](#tune-consumer), [Turn off Widgets and the news feed](#tune-widgets), [Turn off activity history upload](#tune-activity), [No tailored experiences from diagnostic data](#tune-tailored)

[The code that makes the changes](#code)

## Sections of this page

<a name="sec-profiles"></a>
### Profiles

One click turns on a set of settings: Safe, Balanced, Gaming, Streaming, Competitive, Heavy games, Low-end PC or Laptop.

- **Does not:** A profile does not include anything this app marks as your choice only, and does not overclock.
- **Undo:** Revert all.

<a name="sec-dns-speed-test"></a>
### DNS speed test

Times Cloudflare, Google, Quad9, OpenDNS and your current DNS from your connection, and can switch to the one you pick.

- **Does not:** Does not lower in-game ping or raise download speed. Nothing changes until you choose a server.
- **Undo:** Put back restores your previous DNS.

**Exactly what changes on your PC**

```
Network adapter DNS server list, set through Windows (Win32_NetworkAdapterConfiguration.SetDNSServerSearchOrder), then the DNS cache is cleared.
```

<a name="sec-virtual-memory"></a>
### Virtual memory

Sets the size of the Windows page file. A table shows the suggested size for each amount of RAM. Fill in only types the numbers; Apply these sizes, Use recommended and Let Windows manage save them and tell you the result.

- **Does not:** Does not add FPS and is not a replacement for RAM. It helps avoid out-of-memory crashes. Needs a restart.
- **Undo:** Reset, or choose Let Windows manage.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management
    PagingFiles = C:\pagefile.sys <start MB> <maximum MB>
```

<a name="sec-for-your-hardware--manual-steps"></a>
### For your hardware (manual steps)

Advice that only the BIOS or a driver can do.

- **Does not:** The app does not change any of these.
- **Undo:** 

<a name="sec-history"></a>
### History

Every change this app has made, newest first.

- **Does not:** It is a record only.
- **Undo:** 

## Buttons

<a name="btn-applyall"></a>
### Apply all recommended

Turns on the low-risk settings recommended for this PC. The list is shown before anything changes.

- **Does not:** Leaves out network, fullscreen, timer, background-app and privacy settings. Those stay your choice.
- **Undo:** Revert all.

[See the code that applies and undoes this](#code)

## Settings

<a name="tune-prio"></a>
### Foreground boost for games

Gives the app you are using longer CPU time slices than background tasks.

- **Does not:** Does not overclock and does not set any one app to High. The gain is small and mostly felt when the CPU is busy.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Control\PriorityControl
    Win32PrioritySeparation = 38  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKLM:\SYSTEM\CurrentControlSet\Control\PriorityControl'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'Win32PrioritySeparation' -Value 38 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 199](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L199-L200):

```csharp
l.Add(Reg("prio", "Scheduler and responsiveness", "Foreground boost for games", "Gives the app you are using longer CPU time slices than background tasks.",
    new RegEntry("HKLM", @"SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", "dword", 38)));
```

[See the code that applies and undoes this](#code)

<a name="tune-sysresp"></a>
### Reserve less CPU for background media

Windows holds back 20% of the CPU for background media tasks; this lowers it to 10%.

- **Does not:** Does not stop music or video playing in the background. Gain is small.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile
    SystemResponsiveness = 10  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'SystemResponsiveness' -Value 10 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 201](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L201-L202):

```csharp
l.Add(Reg("sysresp", "Scheduler and responsiveness", "Reserve less CPU for background media", "Windows holds back 20% of the CPU for background media tasks; this lowers it to 10%.",
    new RegEntry("HKLM", prof, "SystemResponsiveness", "dword", 10)));
```

[See the code that applies and undoes this](#code)

<a name="tune-netthr"></a>
### Remove network throttling

Stops Windows limiting network packets while media plays, which keeps ping steadier.

- **Does not:** Does not lower your ping to the game server. On some PCs it can cause audio crackle, so it is not part of Apply all recommended.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile
    NetworkThrottlingIndex = 0xffffffff  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'NetworkThrottlingIndex' -Value 0xffffffff -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 203](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L203-L204):

```csharp
l.Add(Reg("netthr", "Scheduler and responsiveness", "Remove network throttling", "Stops Windows limiting network packets while media plays, which keeps ping steadier.",
    new RegEntry("HKLM", prof, "NetworkThrottlingIndex", "dword", -1)));
```

[See the code that applies and undoes this](#code)

<a name="tune-gamestask"></a>
### Games get high scheduling priority

Tells the multimedia scheduler to give games top GPU and CPU priority.

- **Does not:** Only affects games that register with the Windows multimedia scheduler. Does not guarantee more FPS.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games
    GPU Priority = 8  (DWORD)
HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games
    Priority = 6  (DWORD)
HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games
    Scheduling Category = High  (text)
HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games
    SFIO Priority = High  (text)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'GPU Priority' -Value 8 -Type DWord
Set-ItemProperty $k -Name 'Priority' -Value 6 -Type DWord
Set-ItemProperty $k -Name 'Scheduling Category' -Value 'High' -Type String
Set-ItemProperty $k -Name 'SFIO Priority' -Value 'High' -Type String
```

</details>

Declared in [Feature_Tune.cs, line 205](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L205-L209):

```csharp
l.Add(Reg("gamestask", "Scheduler and responsiveness", "Games get high scheduling priority", "Tells the multimedia scheduler to give games top GPU and CPU priority.",
    new RegEntry("HKLM", prof + @"\Tasks\Games", "GPU Priority", "dword", 8),
    new RegEntry("HKLM", prof + @"\Tasks\Games", "Priority", "dword", 6),
    new RegEntry("HKLM", prof + @"\Tasks\Games", "Scheduling Category", "string", "High"),
    new RegEntry("HKLM", prof + @"\Tasks\Games", "SFIO Priority", "string", "High")));
```

[See the code that applies and undoes this](#code)

<a name="tune-pthrottle"></a>
### Turn off power throttling

Stops Windows slowing apps it thinks are in the background, such as OBS while you game.

- **Does not:** Does not raise the CPU's maximum speed. Skipped on laptops because it uses more battery.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Control\Power\PowerThrottling
    PowerThrottlingOff = 1  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKLM:\SYSTEM\CurrentControlSet\Control\Power\PowerThrottling'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'PowerThrottlingOff' -Value 1 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 210](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L210-L211):

```csharp
Tweak pt = Reg("pthrottle", "Scheduler and responsiveness", "Turn off power throttling", "Stops Windows slowing apps it thinks are in the background, such as OBS while you game.",
    new RegEntry("HKLM", @"SYSTEM\CurrentControlSet\Control\Power\PowerThrottling", "PowerThrottlingOff", "dword", 1));
```

[See the code that applies and undoes this](#code)

<a name="tune-startdelay"></a>
### No delay for startup apps

Windows waits about 10 seconds after sign-in before starting your startup apps; this removes the wait.

- **Does not:** Does not make games faster. It only changes how soon startup apps open after sign-in.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize
    StartupDelayInMSec = 0  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'StartupDelayInMSec' -Value 0 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 214](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L214-L215):

```csharp
l.Add(Reg("startdelay", "Scheduler and responsiveness", "No delay for startup apps", "Windows waits about 10 seconds after sign-in before starting your startup apps; this removes the wait.",
    new RegEntry("HKCU", @"Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec", "dword", 0)));
```

[See the code that applies and undoes this](#code)

<a name="tune-gamemode"></a>
### Windows Game Mode on

Lets Windows focus resources on the running game and pause driver and update installs.

- **Does not:** Does not close apps or change game settings.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\GameBar
    AutoGameModeEnabled = 1  (DWORD)
HKCU\Software\Microsoft\GameBar
    AllowAutoGameMode = 1  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\Software\Microsoft\GameBar'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'AutoGameModeEnabled' -Value 1 -Type DWord
Set-ItemProperty $k -Name 'AllowAutoGameMode' -Value 1 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 217](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L217-L219):

```csharp
l.Add(Reg("gamemode", "Gaming", "Windows Game Mode on", "Lets Windows focus resources on the running game and pause driver and update installs.",
    new RegEntry("HKCU", @"Software\Microsoft\GameBar", "AutoGameModeEnabled", "dword", 1),
    new RegEntry("HKCU", @"Software\Microsoft\GameBar", "AllowAutoGameMode", "dword", 1)));
```

[See the code that applies and undoes this](#code)

<a name="tune-dvr"></a>
### Turn off Xbox Game Bar background capture

Stops the hidden recorder that costs frames. OBS is not affected.

- **Does not:** Does not affect OBS or other recorders. You lose the Windows 'record last 30 seconds' feature.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\System\GameConfigStore
    GameDVR_Enabled = 0  (DWORD)
HKCU\Software\Microsoft\Windows\CurrentVersion\GameDVR
    AppCaptureEnabled = 0  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\System\GameConfigStore'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'GameDVR_Enabled' -Value 0 -Type DWord
$k = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\GameDVR'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'AppCaptureEnabled' -Value 0 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 220](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L220-L222):

```csharp
l.Add(Reg("dvr", "Gaming", "Turn off Xbox Game Bar background capture", "Stops the hidden recorder that costs frames. OBS is not affected.",
    new RegEntry("HKCU", @"System\GameConfigStore", "GameDVR_Enabled", "dword", 0),
    new RegEntry("HKCU", @"Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", "dword", 0)));
```

[See the code that applies and undoes this](#code)

<a name="tune-bgapps"></a>
### Stop Store apps running in the background

Frees RAM and CPU used by apps you are not looking at.

- **Does not:** Does not close desktop programs such as Discord or Steam. Some Store apps will stop sending notifications, so it is your choice.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications
    GlobalUserDisabled = 1  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'GlobalUserDisabled' -Value 1 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 223](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L223-L224):

```csharp
l.Add(Reg("bgapps", "Gaming", "Stop Store apps running in the background", "Frees RAM and CPU used by apps you are not looking at.",
    new RegEntry("HKCU", @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", "dword", 1)));
```

[See the code that applies and undoes this](#code)

<a name="tune-faststart"></a>
### Full shutdown instead of Fast Startup

Fast Startup keeps stale driver state between sessions, a known source of odd crashes. A real shutdown starts clean.

- **Does not:** Does not delete anything. Start-up from a full shutdown can take a few seconds longer.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Power
    HiberbootEnabled = 0  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKLM:\SYSTEM\CurrentControlSet\Control\Session Manager\Power'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'HiberbootEnabled' -Value 0 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 225](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L225-L226):

```csharp
l.Add(Reg("faststart", "Gaming", "Full shutdown instead of Fast Startup", "Fast Startup keeps stale driver state between sessions, a known source of odd crashes. A real shutdown starts clean.",
    new RegEntry("HKLM", @"SYSTEM\CurrentControlSet\Control\Session Manager\Power", "HiberbootEnabled", "dword", 0)));
```

[See the code that applies and undoes this](#code)

<a name="tune-mouse"></a>
### Mouse acceleration off

Makes aim consistent: the same hand movement always moves the cursor the same distance. Applies after you sign out and in.

- **Does not:** Does not change your mouse DPI or in-game sensitivity. Games with raw input already ignore Windows acceleration.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\Control Panel\Mouse
    MouseSpeed = 0  (text)
HKCU\Control Panel\Mouse
    MouseThreshold1 = 0  (text)
HKCU\Control Panel\Mouse
    MouseThreshold2 = 0  (text)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\Control Panel\Mouse'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'MouseSpeed' -Value '0' -Type String
Set-ItemProperty $k -Name 'MouseThreshold1' -Value '0' -Type String
Set-ItemProperty $k -Name 'MouseThreshold2' -Value '0' -Type String
```

</details>

Declared in [Feature_Tune.cs, line 228](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L228-L231):

```csharp
l.Add(Reg("mouse", "Input", "Mouse acceleration off", "Makes aim consistent: the same hand movement always moves the cursor the same distance. Applies after you sign out and in.",
    new RegEntry("HKCU", @"Control Panel\Mouse", "MouseSpeed", "string", "0"),
    new RegEntry("HKCU", @"Control Panel\Mouse", "MouseThreshold1", "string", "0"),
    new RegEntry("HKCU", @"Control Panel\Mouse", "MouseThreshold2", "string", "0")));
```

[See the code that applies and undoes this](#code)

<a name="tune-visualfx"></a>
### Fewer animations and no transparency

Window animations and taskbar effects cost a little GPU and CPU. Useful on weak PCs and integrated graphics. Takes effect after sign-out.

- **Does not:** Does not change your wallpaper, theme colour or game graphics. The gain is only noticeable on weak PCs.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\Control Panel\Desktop\WindowMetrics
    MinAnimate = 0  (text)
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced
    TaskbarAnimations = 0  (DWORD)
HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize
    EnableTransparency = 0  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\Control Panel\Desktop\WindowMetrics'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'MinAnimate' -Value '0' -Type String
$k = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'TaskbarAnimations' -Value 0 -Type DWord
$k = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'EnableTransparency' -Value 0 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 233](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L233-L236):

```csharp
Tweak vfx = Reg("visualfx", "Low-end PCs", "Fewer animations and no transparency", "Window animations and taskbar effects cost a little GPU and CPU. Useful on weak PCs and integrated graphics. Takes effect after sign-out.",
    new RegEntry("HKCU", @"Control Panel\Desktop\WindowMetrics", "MinAnimate", "string", "0"),
    new RegEntry("HKCU", @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarAnimations", "dword", 0),
    new RegEntry("HKCU", @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", "dword", 0));
```

[See the code that applies and undoes this](#code)

<a name="tune-plan"></a>
### Ultimate Performance power plan

Keeps the CPU from down-clocking between frames. Best for a desktop that stays plugged in.

- **Does not:** Does not overclock. It uses more power at idle. Skipped on laptops.
- **Undo:** Switch it off: the plan you had before is made active again.

**Exactly what changes on your PC**

```
powercfg /duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61   (only if the plan is missing)
powercfg /setactive <the Ultimate Performance plan>
```

Declared in [Feature_Tune.cs, line 163](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L163):

```csharp
t.Id = "plan"; t.Group = "Power"; t.Title = "Ultimate Performance power plan"; t.Why = "Keeps the CPU from down-clocking between frames. Best for a desktop that stays plugged in.";
```

[See the code that applies and undoes this](#code)

<a name="tune-gamebar"></a>
### No Game Bar pop-ups

Stops the Game Bar start-up panel and the controller button from opening the overlay in the middle of a match.

- **Does not:** Does not uninstall the Game Bar. Win+G still opens it.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\GameBar
    ShowStartupPanel = 0  (DWORD)
HKCU\Software\Microsoft\GameBar
    UseNexusForGameBarEnabled = 0  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\Software\Microsoft\GameBar'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'ShowStartupPanel' -Value 0 -Type DWord
Set-ItemProperty $k -Name 'UseNexusForGameBarEnabled' -Value 0 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 244](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L244-L246):

```csharp
l.Add(Reg("gamebar", "Gaming", "No Game Bar pop-ups", "Stops the Game Bar start-up panel and the controller button from opening the overlay in the middle of a match.",
    new RegEntry("HKCU", @"Software\Microsoft\GameBar", "ShowStartupPanel", "dword", 0),
    new RegEntry("HKCU", @"Software\Microsoft\GameBar", "UseNexusForGameBarEnabled", "dword", 0)));
```

[See the code that applies and undoes this](#code)

<a name="tune-fso"></a>
### Fullscreen optimizations off (all games)

Makes games use true fullscreen instead of Windows' windowed trick, which can add a little input delay. Set per game on the App Profiles page too.

- **Does not:** Does not change resolution or refresh rate. Alt+Tab can be slower, so it is your choice and not part of Apply all recommended.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\System\GameConfigStore
    GameDVR_FSEBehaviorMode = 2  (DWORD)
HKCU\System\GameConfigStore
    GameDVR_HonorUserFSEBehaviorMode = 1  (DWORD)
HKCU\System\GameConfigStore
    GameDVR_DXGIHonorFSEWindowsCompatible = 1  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\System\GameConfigStore'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'GameDVR_FSEBehaviorMode' -Value 2 -Type DWord
Set-ItemProperty $k -Name 'GameDVR_HonorUserFSEBehaviorMode' -Value 1 -Type DWord
Set-ItemProperty $k -Name 'GameDVR_DXGIHonorFSEWindowsCompatible' -Value 1 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 247](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L247-L250):

```csharp
l.Add(Reg("fso", "Gaming", "Fullscreen optimizations off (all games)", "Makes games use true fullscreen instead of Windows' windowed trick, which can add a little input delay. Set per game on the App Profiles page too.",
    new RegEntry("HKCU", @"System\GameConfigStore", "GameDVR_FSEBehaviorMode", "dword", 2),
    new RegEntry("HKCU", @"System\GameConfigStore", "GameDVR_HonorUserFSEBehaviorMode", "dword", 1),
    new RegEntry("HKCU", @"System\GameConfigStore", "GameDVR_DXGIHonorFSEWindowsCompatible", "dword", 1)));
```

[See the code that applies and undoes this](#code)

<a name="tune-timer"></a>
### Honour game timer requests

Lets games ask for a finer system timer (0.5 ms) and keep it. Needs Windows 11 build 22621 or newer; harmless on older builds.

- **Does not:** Does not force a faster timer by itself, it only lets games ask for one. Uses a little more power.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\kernel
    GlobalTimerResolutionRequests = 1  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKLM:\SYSTEM\CurrentControlSet\Control\Session Manager\kernel'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'GlobalTimerResolutionRequests' -Value 1 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 251](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L251-L252):

```csharp
l.Add(Reg("timer", "Scheduler and responsiveness", "Honour game timer requests", "Lets games ask for a finer system timer (0.5 ms) and keep it. Needs Windows 11 build 22621 or newer; harmless on older builds.",
    new RegEntry("HKLM", @"SYSTEM\CurrentControlSet\Control\Session Manager\kernel", "GlobalTimerResolutionRequests", "dword", 1)));
```

[See the code that applies and undoes this](#code)

<a name="tune-nagle"></a>
### TCP no-delay on your active network adapter

Sends small TCP packets immediately instead of waiting to bundle them. Helps TCP traffic such as game lobbies and voice chat. Games that use UDP (most shooters) are not affected, so the gain is small.

- **Does not:** Does not affect UDP traffic, which most shooters use, so do not expect lower ping in them.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces\<your adapter>
    TcpAckFrequency = 1  (DWORD)
HKLM\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces\<your adapter>
    TCPNoDelay = 1  (DWORD)
```

Declared in [Feature_Tune.cs, line 271](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L271):

```csharp
Tweak nt = Reg("nagle", "Network", "TCP no-delay on your active network adapter", "Sends small TCP packets immediately instead of waiting to bundle them. Helps TCP traffic such as game lobbies and voice chat. Games that use UDP (most shooters) are not affected, so the gain is small.", nag.ToArray());
```

[See the code that applies and undoes this](#code)

<a name="tune-copilot"></a>
### Turn off Windows Copilot

Hides the Copilot button and stops it opening. Remove the app itself on the Debloat page.

- **Does not:** Does not uninstall the Copilot app (use Debloat for that). No effect on game performance worth counting.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\Software\Policies\Microsoft\Windows\WindowsCopilot
    TurnOffWindowsCopilot = 1  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\Software\Policies\Microsoft\Windows\WindowsCopilot'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'TurnOffWindowsCopilot' -Value 1 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 279](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L279-L280):

```csharp
l.Add(Reg("copilot", ai, "Turn off Windows Copilot", "Hides the Copilot button and stops it opening. Remove the app itself on the Debloat page.",
    new RegEntry("HKCU", @"Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", "dword", 1)));
```

[See the code that applies and undoes this](#code)

<a name="tune-recall"></a>
### Turn off Recall and AI data analysis

Stops Windows taking snapshots of your screen for AI search. Only exists on newer Windows 11 builds; harmless elsewhere.

- **Does not:** Does not delete anything on your disk. No FPS effect.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI
    DisableAIDataAnalysis = 1  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\WindowsAI'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'DisableAIDataAnalysis' -Value 1 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 281](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L281-L282):

```csharp
l.Add(Reg("recall", ai, "Turn off Recall and AI data analysis", "Stops Windows taking snapshots of your screen for AI search. Only exists on newer Windows 11 builds; harmless elsewhere.",
    new RegEntry("HKLM", @"SOFTWARE\Policies\Microsoft\Windows\WindowsAI", "DisableAIDataAnalysis", "dword", 1)));
```

[See the code that applies and undoes this](#code)

<a name="tune-bingsearch"></a>
### No web results in Start search

Start search stops sending what you type to Bing. It only searches your PC and apps.

- **Does not:** Does not stop your browser from searching the web. No FPS effect.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\Software\Policies\Microsoft\Windows\Explorer
    DisableSearchBoxSuggestions = 1  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\Software\Policies\Microsoft\Windows\Explorer'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'DisableSearchBoxSuggestions' -Value 1 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 283](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L283-L284):

```csharp
l.Add(Reg("bingsearch", ai, "No web results in Start search", "Start search stops sending what you type to Bing. It only searches your PC and apps.",
    new RegEntry("HKCU", @"Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", "dword", 1)));
```

[See the code that applies and undoes this](#code)

<a name="tune-adid"></a>
### Turn off the advertising ID

Stops apps using one ID to track you for ads.

- **Does not:** Does not block ads. It only stops apps sharing one tracking ID. No FPS effect.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo
    Enabled = 0  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'Enabled' -Value 0 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 285](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L285-L286):

```csharp
l.Add(Reg("adid", ai, "Turn off the advertising ID", "Stops apps using one ID to track you for ads.",
    new RegEntry("HKCU", @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", "dword", 0)));
```

[See the code that applies and undoes this](#code)

<a name="tune-suggest"></a>
### No app suggestions, tips or ads in Windows

Stops Start menu suggestions, lock-screen tips, silently installed sponsored apps and the welcome pop-ups.

- **Does not:** Does not remove apps already installed. No FPS effect.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager
    SystemPaneSuggestionsEnabled = 0  (DWORD)
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager
    SilentInstalledAppsEnabled = 0  (DWORD)
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager
    SoftLandingEnabled = 0  (DWORD)
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager
    SubscribedContent-338388Enabled = 0  (DWORD)
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager
    SubscribedContent-338389Enabled = 0  (DWORD)
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager
    SubscribedContent-310093Enabled = 0  (DWORD)
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager
    SubscribedContent-353698Enabled = 0  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'SystemPaneSuggestionsEnabled' -Value 0 -Type DWord
Set-ItemProperty $k -Name 'SilentInstalledAppsEnabled' -Value 0 -Type DWord
Set-ItemProperty $k -Name 'SoftLandingEnabled' -Value 0 -Type DWord
Set-ItemProperty $k -Name 'SubscribedContent-338388Enabled' -Value 0 -Type DWord
Set-ItemProperty $k -Name 'SubscribedContent-338389Enabled' -Value 0 -Type DWord
Set-ItemProperty $k -Name 'SubscribedContent-310093Enabled' -Value 0 -Type DWord
Set-ItemProperty $k -Name 'SubscribedContent-353698Enabled' -Value 0 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 287](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L287-L294):

```csharp
l.Add(Reg("suggest", ai, "No app suggestions, tips or ads in Windows", "Stops Start menu suggestions, lock-screen tips, silently installed sponsored apps and the welcome pop-ups.",
    new RegEntry("HKCU", cdm, "SystemPaneSuggestionsEnabled", "dword", 0),
    new RegEntry("HKCU", cdm, "SilentInstalledAppsEnabled", "dword", 0),
    new RegEntry("HKCU", cdm, "SoftLandingEnabled", "dword", 0),
    new RegEntry("HKCU", cdm, "SubscribedContent-338388Enabled", "dword", 0),
    new RegEntry("HKCU", cdm, "SubscribedContent-338389Enabled", "dword", 0),
    new RegEntry("HKCU", cdm, "SubscribedContent-310093Enabled", "dword", 0),
    new RegEntry("HKCU", cdm, "SubscribedContent-353698Enabled", "dword", 0)));
```

[See the code that applies and undoes this](#code)

<a name="tune-consumer"></a>
### Stop Windows installing sponsored apps

Blocks the consumer experience that adds Candy Crush and similar apps after updates and for new accounts.

- **Does not:** Does not remove apps already installed. No FPS effect.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKLM\SOFTWARE\Policies\Microsoft\Windows\CloudContent
    DisableWindowsConsumerFeatures = 1  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\CloudContent'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'DisableWindowsConsumerFeatures' -Value 1 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 295](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L295-L296):

```csharp
l.Add(Reg("consumer", ai, "Stop Windows installing sponsored apps", "Blocks the consumer experience that adds Candy Crush and similar apps after updates and for new accounts.",
    new RegEntry("HKLM", @"SOFTWARE\Policies\Microsoft\Windows\CloudContent", "DisableWindowsConsumerFeatures", "dword", 1)));
```

[See the code that applies and undoes this](#code)

<a name="tune-widgets"></a>
### Turn off Widgets and the news feed

Removes the Widgets board that runs web content in the background.

- **Does not:** Does not uninstall the Widgets package.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKLM\SOFTWARE\Policies\Microsoft\Dsh
    AllowNewsAndInterests = 0  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKLM:\SOFTWARE\Policies\Microsoft\Dsh'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'AllowNewsAndInterests' -Value 0 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 297](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L297-L298):

```csharp
l.Add(Reg("widgets", ai, "Turn off Widgets and the news feed", "Removes the Widgets board that runs web content in the background.",
    new RegEntry("HKLM", @"SOFTWARE\Policies\Microsoft\Dsh", "AllowNewsAndInterests", "dword", 0)));
```

[See the code that applies and undoes this](#code)

<a name="tune-activity"></a>
### Turn off activity history upload

Stops Windows recording the apps and files you open and syncing that history to Microsoft.

- **Does not:** Does not delete history already stored in your Microsoft account.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKLM\SOFTWARE\Policies\Microsoft\Windows\System
    PublishUserActivities = 0  (DWORD)
HKLM\SOFTWARE\Policies\Microsoft\Windows\System
    UploadUserActivities = 0  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\System'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'PublishUserActivities' -Value 0 -Type DWord
Set-ItemProperty $k -Name 'UploadUserActivities' -Value 0 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 299](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L299-L301):

```csharp
l.Add(Reg("activity", ai, "Turn off activity history upload", "Stops Windows recording the apps and files you open and syncing that history to Microsoft.",
    new RegEntry("HKLM", @"SOFTWARE\Policies\Microsoft\Windows\System", "PublishUserActivities", "dword", 0),
    new RegEntry("HKLM", @"SOFTWARE\Policies\Microsoft\Windows\System", "UploadUserActivities", "dword", 0)));
```

[See the code that applies and undoes this](#code)

<a name="tune-tailored"></a>
### No tailored experiences from diagnostic data

Stops Windows using your diagnostic data to pick tips and ads for you.

- **Does not:** Does not turn off diagnostic data itself.
- **Undo:** Switch it off: the value you had before is written back (or removed if there was none).

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Privacy
    TailoredExperiencesWithDiagnosticDataEnabled = 0  (DWORD)
```

<details>
<summary>The same change by hand (PowerShell, as administrator)</summary>

The app saves your old values first. This script does not, so note them down before you run it.

```powershell
$k = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Privacy'
if (-not (Test-Path $k)) { New-Item $k -Force | Out-Null }
Set-ItemProperty $k -Name 'TailoredExperiencesWithDiagnosticDataEnabled' -Value 0 -Type DWord
```

</details>

Declared in [Feature_Tune.cs, line 302](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L302-L303):

```csharp
l.Add(Reg("tailored", ai, "No tailored experiences from diagnostic data", "Stops Windows using your diagnostic data to pick tips and ads for you.",
    new RegEntry("HKCU", @"Software\Microsoft\Windows\CurrentVersion\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", "dword", 0)));
```

[See the code that applies and undoes this](#code)

<a name="code"></a>
## The code that makes the changes

Copied from the source of version 1.3.0. Open a block to read it, or follow the link to the file on GitHub.

<details>
<summary><code>RegEntry.Read</code> in Feature_Tune.cs, lines 21-25</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L21-L25)

```csharp
public object Read()
{
    try { using (RegistryKey k = Root.OpenSubKey(Sub)) { return k == null ? null : k.GetValue(Name); } }
    catch { return null; }
}
```

</details>

<details>
<summary><code>RegEntry.IsSet</code> in Feature_Tune.cs, lines 26-32</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L26-L32)

```csharp
public bool IsSet()
{
    object v = Read();
    if (v == null) return false;
    if (Kind == "dword") return v is int && (int)v == (int)Want;
    return string.Equals(Convert.ToString(v), Convert.ToString(Want), StringComparison.OrdinalIgnoreCase);
}
```

</details>

<details>
<summary><code>RegEntry.Write</code> in Feature_Tune.cs, lines 33-37</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L33-L37)

```csharp
public void Write()
{
    using (RegistryKey k = Root.CreateSubKey(Sub))
        k.SetValue(Name, Want, Kind == "dword" ? RegistryValueKind.DWord : RegistryValueKind.String);
}
```

</details>

<details>
<summary><code>RegEntry.Delete</code> in Feature_Tune.cs, lines 38-42</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L38-L42)

```csharp
public void Delete()
{
    using (RegistryKey k = Root.OpenSubKey(Sub, true))
        if (k != null) k.DeleteValue(Name, false);
}
```

</details>

<details>
<summary><code>TuneKit.Reg</code> in Feature_Tune.cs, lines 112-151</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L112-L151)

```csharp
static Tweak Reg(string id, string group, string title, string why, params RegEntry[] e)
{
    Tweak t = new Tweak();
    t.Id = id; t.Group = group; t.Title = title; t.Why = why; t.Entries = e;
    t.IsOn = delegate { return e.All(x => x.IsSet()); };
    t.AppSet = delegate { for (int i = 0; i < e.Length; i++) if (!string.IsNullOrEmpty(Settings.Get("bk." + id + "." + i, ""))) return true; return false; };
    t.Current = delegate { return string.Join(", ", e.Select(x => x.Describe()).ToArray()); };
    t.On = delegate
    {
        for (int i = 0; i < e.Length; i++)
        {
            string bk = "bk." + id + "." + i;
            if (string.IsNullOrEmpty(Settings.Get(bk, "")))
            {
                object cur = e[i].Read();
                Settings.Set(bk, cur == null ? "ABSENT" : "V:" + Convert.ToString(cur));
            }
            e[i].Write();
        }
    };
    t.Off = delegate
    {
        for (int i = 0; i < e.Length; i++)
        {
            string bk = "bk." + id + "." + i;
            string old = Settings.Get(bk, "");
            if (string.IsNullOrEmpty(old)) continue;   // no saved original: this app never changed it, so leave it
            if (old == "ABSENT") { e[i].Delete(); }
            else
            {
                string v = old.Substring(2);
                RegEntry r = e[i];
                RegEntry back = new RegEntry(r.Hive, r.Sub, r.Name, r.Kind, r.Kind == "dword" ? (object)int.Parse(v) : (object)v);
                back.Write();
            }
            Settings.Set(bk, "");
        }
    };
    return t;
}
```

</details>

<details>
<summary><code>TuneKit.PowerPlan</code> in Feature_Tune.cs, lines 160-191</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Tune.cs#L160-L191)

```csharp
static Tweak PowerPlan()
{
    Tweak t = new Tweak();
    t.Id = "plan"; t.Group = "Power"; t.Title = "Ultimate Performance power plan"; t.Why = "Keeps the CPU from down-clocking between frames. Best for a desktop that stays plugged in.";
    t.IsOn = delegate { return ActivePlan().Split('|')[1].IndexOf("Ultimate", StringComparison.OrdinalIgnoreCase) >= 0; };
    t.AppSet = delegate { return !string.IsNullOrEmpty(Settings.Get("bk.plan", "")); };
    t.Current = delegate { return ActivePlan().Split('|')[1]; };
    t.On = delegate
    {
        string cur = ActivePlan().Split('|')[0];
        if (!string.IsNullOrEmpty(cur) && Settings.Get("bk.plan", "") == "") Settings.Set("bk.plan", cur);
        Util.RunResult l = Util.Run("powercfg.exe", "/list", 10000);
        Match m = Regex.Match(l.Out ?? "", @"([0-9a-fA-F\-]{36})\s*\(Ultimate Performance\)", RegexOptions.IgnoreCase);
        string guid = m.Success ? m.Groups[1].Value : null;
        if (guid == null)
        {
            Util.RunResult d = Util.Run("powercfg.exe", "/duplicatescheme " + Ultimate, 10000);
            Match g = Regex.Match(d.Out ?? "", @"([0-9a-fA-F\-]{36})");
            if (g.Success) guid = g.Groups[1].Value;
        }
        if (guid == null) throw new InvalidOperationException("Windows did not create the Ultimate Performance plan.");
        Util.Run("powercfg.exe", "/setactive " + guid, 10000);
    };
    t.Off = delegate
    {
        string back = Settings.Get("bk.plan", "");
        if (back.Length == 0) back = Balanced;
        Util.Run("powercfg.exe", "/setactive " + back, 10000);
        Settings.Set("bk.plan", "");
    };
    return t;
}
```

</details>

<details>
<summary><code>DnsKit.SetOrder</code> in Feature_Dns.cs, lines 123-135</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Dns.cs#L123-L135)

```csharp
static string SetOrder(string id, string[] servers)
{
    using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapterConfiguration WHERE SettingID='" + id + "'"))
        foreach (ManagementObject mo in s.Get())
        {
            ManagementBaseObject p = mo.GetMethodParameters("SetDNSServerSearchOrder");
            p["DNSServerSearchOrder"] = servers;
            uint rc = Convert.ToUInt32(mo.InvokeMethod("SetDNSServerSearchOrder", p, null)["ReturnValue"]);
            DnsFlushResolverCache();
            return rc <= 1 ? null : "Windows returned error " + rc;
        }
    return "Network adapter not found";
}
```

</details>

<details>
<summary><code>DnsKit.Apply</code> in Feature_Dns.cs, lines 139-147</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Dns.cs#L139-L147)

```csharp
public static string Apply(string[] servers)
{
    NetworkInterface n = ActiveNic();
    if (n == null) return "No active network adapter";
    if (!HasBackup()) Settings.Set("dns_backup", n.Id + "|" + StaticDns(n.Id));
    string err = SetOrder(n.Id, servers);
    if (err == null) TuneKit.Record("DNS set to " + string.Join(", ", servers));
    return err;
}
```

</details>

<details>
<summary><code>DnsKit.Restore</code> in Feature_Dns.cs, lines 149-157</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Dns.cs#L149-L157)

```csharp
public static string Restore()
{
    string[] b = Settings.Get("dns_backup", "").Split('|');
    if (b.Length != 2) return "Nothing to restore";
    string[] old = b[1].Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
    string err = SetOrder(b[0], old.Length == 0 ? null : old);
    if (err == null) { Settings.Set("dns_backup", ""); TuneKit.Record("DNS put back to " + (old.Length == 0 ? "automatic" : string.Join(", ", old))); }
    return err;
}
```

</details>

<details>
<summary><code>PagefileKit.Write</code> in Feature_Pagefile.cs, lines 80-84</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Pagefile.cs#L80-L84)

```csharp
static void Write(string[] v)
{
    using (RegistryKey k = Registry.LocalMachine.OpenSubKey(Key, true)) k.SetValue("PagingFiles", v, RegistryValueKind.MultiString);
    if (!Read().SequenceEqual(v)) throw new InvalidOperationException("Windows did not keep the setting.");
}
```

</details>

<details>
<summary><code>PagefileKit.Write</code> in Feature_Pagefile.cs, lines 158-166</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Pagefile.cs#L158-L166)

```csharp
static string Write(string[] v, out bool ok)
{
    string[] before = Read();
    string err = Apply(v);
    ok = err == null;
    if (!ok) return "Not applied. " + err;
    if (!before.SequenceEqual(v)) Settings.Set("pagefile_changed", DateTime.UtcNow.Ticks.ToString());
    return SavedMessage(before, v);
}
```

</details>

<details>
<summary><code>PagefileKit.Apply</code> in Feature_Pagefile.cs, lines 86-96</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Pagefile.cs#L86-L96)

```csharp
public static string Apply(string[] v)
{
    try
    {
        if (Settings.Get("pagefile_backup", "") == "") Settings.Set("pagefile_backup", string.Join("|", Read()));
        Write(v);
        TuneKit.Record("Virtual memory: " + Describe(v));
        return null;
    }
    catch (Exception ex) { Log.Err("pagefile", ex); return ex.Message; }
}
```

</details>

<details>
<summary><code>PagefileKit.Undo</code> in Feature_Pagefile.cs, lines 98-110</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Pagefile.cs#L98-L110)

```csharp
public static string Undo()
{
    try
    {
        string b = Settings.Get("pagefile_backup", "");
        if (b == "") return "Nothing to undo: this app has not changed it.";
        Write(b.Split('|'));
        Settings.Set("pagefile_backup", "");
        TuneKit.Record("Virtual memory put back");
        return null;
    }
    catch (Exception ex) { Log.Err("pagefile undo", ex); return ex.Message; }
}
```

</details>
