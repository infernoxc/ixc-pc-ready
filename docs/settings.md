# About and Settings

[All pages](README.md) | [Download](https://github.com/infernoxc/ixc-pc-ready/releases/latest)

App settings, updating the app itself, and backup of your choices.

**What it does not do:** It does not collect or send data about you.

**How to undo:** 

## On this page

**Sections of this page:** [App updates](#sec-updates), [Behaviour](#sec-behaviour), [Backup and restore](#sec-backup-and-restore), [Performance of this app](#sec-performance-of-this-app), [What this app will and will not do](#sec-what-this-app-will-and-will-not-do), [Files](#sec-files), [Restore points](#sec-restore-points)

**Buttons:** [Reset everything this app changed](#btn-resetall)

**Settings:** [Keep running in the tray](#set-tray), [Start with Windows](#set-autostart), [Check when the app starts](#set-updatecheck), [Sensor refresh rate](#set-interval), [Restore point before changes](#set-restoreauto)

[The code that makes the changes](#code)

## Sections of this page

<a name="sec-updates"></a>
### App updates

Checks GitHub Releases, downloads the new IXC-PC-Ready.exe, checks its SHA-256 against the published one, replaces the old file and restarts.

- **Does not:** Nothing is installed without your click. The checksum proves the download matches the release; the app is not code-signed.
- **Undo:** Download an older version from the Releases page.

<a name="sec-behaviour"></a>
### Behaviour

Tray and start-up choices.

- **Does not:** Both are off until you turn them on.
- **Undo:** 

<a name="sec-backup-and-restore"></a>
### Backup and restore

Saves your settings and app profiles to a file, or loads them.

- **Does not:** Does not back up Windows or your files.
- **Undo:** Importing keeps a backup of the current settings.

<a name="sec-performance-of-this-app"></a>
### Performance of this app

Makes the app lighter on weak PCs.

- **Does not:** Does not affect your games.
- **Undo:** 

<a name="sec-what-this-app-will-and-will-not-do"></a>
### What this app will and will not do

The safety rules of the app.

- **Does not:** It is text only.
- **Undo:** 

<a name="sec-files"></a>
### Files

Where the app keeps its settings, backups and log.

- **Does not:** It is text only.
- **Undo:** 

<a name="sec-restore-points"></a>
### Restore points

Makes a Windows restore point before the first change in each session, and lets you make one any time.

- **Does not:** Does not back up your documents and does not bring back deleted temporary files. Windows decides how long it keeps old points.
- **Undo:** Open System Restore and pick a point.

**Exactly what changes on your PC**

```
Checkpoint-Computer -Description 'IXC PC Ready before changes'
```

## Buttons

<a name="btn-resetall"></a>
### Reset everything this app changed

Puts Smart Tune settings, app profiles, services, startup items, overlays, DNS and virtual memory back to their saved originals.

- **Does not:** Does not reinstall removed apps, bring back deleted files or undo installed updates. Things changed outside this app are left as they are.
- **Undo:** Apply the settings again, or use System Restore.

[See the code that applies and undoes this](#code)

## Settings

<a name="set-tray"></a>
### Keep running in the tray

Closing the window hides the app next to the clock.

- **Does not:** Does not start it with Windows.
- **Undo:** Switch it off.

[See the code that applies and undoes this](#code)

<a name="set-autostart"></a>
### Start with Windows

Opens the app quietly in the tray after you sign in.

- **Does not:** Does not change anything else at start-up. Off by default.
- **Undo:** Switch it off.

**Exactly what changes on your PC**

```
Task Scheduler task 'IXC PC Ready' running IXC-PC-Ready.exe --tray
```

[See the code that applies and undoes this](#code)

<a name="set-updatecheck"></a>
### Check when the app starts

Looks on GitHub for a newer version when the app opens.

- **Does not:** Does not download or install without your click. Off by default.
- **Undo:** Switch it off.

**Exactly what changes on your PC**

```
GET https://api.github.com/repos/infernoxc/ixc-pc-ready/releases/latest
```

[See the code that applies and undoes this](#code)

<a name="set-interval"></a>
### Sensor refresh rate

How often temperatures and usage are read.

- **Does not:** Nothing is read while the window is hidden unless Game Mode is on.
- **Undo:** Choose another rate.

[See the code that applies and undoes this](#code)

<a name="set-restoreauto"></a>
### Restore point before changes

On: a restore point is made before the first change in each session.

- **Does not:** Off does not delete existing points.
- **Undo:** Reset turns it on.

[See the code that applies and undoes this](#code)

<a name="updating"></a>
## How updating works

1. **Check for update** asks GitHub for the latest release of this repository.
2. If it is newer, the app downloads `IXC-PC-Ready.exe` and its `.sha256` file, and refuses the download if they do not match.
3. The new file takes the place of the old one and the app opens again. Your settings and saved originals stay.

The check can be switched off in Settings. Nothing about your PC is sent.

<a name="code"></a>
## The code that makes the changes

Copied from the source of version 1.3.0. Open a block to read it, or follow the link to the file on GitHub.

<details>
<summary><code>Safety.Ready</code> in Safety.cs, lines 23-37</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Safety.cs#L23-L37)

```csharp
/// <summary>
/// Call before changing Windows. The first time in a run it makes a restore point and waits for it.
/// False means the person chose not to go on. Every setting also keeps its own saved original.
/// </summary>
public static bool Ready()
{
    if (_done || !Auto) return true;
    bool ok; string msg = CreateWithWindow(out ok);
    if (ok) { _done = true; TuneKit.Record(msg); return true; }
    MessageBoxResult r = Dlg.Show(msg + "\n\nGo on without a restore point? The app still saves the original value of each setting, so its Reset buttons work.\n\nTo fix restore points: Settings & About > Restore points > Open System Protection.",
        Brand.Name, MessageBoxButton.YesNo, MessageBoxImage.Warning);
    if (r != MessageBoxResult.Yes) return false;
    _done = true;
    return true;
}
```

</details>

<details>
<summary><code>Safety.ResetEverything</code> in Safety.cs, lines 125-166</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Safety.cs#L125-L166)

```csharp
/// <summary>Puts back every Windows change that has a saved original. Returns one line per area.</summary>
public static List<string> ResetEverything()
{
    List<string> done = new List<string>();
    Action<string, Func<string>> step = delegate(string name, Func<string> f)
    {
        try { done.Add(name + ": " + f()); }
        catch (Exception ex) { Log.Err("reset all " + name, ex); done.Add(name + ": FAILED - " + ex.Message); }
    };
    step("Smart Tune", delegate
    {
        int n = 0, bad = 0;
        foreach (Tweak t in TuneKit.Build(new HardwareInfo()))
        {
            if (t.AppSet == null || !t.AppSet()) continue;
            try { t.Off(); n++; } catch (Exception ex) { bad++; Log.Err("reset " + t.Id, ex); }
        }
        return n + " setting(s) put back" + (bad > 0 ? ", " + bad + " failed" : "");
    });
    step("App profiles", delegate { return ProfileEngine.ResetAll() + " program(s) put back"; });
    step("Services", delegate
    {
        List<SvcEntry> l = SvcKit.Catalog(); SvcKit.Read(l);
        int n = 0;
        foreach (SvcEntry s in l) if (s.Exists && SvcKit.Changed(s) && SvcKit.Restore(s) == null) n++;
        return n + " restored";
    });
    step("Startup", delegate { return StartMgr.ResetAll() + " item(s) put back"; });
    step("Game overlays", delegate
    {
        int n = 0;
        foreach (OverlaySource s in OverlayKit.Scan())
            foreach (string f in s.Files) if (OverlayKit.IsBlocked(f) && OverlayKit.SetBlocked(f, false) == null) n++;
        foreach (VkLayer l in OverlayKit.Layers()) if (OverlayKit.ResetLayer(l)) n++;
        return n + " allowed again";
    });
    step("Taskbar", delegate { return TaskbarKit.ResetAll() + " setting(s) put back"; });
    step("DNS", delegate { if (!DnsKit.HasBackup()) return "not changed by this app"; return DnsKit.Restore() ?? "put back"; });
    step("Virtual memory", delegate { if (Settings.Get("pagefile_backup", "") == "") return "not changed by this app"; return PagefileKit.Undo() ?? "put back (restart to apply)"; });
    TuneKit.Record("Reset everything: " + string.Join("; ", done.ToArray()));
    return done;
}
```

</details>

<details>
<summary><code>UpdatePicks.RestorePoint</code> in Feature_UpdExtras.cs, lines 60-61</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_UpdExtras.cs#L60-L61)

```csharp
/// <summary>Returns a plain sentence; ok is false only when no usable restore point exists.</summary>
public static string RestorePoint(out bool ok) { return RestorePoint("IXC PC Ready before updates", out ok); }
```

</details>

<details>
<summary><code>UpdatePicks.RestorePoint</code> in Feature_UpdExtras.cs, lines 63-72</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_UpdExtras.cs#L63-L72)

```csharp
public static string RestorePoint(string name, out bool ok)
{
    ok = false;
    string script = "$ErrorActionPreference='Stop'; try { $b=@(Get-ComputerRestorePoint).Count; $l=@(Get-ComputerRestorePoint | Select-Object -Last 1).SequenceNumber; Checkpoint-Computer -Description '" + name + "' -RestorePointType APPLICATION_INSTALL -WarningAction SilentlyContinue; $n=@(Get-ComputerRestorePoint | Select-Object -Last 1).SequenceNumber; if($n -ne $l){'NEW'} elseif($b -gt 0){'RECENT'} else {'NONE'} } catch { 'ERR ' + $_.Exception.Message }";
    Util.RunResult r = Util.Run("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"" + script + "\"", 180000);
    string o = (r.Out ?? "").Trim();
    if (o.EndsWith("NEW")) { ok = true; return "Restore point created."; }
    if (o.EndsWith("RECENT")) { ok = true; return "Windows already has a recent restore point, so it did not add another."; }
    return "Could not make a restore point" + (o.StartsWith("ERR ") ? ": " + o.Substring(4) : ".");
}
```

</details>

<details>
<summary><code>Updater.Check</code> in Updater.cs, lines 63-98</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Updater.cs#L63-L98)

```csharp
public static UpdateInfo Check()
{
    UpdateInfo u = new UpdateInfo();
    try
    {
        string json = GetText(Api);
        JavaScriptSerializer js = new JavaScriptSerializer();
        Dictionary<string, object> d = (Dictionary<string, object>)js.DeserializeObject(json);
        u.Tag = Convert.ToString(d["tag_name"]);
        u.Notes = d.ContainsKey("body") ? Convert.ToString(d["body"]) : "";
        u.PageUrl = d.ContainsKey("html_url") ? Convert.ToString(d["html_url"]) : Brand.RepoUrl;
        u.Latest = Parse(u.Tag);
        if (u.Latest == null) { u.Error = "The latest release has no version number in its tag (" + u.Tag + ")."; return u; }
        object[] assets = d.ContainsKey("assets") ? d["assets"] as object[] : null;
        if (assets != null)
            foreach (object o in assets)
            {
                Dictionary<string, object> a = (Dictionary<string, object>)o;
                string name = Convert.ToString(a["name"]), url = Convert.ToString(a["browser_download_url"]);
                if (string.Equals(name, "IXC-PC-Ready.exe", StringComparison.OrdinalIgnoreCase)) { u.ExeUrl = url; try { u.ExeSize = Convert.ToInt64(a["size"]); } catch { } }
                else if (string.Equals(name, "IXC-PC-Ready.exe.sha256", StringComparison.OrdinalIgnoreCase)) u.HashUrl = url;
            }
        Version cur = Parse(Brand.Version);
        u.Newer = cur != null && u.Latest > cur;
        u.Ok = true;
    }
    catch (WebException ex)
    {
        HttpWebResponse r = ex.Response as HttpWebResponse;
        u.Error = r != null && r.StatusCode == HttpStatusCode.NotFound ? "No release has been published yet."
            : r != null && (r.StatusCode == HttpStatusCode.Forbidden || (int)r.StatusCode == 429) ? "GitHub is limiting requests from your connection right now. Try again in an hour."
            : "Could not reach GitHub: " + ex.Message;
    }
    catch (Exception ex) { u.Error = "Could not check for updates: " + ex.Message; Log.Err("update check", ex); }
    return u;
}
```

</details>

<details>
<summary><code>Updater.Install</code> in Updater.cs, lines 100-145</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Updater.cs#L100-L145)

```csharp
/// <summary>Downloads, verifies and swaps the program file. Returns null when the new version is ready to start.</summary>
public static string Install(UpdateInfo u, out string newExe)
{
    newExe = null;
    try
    {
        if (u == null || !u.Ok || !u.Newer) return "There is no newer version to install.";
        if (string.IsNullOrEmpty(u.ExeUrl)) return "The release has no IXC-PC-Ready.exe file attached.";
        if (string.IsNullOrEmpty(u.HashUrl)) return "The release has no published SHA-256 file, so the download cannot be verified. Nothing was installed.";
        if (!u.ExeUrl.StartsWith("https://github.com/", StringComparison.OrdinalIgnoreCase) || !u.HashUrl.StartsWith("https://github.com/", StringComparison.OrdinalIgnoreCase))
            return "The download is not hosted on GitHub. Nothing was installed.";

        string expected = Regex.Match(GetText(u.HashUrl), @"\b[0-9a-fA-F]{64}\b").Value.ToLowerInvariant();
        if (expected.Length != 64) return "The published SHA-256 file is not valid. Nothing was installed.";

        string self = Assembly.GetExecutingAssembly().Location;
        string dir = Path.GetDirectoryName(self);
        string tmp = Path.Combine(dir, "IXC-PC-Ready.update.tmp");
        using (WebResponse w = Req(u.ExeUrl).GetResponse())
        using (Stream rs = w.GetResponseStream())
        using (FileStream fs = new FileStream(tmp, FileMode.Create, FileAccess.Write))
            rs.CopyTo(fs);

        string actual;
        using (FileStream fs = File.OpenRead(tmp))
        using (SHA256 sha = SHA256.Create())
            actual = BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "").ToLowerInvariant();
        if (actual != expected) { try { File.Delete(tmp); } catch { } return "The download does not match its published SHA-256, so it was discarded. Nothing was installed."; }

        byte[] head = new byte[2];
        using (FileStream fs = File.OpenRead(tmp)) fs.Read(head, 0, 2);
        if (head[0] != 'M' || head[1] != 'Z') { try { File.Delete(tmp); } catch { } return "The download is not a Windows program. Nothing was installed."; }

        // a running program cannot be overwritten but it can be renamed: keep the old one until the new one has started
        string old = self + ".old";
        if (File.Exists(old)) File.Delete(old);
        File.Move(self, old);
        try { File.Move(tmp, self); }
        catch { File.Move(old, self); throw; }
        newExe = self;
        Log.Info("Updated to " + u.Tag + " (sha256 verified)");
        return null;
    }
    catch (UnauthorizedAccessException) { return "Windows would not let the program file be replaced. Run the app as administrator and try again."; }
    catch (Exception ex) { Log.Err("update install", ex); return "The update failed: " + ex.Message + " Your current version was not changed."; }
}
```

</details>

<details>
<summary><code>Updater.TakeSingleInstance</code> in Updater.cs, lines 154-165</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Updater.cs#L154-L165)

```csharp
/// <summary>
/// One copy of the app at a time. After an update the old copy is still closing while the new one starts,
/// so the new one waits for it instead of giving up. Null means another copy is running.
/// </summary>
public static System.Threading.Mutex TakeSingleInstance(string name, int waitMs)
{
    System.Threading.Mutex m = new System.Threading.Mutex(false, name);
    try { if (m.WaitOne(waitMs)) return m; }
    catch (System.Threading.AbandonedMutexException) { return m; }
    m.Close();
    return null;
}
```

</details>

<details>
<summary><code>AutoStart.Enable</code> in Feature_About.cs, lines 26-31</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_About.cs#L26-L31)

```csharp
public static string Enable()
{
    string exe = Assembly.GetExecutingAssembly().Location;
    Util.RunResult r = Util.Run("schtasks.exe", "/Create /TN \"" + TaskName + "\" /TR \"\\\"" + exe + "\\\" --tray\" /SC ONLOGON /RL HIGHEST /F", 20000);
    return r.Code == 0 ? null : ((r.Out ?? "") + (r.Err ?? "")).Trim();
}
```

</details>

<details>
<summary><code>AutoStart.Disable</code> in Feature_About.cs, lines 33-37</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_About.cs#L33-L37)

```csharp
public static string Disable()
{
    Util.RunResult r = Util.Run("schtasks.exe", "/Delete /TN \"" + TaskName + "\" /F", 15000);
    return r.Code == 0 ? null : ((r.Out ?? "") + (r.Err ?? "")).Trim();
}
```

</details>
