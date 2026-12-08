# Game Mode

[All pages](README.md) | [Download](https://github.com/infernoxc/ixc-pc-ready/releases/latest)

Frees up the PC while you play and puts things back when you finish.

**What it does not do:** It does not change in-game settings, your FPS cap or anti-cheat, and never closes your game or OBS.

**How to undo:** Press Stop, or let it end when the game closes.

## On this page

**Sections of this page:** [Mode](#sec-mode), [What Game Mode is doing](#sec-what-game-mode-is-doing), [Automatic](#sec-automatic), [Custom choices](#sec-custom-choices), [Games on this PC](#sec-games-on-this-pc)

**Game Mode options:** [Start automatically when a game is detected](#gm-gm-autostart), [Close apps when auto-started](#gm-gm-autostart-close), [End automatically when the game closes](#gm-gm-auto), [Use Streaming mode when OBS is open](#gm-gm-obs-stream), [Let Process Lasso handle priorities](#gm-gm-lasso-defer), [Free memory when starting](#gm-gm-purge), [Raise the game's CPU priority](#gm-gm-prio), [Prefer the high-performance GPU](#gm-gm-gpu)

**Services Game Mode can pause:** [Windows Search indexer](#gmsvc-wsearch), [SysMain (Superfetch)](#gmsvc-sysmain), [Connected User Experiences and Telemetry](#gmsvc-diagtrack), [Delivery Optimization](#gmsvc-dosvc), [Background Intelligent Transfer](#gmsvc-bits), [Windows Update](#gmsvc-wuauserv), [Windows Error Reporting](#gmsvc-wersvc), [Downloaded Maps Manager](#gmsvc-mapsbroker), [Print Spooler](#gmsvc-spooler)

[The code that makes the changes](#code)

## Sections of this page

<a name="sec-mode"></a>
### Mode

Competitive: closes your chosen apps, pauses services, High priority for the game. Streaming: protects OBS. Heavy games: closes and pauses more, including Windows Update. Silent / battery: gentle, closes nothing. Custom: your own choices.

- **Does not:** No mode changes game settings, FPS caps or anti-cheat. Apps that do not close when asked are force-closed after about 2 seconds, so save your work first.
- **Undo:** Stop Game Mode: paused services start again and notifications come back. Closed apps are not reopened.

<a name="sec-what-game-mode-is-doing"></a>
### What Game Mode is doing

A live log of every action with the time.

- **Does not:** It is a record only.
- **Undo:** 

<a name="sec-automatic"></a>
### Automatic

Rules for starting and stopping Game Mode by itself.

- **Does not:** Nothing starts automatically unless you switch it on.
- **Undo:** 

<a name="sec-custom-choices"></a>
### Custom choices

Which apps to close, which services to pause and which extras to use.

- **Does not:** Protected programs (Windows, anti-cheat, OBS, Discord, audio tools) cannot be closed.
- **Undo:** 

<a name="sec-games-on-this-pc"></a>
### Games on this PC

Games found from your launchers, plus any you add by program name.

- **Does not:** It does not scan or change game files.
- **Undo:** 

## Game Mode options

<a name="gm-gm-autostart"></a>
### Start automatically when a game is detected

Starts the chosen mode when a known game opens.

- **Does not:** Does not close apps when started this way unless the next switch is also on.
- **Undo:** Switch it off.

Declared in [Feature_Game.cs, line 440](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L440):

```csharp
else if (Settings.GetBool("gm_autostart", false))
```

[See the code that applies and undoes this](#code)

<a name="gm-gm-autostart-close"></a>
### Close apps when auto-started

Lets an automatic start also close the apps in your list.

- **Does not:** Does not save your work in those apps.
- **Undo:** Switch it off.

Declared in [Feature_Game.cs, line 534](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L534):

```csharp
if (auto && toClose.Count > 0 && !Settings.GetBool("gm_autostart_close", false))
```

[See the code that applies and undoes this](#code)

<a name="gm-gm-auto"></a>
### End automatically when the game closes

Restores services and notifications shortly after the game exits.

- **Does not:** Does not reopen apps that were closed.
- **Undo:** Switch it off.

Declared in [Feature_Game.cs, line 380](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L380):

```csharp
if (Active && LiveCount == 0 && _sawGame && Settings.GetBool("gm_auto", true))
```

[See the code that applies and undoes this](#code)

<a name="gm-gm-obs-stream"></a>
### Use Streaming mode when OBS is open

Switches Competitive and Heavy to the gentler Streaming mode if OBS is running.

- **Does not:** Does not change any OBS setting.
- **Undo:** Switch it off.

Declared in [Feature_Game.cs, line 262](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L262):

```csharp
if ((m.Id == "competitive" || m.Id == "heavy") && Settings.GetBool("gm_obs_stream", true)) l.Add("If OBS is open: switch to Streaming mode instead");
```

[See the code that applies and undoes this](#code)

<a name="gm-gm-lasso-defer"></a>
### Let Process Lasso handle priorities

Leaves CPU priorities alone when Process Lasso is running.

- **Does not:** Does not change Process Lasso.
- **Undo:** Switch it off.

Declared in [Feature_Game.cs, line 263](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L263):

```csharp
if (Settings.GetBool("gm_lasso_defer", true)) l.Add("If Process Lasso is running: leave all CPU priorities to it");
```

[See the code that applies and undoes this](#code)

<a name="gm-gm-purge"></a>
### Free memory when starting

Releases cached (standby) memory, only when free RAM is under 2 GB.

- **Does not:** Does not empty the memory of open apps. Skipped while OBS runs. Usually does nothing on 16 GB or more.
- **Undo:** Nothing to undo.

Declared in [Feature_Game.cs, line 224](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L224):

```csharp
c.Purge = Settings.GetBool("gm_purge", true);
```

[See the code that applies and undoes this](#code)

<a name="gm-gm-prio"></a>
### Raise the game's CPU priority

Sets the running game to High priority.

- **Does not:** Never Realtime, and never touches anti-cheat. Lasts only while the game runs.
- **Undo:** Switch it off.

Declared in [Feature_Game.cs, line 226](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L226):

```csharp
c.Boost = Settings.GetBool("gm_prio", true) ? "High" : "";
```

[See the code that applies and undoes this](#code)

<a name="gm-gm-gpu"></a>
### Prefer the high-performance GPU

Writes the Windows graphics preference 'High performance' for the game.

- **Does not:** Does not overclock or change driver settings. Only matters with two graphics chips.
- **Undo:** App Profiles: set Graphics card back to Not set.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\DirectX\UserGpuPreferences
    <game .exe path> = GpuPreference=2;
```

Declared in [Feature_Game.cs, line 225](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L225):

```csharp
c.Gpu = Settings.GetBool("gm_gpu", true);
```

[See the code that applies and undoes this](#code)

## Services Game Mode can pause

<a name="gmsvc-wsearch"></a>
### Windows Search indexer

Stops file indexing (disk and CPU use) while you play.

- **Does not:** Only stops it while Game Mode is on. Its start type is not changed and it is never deleted. Services that depend on it may stop with it.
- **Undo:** Stop Game Mode, or restart the PC.

**Exactly what changes on your PC**

```
net stop "WSearch" /y    (when the session starts)
net start "WSearch"      (when it ends)
```

Declared in [Feature_Game.cs, line 185](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L185):

```csharp
new SvcInfo { Name = "WSearch", Title = "Windows Search indexer", Why = "Stops file indexing (disk and CPU use) while you play.", DefaultOn = true },
```

[See the code that applies and undoes this](#code)

<a name="gmsvc-sysmain"></a>
### SysMain (Superfetch)

Stops background memory prefetching.

- **Does not:** Only stops it while Game Mode is on. Its start type is not changed and it is never deleted. Services that depend on it may stop with it.
- **Undo:** Stop Game Mode, or restart the PC.

**Exactly what changes on your PC**

```
net stop "SysMain" /y    (when the session starts)
net start "SysMain"      (when it ends)
```

Declared in [Feature_Game.cs, line 186](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L186):

```csharp
new SvcInfo { Name = "SysMain", Title = "SysMain (Superfetch)", Why = "Stops background memory prefetching.", DefaultOn = true },
```

[See the code that applies and undoes this](#code)

<a name="gmsvc-diagtrack"></a>
### Connected User Experiences and Telemetry

Stops telemetry uploads.

- **Does not:** Only stops it while Game Mode is on. Its start type is not changed and it is never deleted. Services that depend on it may stop with it.
- **Undo:** Stop Game Mode, or restart the PC.

**Exactly what changes on your PC**

```
net stop "DiagTrack" /y    (when the session starts)
net start "DiagTrack"      (when it ends)
```

Declared in [Feature_Game.cs, line 180](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L180):

```csharp
static readonly string[] LightSvcNames = new string[] { "DiagTrack", "WerSvc", "MapsBroker", "DoSvc" };
```

[See the code that applies and undoes this](#code)

<a name="gmsvc-dosvc"></a>
### Delivery Optimization

Stops Windows sharing update files over your network.

- **Does not:** Only stops it while Game Mode is on. Its start type is not changed and it is never deleted. Services that depend on it may stop with it.
- **Undo:** Stop Game Mode, or restart the PC.

**Exactly what changes on your PC**

```
net stop "DoSvc" /y    (when the session starts)
net start "DoSvc"      (when it ends)
```

Declared in [Feature_Game.cs, line 180](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L180):

```csharp
static readonly string[] LightSvcNames = new string[] { "DiagTrack", "WerSvc", "MapsBroker", "DoSvc" };
```

[See the code that applies and undoes this](#code)

<a name="gmsvc-bits"></a>
### Background Intelligent Transfer

Stops background downloads that compete with your game's network traffic.

- **Does not:** Only stops it while Game Mode is on. Its start type is not changed and it is never deleted. Services that depend on it may stop with it.
- **Undo:** Stop Game Mode, or restart the PC.

**Exactly what changes on your PC**

```
net stop "BITS" /y    (when the session starts)
net start "BITS"      (when it ends)
```

Declared in [Feature_Game.cs, line 189](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L189):

```csharp
new SvcInfo { Name = "BITS", Title = "Background Intelligent Transfer", Why = "Stops background downloads that compete with your game's network traffic.", DefaultOn = true },
```

[See the code that applies and undoes this](#code)

<a name="gmsvc-wuauserv"></a>
### Windows Update

Pauses update downloads until the session ends (it is started again afterwards).

- **Does not:** Only stops it while Game Mode is on. Its start type is not changed and it is never deleted. Services that depend on it may stop with it.
- **Undo:** Stop Game Mode, or restart the PC.

**Exactly what changes on your PC**

```
net stop "wuauserv" /y    (when the session starts)
net start "wuauserv"      (when it ends)
```

Declared in [Feature_Game.cs, line 190](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L190):

```csharp
new SvcInfo { Name = "wuauserv", Title = "Windows Update", Why = "Pauses update downloads until the session ends (it is started again afterwards).", DefaultOn = false },
```

[See the code that applies and undoes this](#code)

<a name="gmsvc-wersvc"></a>
### Windows Error Reporting

Stops crash-report uploads during play.

- **Does not:** Only stops it while Game Mode is on. Its start type is not changed and it is never deleted. Services that depend on it may stop with it.
- **Undo:** Stop Game Mode, or restart the PC.

**Exactly what changes on your PC**

```
net stop "WerSvc" /y    (when the session starts)
net start "WerSvc"      (when it ends)
```

Declared in [Feature_Game.cs, line 180](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L180):

```csharp
static readonly string[] LightSvcNames = new string[] { "DiagTrack", "WerSvc", "MapsBroker", "DoSvc" };
```

[See the code that applies and undoes this](#code)

<a name="gmsvc-mapsbroker"></a>
### Downloaded Maps Manager

Rarely needed; stops map updates.

- **Does not:** Only stops it while Game Mode is on. Its start type is not changed and it is never deleted. Services that depend on it may stop with it.
- **Undo:** Stop Game Mode, or restart the PC.

**Exactly what changes on your PC**

```
net stop "MapsBroker" /y    (when the session starts)
net start "MapsBroker"      (when it ends)
```

Declared in [Feature_Game.cs, line 180](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L180):

```csharp
static readonly string[] LightSvcNames = new string[] { "DiagTrack", "WerSvc", "MapsBroker", "DoSvc" };
```

[See the code that applies and undoes this](#code)

<a name="gmsvc-spooler"></a>
### Print Spooler

Only pause this if you are not printing.

- **Does not:** Only stops it while Game Mode is on. Its start type is not changed and it is never deleted. Services that depend on it may stop with it.
- **Undo:** Stop Game Mode, or restart the PC.

**Exactly what changes on your PC**

```
net stop "Spooler" /y    (when the session starts)
net start "Spooler"      (when it ends)
```

Declared in [Feature_Game.cs, line 193](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L193):

```csharp
new SvcInfo { Name = "Spooler", Title = "Print Spooler", Why = "Only pause this if you are not printing.", DefaultOn = false }
```

[See the code that applies and undoes this](#code)

<a name="code"></a>
## The code that makes the changes

Copied from the source of version 1.3.0. Open a block to read it, or follow the link to the file on GitHub.

<details>
<summary><code>GameMode.Start</code> in Feature_Game.cs, lines 507-508</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L507-L508)

```csharp
/// <summary>Starts the selected mode. Safe to call from any thread.</summary>
public static string Start() { return Start(false); }
```

</details>

<details>
<summary><code>GameMode.Start</code> in Feature_Game.cs, lines 510-636</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L510-L636)

```csharp
/// <summary>Starts the selected mode. auto = started by game detection (apps are then only closed if the user allowed it).</summary>
public static string Start(bool auto)
{
    lock (_modeLock)
    {
        if (Active) return "Game Mode is already on.";
        GmMode m = Effective(Selected);
        // Streaming safety: with OBS open, Competitive/Heavy would purge memory and leave OBS at normal priority
        if ((m.Id == "competitive" || m.Id == "heavy") && Settings.GetBool("gm_obs_stream", true) && ObsRunning())
        {
            Say("OBS is running, so Streaming mode is used instead of " + m.Title + " (nothing is purged, OBS gets Above Normal)");
            m = Modes.First(x => x.Id == "streaming");
        }
        _run = m;
        _closedNames.Clear(); _stoppedNames.Clear(); _boosted.Clear(); _freedMb = 0;
        _peakName = ""; _peakCpu = _peakGpu = _peakRam = _peakVram = 0;
        Say("Starting " + m.Title + " mode" + (auto ? " (auto-start: a game was detected)" : ""));
        SessionBegin();
        RamCheck();
        bool lasso = LassoDefers();
        if (lasso) Say("Process Lasso is running: CPU priorities (game, OBS, browsers) are left to it so the two tools do not fight");

        // 1. close chosen apps
        List<string> toClose = AppsFor(m);
        if (auto && toClose.Count > 0 && !Settings.GetBool("gm_autostart_close", false))
        {
            Say("Auto-start: no apps are closed (turn on 'Close apps when auto-started' to allow it)");
            toClose = new List<string>();
        }
        foreach (string name in toClose)
        {
            try
            {
                Process[] ps = Process.GetProcessesByName(name);
                if (ps.Length == 0) continue;
                double mb = 0;
                foreach (Process p in ps) { try { mb += p.WorkingSet64 / 1048576.0; } catch { } }
                Say("Closing " + name + " (" + ps.Length + " process" + (ps.Length == 1 ? "" : "es") + ", " + Util.MB(mb) + ")");
                foreach (Process p in ps) { try { p.CloseMainWindow(); } catch { } }
                for (int i = 0; i < 8; i++) { System.Threading.Thread.Sleep(250); if (ps.All(p => { try { return p.HasExited; } catch { return true; } })) break; }
                bool forced = false;
                foreach (Process p in ps) { try { if (!p.HasExited) { p.Kill(); forced = true; } } catch { } }
                bool still = Process.GetProcessesByName(name).Length > 0;
                foreach (Process p in ps) p.Dispose();
                if (still) Say("   " + name + " is still running (it may restart itself)");
                else { _closedNames.Add(name); Say("   closed" + (forced ? " (had to force it)" : "")); }
            }
            catch (Exception ex) { Say("   could not close " + name + ": " + ex.Message); }
        }

        // 2. pause chosen services
        List<string> stopped = new List<string>();
        foreach (string svc in SvcsFor(m))
        {
            if (!SvcExists(svc) || !SvcRunning(svc)) continue;
            Say("Pausing service " + svc);
            Util.Run("net.exe", "stop \"" + svc + "\" /y", 30000);
            if (!SvcRunning(svc)) { stopped.Add(svc); Say("   stopped"); }
            else Say("   could not stop it (Windows keeps it running)");
        }
        _stoppedNames = stopped;
        Settings.Set("gm_paused", string.Join(",", stopped.ToArray()));

        // 3. memory
        // Never empties the working sets of running apps (that pushes OBS, Discord and the game
        // out of RAM and they stutter while it pages back in). Only the standby cache is released,
        // and only when RAM is actually low and nothing is streaming or recording.
        if (m.Purge)
        {
            double avail = AvailMB();
            if (ObsRunning())
                Say("Memory: left alone because OBS is running (clearing memory mid-stream can cause dropped frames)");
            else if (avail >= PurgeBelowMB)
                Say("Memory: left alone, " + Util.MB(avail) + " is already free (only cleared below " + Util.MB(PurgeBelowMB) + ")");
            else
            {
                Native.MemoryCommand(4);
                _freedMb = Math.Max(0, AvailMB() - avail);
                Say("Memory: released standby cache because free RAM was low. Free RAM went up by " + Util.MB(_freedMb));
            }
        }

        // 4. lower background launchers/browsers
        if (m.LowerBg && lasso) Say("Priority: launchers and browsers left to Process Lasso");
        else if (m.LowerBg)
        {
            int n = 0;
            foreach (string name in LowerNames)
            {
                foreach (Process p in Process.GetProcessesByName(name))
                {
                    try { if (p.PriorityClass != ProcessPriorityClass.BelowNormal) { p.PriorityClass = ProcessPriorityClass.BelowNormal; n++; } } catch { }
                    finally { p.Dispose(); }
                }
            }
            Say(n > 0 ? "Priority: lowered " + n + " launcher/browser processes to Below Normal" : "Priority: no launcher or browser processes needed lowering");
        }

        // 5. OBS
        if (m.ObsUp && lasso) Say("Priority: OBS left to Process Lasso");
        else if (m.ObsUp)
        {
            int n = 0;
            foreach (string name in new string[] { "obs64", "obs32", "streamlabs desktop" })
                foreach (Process p in Process.GetProcessesByName(name))
                {
                    try { p.PriorityClass = ProcessPriorityClass.AboveNormal; n++; } catch { }
                    finally { p.Dispose(); }
                }
            Say(n > 0 ? "Priority: OBS set to Above Normal" : "OBS is not running (it will not be touched later either)");
        }

        // 6. notifications
        if (m.Quiet) QuietOn();

        Active = true;
        Since = DateTime.Now;
        Summary = "Closed " + _closedNames.Count + " app" + (_closedNames.Count == 1 ? "" : "s") + ", paused " + stopped.Count + " service" + (stopped.Count == 1 ? "" : "s") + (_freedMb > 0 ? ", freed " + Util.MB(_freedMb) + " of RAM" : "") + "."
            + (_ramWarn.Length > 0 ? "  " + _ramWarn + "." : "");
        Settings.SetBool("gm_active", true);
        Say("Game Mode is on. " + Summary);
        Detected cur = CurrentGame;
        if (cur != null) ApplyToGame(cur); else Say("Waiting for a game to start...");
        Action c = Changed; if (c != null) c();
        return Summary;
    }
}
```

</details>

<details>
<summary><code>GameMode.ApplyToGame</code> in Feature_Game.cs, lines 638-668</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L638-L668)

```csharp
static void ApplyToGame(Detected d)
{
    GmMode m = _run ?? Effective(Selected);
    if (IsNotTheGame(d.Name)) { Say("Skipped " + d.Name + ": anti-cheat or helper, never changed"); return; }
    lock (_boosted) { if (_boosted.Contains(d.Pid)) return; _boosted.Add(d.Pid); }
    if (m.Boost == "High" && LassoDefers())
        Say("Priority: " + d.Name + " left to Process Lasso");
    else if (m.Boost == "High")
    {
        int ok = 0; string back = "";
        foreach (Process p in Process.GetProcessesByName(d.Name))
        {
            try { p.PriorityClass = ProcessPriorityClass.High; p.Refresh(); back = p.PriorityClass.ToString(); ok++; } catch { }
            finally { p.Dispose(); }
        }
        Say(ok > 0 ? "Priority: " + d.Name + " set to High (read back: " + back + ")" : "Priority: could not change " + d.Name + " (Windows refused)");
    }
    if (m.Gpu && !string.IsNullOrEmpty(d.Path))
    {
        try
        {
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences"))
            {
                object cur = k.GetValue(d.Path);
                if (cur == null) { k.SetValue(d.Path, "GpuPreference=2;", RegistryValueKind.String); Say("Graphics: " + d.Name + " set to High performance GPU (this Windows setting stays after the game closes)"); }
                else Say("Graphics: " + d.Name + " already has a GPU preference (" + cur + "), left as it is");
            }
        }
        catch (Exception ex) { Say("Graphics: could not set GPU preference (" + ex.Message + ")"); }
    }
}
```

</details>

<details>
<summary><code>GameMode.End</code> in Feature_Game.cs, lines 670-709</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L670-L709)

```csharp
public static string End()
{
    lock (_modeLock)
    {
        if (!Active) return "Game Mode is off.";
        Say("Ending Game Mode");
        int n = 0;
        List<string> notBack = new List<string>();
        string left = Settings.Get("gm_paused", "");
        foreach (string s in left.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            Util.Run("net.exe", "start \"" + s + "\"", 30000);
            bool up = SvcRunning(s);
            Say("Service " + s + (up ? " started again" : " could not be started (it will start on demand)"));
            if (up) n++; else notBack.Add(s);
        }
        Settings.Set("gm_paused", "");
        RestoreToast();
        TimeSpan dur = DateTime.Now - Since;
        StringBuilder r = new StringBuilder();
        r.AppendLine("Last session: " + Since.ToString("dd MMM HH:mm") + ", " + _run.Title + " mode, lasted " + dur.ToString(@"hh\:mm\:ss"));
        r.AppendLine(_peakName.Length > 0 ? "Game: " + _peakName + "  -  peak CPU " + _peakCpu.ToString("0") + "%, peak GPU " + _peakGpu.ToString("0") + "%, peak RAM " + Util.MB(_peakRam) + (_peakVram > 1 ? ", peak VRAM " + Util.MB(_peakVram) : "") + " (measured while it ran)" : "No game was detected during this session.");
        r.AppendLine("Closed: " + (_closedNames.Count == 0 ? "nothing" : string.Join(", ", _closedNames.ToArray())));
        r.AppendLine("Paused services: " + (_stoppedNames.Count == 0 ? "none" : string.Join(", ", _stoppedNames.ToArray())
            + (notBack.Count == 0 ? "  (all started again)" : "  (not running again: " + string.Join(", ", notBack.ToArray()) + ", Windows starts them when needed)")));
        r.Append(SessionRamLines());
        r.Append("RAM freed at start: " + (_freedMb > 0 ? Util.MB(_freedMb) : "n/a"));
        LastReport = r.ToString();
        // stored on one line: settings.ini is key=value per line, so a multi-line value lost everything after line 1
        Settings.Set("gm_last", LastReport.Replace("\r\n", "\\n").Replace("\n", "\\n"));
        try { if (_csv.Length > 0) File.AppendAllText(_csv, "# " + LastReport.Replace("\r\n", "\r\n# ") + "\r\n", Encoding.ASCII); } catch { }
        Active = false;
        _sawGame = false;
        Summary = "Restored " + n + " service" + (n == 1 ? "" : "s") + (notBack.Count > 0 ? ", " + notBack.Count + " not running yet (" + string.Join(", ", notBack.ToArray()) + ")" : "") + ".";
        Settings.SetBool("gm_active", false);
        Say("Game Mode is off. " + Summary);
        Action c = Changed; if (c != null) c();
        return Summary;
    }
}
```

</details>

<details>
<summary><code>GameMode.QuietOn</code> in Feature_Game.cs, lines 476-489</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L476-L489)

```csharp
static void QuietOn()
{
    try
    {
        using (RegistryKey k = Registry.CurrentUser.CreateSubKey(ToastKey))
        {
            object cur = k.GetValue("ToastEnabled");
            if (Settings.Get("gm_toast_bk", "") == "") Settings.Set("gm_toast_bk", cur == null ? "ABSENT" : "V:" + cur);
            k.SetValue("ToastEnabled", 0, RegistryValueKind.DWord);
            Say("Notifications: pop-ups turned off (was " + (cur == null ? "default on" : cur.ToString() == "0" ? "off" : "on") + ")");
        }
    }
    catch (Exception ex) { Say("Notifications: could not change (" + ex.Message + ")"); }
}
```

</details>

<details>
<summary><code>GameMode.RestoreToast</code> in Feature_Game.cs, lines 490-505</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L490-L505)

```csharp
static void RestoreToast()
{
    string bk = Settings.Get("gm_toast_bk", "");
    if (bk == "") return;
    try
    {
        using (RegistryKey k = Registry.CurrentUser.CreateSubKey(ToastKey))
        {
            if (bk == "ABSENT") k.DeleteValue("ToastEnabled", false);
            else k.SetValue("ToastEnabled", int.Parse(bk.Substring(2)), RegistryValueKind.DWord);
        }
        Settings.Set("gm_toast_bk", "");
        Say("Notifications: put back to how they were");
    }
    catch (Exception ex) { Say("Notifications: could not restore (" + ex.Message + ")"); }
}
```

</details>

<details>
<summary><code>GameMode.RestoreIfLeftOver</code> in Feature_Game.cs, lines 457-473</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Game.cs#L457-L473)

```csharp
public static void RestoreIfLeftOver()
{
    // if the app was closed while Game Mode was active, give services and notifications back
    try
    {
        string left = Settings.Get("gm_paused", "");
        if (left.Length > 0 && !Active)
        {
            foreach (string s in left.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                Util.Run("net.exe", "start \"" + s + "\"", 30000);
            Settings.Set("gm_paused", "");
            Log.Info("Restored leftover paused services: " + left);
        }
        RestoreToast();
    }
    catch (Exception ex) { Log.Err(ex); }
}
```

</details>
