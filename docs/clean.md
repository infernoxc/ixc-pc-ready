# Clean and Optimize

[All pages](README.md) | [Download](https://github.com/infernoxc/ixc-pc-ready/releases/latest)

Deletes the temporary files and caches you tick, frees cached memory and runs SSD TRIM.

**What it does not do:** It does not touch your documents, pictures, saved games or sign-ins. Deleted files cannot be brought back.

**How to undo:** Not possible for deleted files. They are temporary files that get rebuilt.

## On this page

**Sections of this page:** [Scheduled cleanup](#sec-scheduled-cleanup), [Detailed log](#sec-detailed-log), [Graphics caches](#sec-graphics-caches--troubleshooting-only)

**Cleaning items:** [User temporary files](#clean-temp-user), [Windows temporary files](#clean-temp-win), [Thumbnail and icon cache](#clean-thumbs), [Windows logs](#clean-wlogs), [Crash dumps and error reports](#clean-dumps), [Recycle Bin](#clean-recycle), [Prefetch](#clean-prefetch), [AMD shader cache](#clean-sh-amd), [NVIDIA shader cache](#clean-sh-nv), [Intel graphics cache](#clean-sh-intel), [DirectX shader cache](#clean-sh-d3d), [Game logs and crash folders](#clean-glogs), [App caches (Discord, Steam browser, Teams)](#clean-appcache), [Browser caches](#clean-browser), [Windows Update download cache](#clean-wu), [Delivery Optimization cache](#clean-do), [Windows component store cleanup](#clean-dism), [Event logs](#clean-events), [Free memory now](#clean-ram), [SSD TRIM](#clean-trim)

[The code that makes the changes](#code)

## Sections of this page

<a name="sec-scheduled-cleanup"></a>
### Scheduled cleanup

Optionally runs the routine items weekly or monthly.

- **Does not:** Never cleans shader caches or the Recycle Bin on a schedule. Off by default.
- **Undo:** Choose Off.

**Exactly what changes on your PC**

```
Task Scheduler task 'IXC PC Ready Cleanup' running IXC-PC-Ready.exe --cleanup
```

<a name="sec-detailed-log"></a>
### Detailed log

Every step, skipped file and error.

- **Does not:** It is a record only.
- **Undo:** 

<a name="sec-graphics-caches--troubleshooting-only"></a>
### Graphics caches

Shader caches, for fixing glitches.

- **Does not:** Cleaning them does not make games faster.
- **Undo:** 

## Cleaning items

<a name="clean-temp-user"></a>
### User temporary files

Deletes leftovers of installers and apps in your temp folder.

- **Does not:** Keeps files used in the last 30 minutes and files in use.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
%TEMP%\*
```

Declared in [Feature_Clean.cs, line 426](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L426-L427):

```csharp
Add(l, "Temporary files", "temp-user", "User temporary files", "Leftovers from installers and apps in your temp folder. Files used in the last 30 minutes are kept.", "Low", true, true, false,
    j => ScanDir(temp, j), j => DelMany(new string[] { temp }, 30, j));
```

[See the code that applies and undoes this](#code)

<a name="clean-temp-win"></a>
### Windows temporary files

Deletes system-wide temporary files.

- **Does not:** Keeps files used in the last 30 minutes and files in use.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
C:\Windows\Temp\*
```

Declared in [Feature_Clean.cs, line 428](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L428-L429):

```csharp
Add(l, "Temporary files", "temp-win", "Windows temporary files", "System-wide temporary files. Files used in the last 30 minutes are kept.", "Low", true, true, false,
    j => ScanDir(tWin, j), j => DelMany(new string[] { tWin }, 30, j));
```

[See the code that applies and undoes this](#code)

<a name="clean-thumbs"></a>
### Thumbnail and icon cache

Deletes Explorer's picture previews cache.

- **Does not:** Does not delete your pictures. Folders redraw previews once.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
%LOCALAPPDATA%\Microsoft\Windows\Explorer\*cache_*.db
```

Declared in [Feature_Clean.cs, line 430](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L430-L431):

```csharp
Add(l, "Temporary files", "thumbs", "Thumbnail and icon cache", "Explorer rebuilds it when you open folders. Skipped files are ones Explorer is using.", "Low", true, true, false,
    j => FilesSize(Path.Combine(Local, @"Microsoft\Windows\Explorer"), "*cache_*.db", j), j => DeleteFiles(Path.Combine(Local, @"Microsoft\Windows\Explorer"), "*cache_*.db", j));
```

[See the code that applies and undoes this](#code)

<a name="clean-wlogs"></a>
### Windows logs

Deletes old servicing logs.

- **Does not:** Keeps logs newer than 7 days and does not touch Event Viewer.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
C:\Windows\Logs\CBS and \DISM, older than 7 days
```

Declared in [Feature_Clean.cs, line 433](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L433-L434):

```csharp
Add(l, "Temporary files", "wlogs", "Windows logs", "Old servicing and DISM logs, older than 7 days. Event logs are a separate item.", "Low", true, true, false,
    j => ScanMany(Existing(wlogs), j), j => DelMany(Existing(wlogs), 7 * 24 * 60, j));
```

[See the code that applies and undoes this](#code)

<a name="clean-dumps"></a>
### Crash dumps and error reports

Deletes memory dumps and error reports.

- **Does not:** Do not use it while you are still investigating a crash. Not ticked by default.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
C:\Windows\Minidump, MEMORY.DMP, %LOCALAPPDATA%\CrashDumps, ProgramData\Microsoft\Windows\WER\Report*
```

Declared in [Feature_Clean.cs, line 436](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L436-L437):

```csharp
Add(l, "Temporary files", "dumps", "Crash dumps and error reports", "Old dump files. Keep them while you are still investigating a crash.", "Low", false, false, false,
    j => ScanMany(Existing(dumps), j) + FileLen(Path.Combine(Win, "MEMORY.DMP")), j => DelMany(Existing(dumps), 0, j) + DelFile(Path.Combine(Win, "MEMORY.DMP"), j));
```

[See the code that applies and undoes this](#code)

<a name="clean-recycle"></a>
### Recycle Bin

Empties the Recycle Bin for good.

- **Does not:** This is the one item that holds your own files. Not ticked by default.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
SHEmptyRecycleBin (Windows function)
```

Declared in [Feature_Clean.cs, line 438](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L438-L439):

```csharp
Add(l, "Temporary files", "recycle", "Recycle Bin", "Permanently deletes what is in the Recycle Bin. Look inside first: this is the one item that holds your own files.", "Medium", false, false, false,
    j => RecycleSize(), EmptyRecycle);
```

[See the code that applies and undoes this](#code)

<a name="clean-prefetch"></a>
### Prefetch

Deletes Windows launch hints.

- **Does not:** Does not speed anything up. Apps start a little slower until rebuilt. Not ticked by default.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
C:\Windows\Prefetch\*
```

Declared in [Feature_Clean.cs, line 440](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L440-L441):

```csharp
Add(l, "Temporary files", "prefetch", "Prefetch", "Launch hints. Windows rebuilds them, but apps start a little slower until it does. Rarely worth clearing.", "Low", false, false, false,
    j => ScanDir(Path.Combine(Win, "Prefetch"), j), j => DelMany(new string[] { Path.Combine(Win, "Prefetch") }, 0, j));
```

[See the code that applies and undoes this](#code)

<a name="clean-sh-amd"></a>
### AMD shader cache

Deletes compiled shaders, for graphics glitches or after a driver problem.

- **Does not:** Not routine cleaning: games stutter until the cache is rebuilt. Skipped while a known game runs.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
AMD DxCache, DxcCache, GLCache, VkCache folders under %LOCALAPPDATA% and LocalLow
```

Declared in [Feature_Clean.cs, line 446](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L446):

```csharp
if (amd.Length > 0) Add(l, "Graphics caches (troubleshooting only)", "sh-amd", "AMD shader cache", "Deleting it makes every game rebuild its shaders, which causes stutter until the cache is full again. Use it for graphics glitches or after a driver problem, not for routine cleaning.", "Medium", false, false, true, j => ScanMany(amd, j), j => ShaderRun(amd, j));
```

[See the code that applies and undoes this](#code)

<a name="clean-sh-nv"></a>
### NVIDIA shader cache

Deletes compiled shaders, for graphics glitches or after a driver problem.

- **Does not:** Not routine cleaning: games stutter until rebuilt. Skipped while a known game runs.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
NVIDIA DXCache, GLCache and NV_Cache folders
```

Declared in [Feature_Clean.cs, line 448](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L448):

```csharp
if (nv.Length > 0) Add(l, "Graphics caches (troubleshooting only)", "sh-nv", "NVIDIA shader cache", "Deleting it makes games recompile shaders and stutter at first. Use it only for graphics glitches or after a driver problem.", "Medium", false, false, true, j => ScanMany(nv, j), j => ShaderRun(nv, j));
```

[See the code that applies and undoes this](#code)

<a name="clean-sh-intel"></a>
### Intel graphics cache

Deletes compiled shaders for Intel graphics.

- **Does not:** Not routine cleaning: games stutter until rebuilt. Skipped while a known game runs.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
%LOCALAPPDATA%\Intel\ShaderCache and GPUCache
```

Declared in [Feature_Clean.cs, line 450](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L450):

```csharp
if (intel.Length > 0) Add(l, "Graphics caches (troubleshooting only)", "sh-intel", "Intel graphics cache", "Same trade-off as the other shader caches: rebuilt on demand, with a short stutter. Troubleshooting only.", "Medium", false, false, true, j => ScanMany(intel, j), j => ShaderRun(intel, j));
```

[See the code that applies and undoes this](#code)

<a name="clean-sh-d3d"></a>
### DirectX shader cache

Deletes Windows' own shader cache.

- **Does not:** Not routine cleaning: games stutter until rebuilt. Skipped while a known game runs.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
%LOCALAPPDATA%\D3DSCache
```

Declared in [Feature_Clean.cs, line 452](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L452):

```csharp
if (d3d.Length > 0) Add(l, "Graphics caches (troubleshooting only)", "sh-d3d", "DirectX shader cache", "Windows' own shader cache. Games rebuild it on demand, so expect a stutter on the first runs. Troubleshooting only.", "Medium", false, false, true, j => ScanMany(d3d, j), j => ShaderRun(d3d, j));
```

[See the code that applies and undoes this](#code)

<a name="clean-glogs"></a>
### Game logs and crash folders

Deletes PUBG and VALORANT logs and crash folders.

- **Does not:** Does not touch settings, saves or game files.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
%LOCALAPPDATA%\TslGame\Saved\Logs and \Crashes, VALORANT\Saved\Logs and \Crashes
```

Declared in [Feature_Clean.cs, line 455](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L455):

```csharp
if (glogs.Length > 0) Add(l, "Apps and games", "glogs", "Game logs and crash folders", "PUBG and VALORANT log files. Not your settings or saves.", "Low", true, true, false, j => ScanMany(glogs, j), j => DelMany(glogs, 60, j));
```

[See the code that applies and undoes this](#code)

<a name="clean-appcache"></a>
### App caches (Discord, Steam browser, Teams)

Deletes web caches these apps rebuild.

- **Does not:** Does not sign you out or delete messages. Files in use are skipped.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
%APPDATA%\discord\Cache, Code Cache, GPUCache; %LOCALAPPDATA%\Steam\htmlcache; Teams\Cache
```

Declared in [Feature_Clean.cs, line 458](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L458):

```csharp
if (appc.Length > 0) Add(l, "Apps and games", "appcache", "App caches (Discord, Steam browser, Teams)", "Web caches these apps rebuild by themselves. You stay signed in. Files in use are skipped.", "Low", true, false, false, j => ScanMany(appc, j), j => DelMany(appc, 30, j));
```

[See the code that applies and undoes this](#code)

<a name="clean-browser"></a>
### Browser caches

Deletes the page cache of Chrome, Edge, Brave and Firefox.

- **Does not:** Does not delete passwords, cookies, history or bookmarks.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
Cache, Code Cache and GPUCache folders of each browser profile (Firefox: cache2)
```

Declared in [Feature_Clean.cs, line 460](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L460):

```csharp
if (br.Length > 0) Add(l, "Apps and games", "browser", "Browser caches", "Chrome, Edge, Brave and Firefox cache only. You stay signed in. Close the browser first.", "Low", false, false, false, j => ScanMany(br, j), j => DelMany(br, 30, j));
```

[See the code that applies and undoes this](#code)

<a name="clean-wu"></a>
### Windows Update download cache

Deletes downloaded update files that are already installed.

- **Does not:** Does not uninstall updates. The update service is stopped for a moment and started again.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
net stop wuauserv, bits; delete C:\Windows\SoftwareDistribution\Download\*; net start
```

Declared in [Feature_Clean.cs, line 463](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L463-L464):

```csharp
Add(l, "Windows", "wu", "Windows Update download cache", "Already-installed update files. The update service is paused for a moment, then started again.", "Low", true, true, false,
    j => ScanDir(Path.Combine(Win, @"SoftwareDistribution\Download"), j), CleanWindowsUpdate);
```

[See the code that applies and undoes this](#code)

<a name="clean-do"></a>
### Delivery Optimization cache

Deletes update pieces kept for sharing with other PCs.

- **Does not:** Does not uninstall anything.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
...\NetworkService\AppData\Local\Microsoft\Windows\DeliveryOptimization\Cache
```

Declared in [Feature_Clean.cs, line 465](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L465-L466):

```csharp
Add(l, "Windows", "do", "Delivery Optimization cache", "Update pieces Windows keeps to share with other PCs.", "Low", true, true, false,
    j => ScanDir(doDir, j), j => DelMany(new string[] { doDir }, 0, j));
```

[See the code that applies and undoes this](#code)

<a name="clean-dism"></a>
### Windows component store cleanup

Removes superseded Windows system files.

- **Does not:** After it, older versions of those updates can no longer be rolled back. Not ticked by default.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
dism /Online /Cleanup-Image /StartComponentCleanup
```

Declared in [Feature_Clean.cs, line 467](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L467-L468):

```csharp
Add(l, "Windows", "dism", "Windows component store cleanup", "Removes superseded system files with DISM. Size is measured when it finishes. Takes a few minutes and cannot be paused.", "Low", false, false, false,
    j => -1, ComponentCleanup);
```

[See the code that applies and undoes this](#code)

<a name="clean-events"></a>
### Event logs

Clears all Event Viewer logs.

- **Does not:** Does not improve performance, and erases the history the Crash Center reads. Not ticked by default.
- **Undo:** Deleted files cannot be restored. Windows or the app creates new ones when needed.

**Exactly what changes on your PC**

```
wevtutil el, then wevtutil cl <each log>
```

Declared in [Feature_Clean.cs, line 469](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L469-L470):

```csharp
Add(l, "Windows", "events", "Event logs", "Clears the Windows Event Viewer logs. This also erases the history the Crash Center reads.", "High", false, false, false,
    j => EventLogSize(j), ClearEventLogs);
```

[See the code that applies and undoes this](#code)

<a name="clean-ram"></a>
### Free memory now

Writes out modified pages and releases Windows' cached (standby) memory.

- **Does not:** Does not close apps or add RAM. Skipped while a game or OBS runs. The effect is temporary.
- **Undo:** Nothing to undo.

**Exactly what changes on your PC**

```
NtSetSystemInformation: flush modified list, purge standby list
```

Declared in [Feature_Clean.cs, line 472](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L472-L473):

```csharp
Add(l, "Memory and drive", "ram", "Free memory now", "Releases Windows' cached (standby) memory. Open apps keep their memory and nothing is closed. Skipped while a game or OBS is running. This is memory, not disk space.", "Low", true, false, false,
    j => -1, RamPurge);
```

[See the code that applies and undoes this](#code)

<a name="clean-trim"></a>
### SSD TRIM

Tells your SSDs which blocks are free so they keep their speed.

- **Does not:** Does not defragment and does not delete files. Hard disks are skipped.
- **Undo:** Nothing to undo.

**Exactly what changes on your PC**

```
defrag <drive> /L
```

Declared in [Feature_Clean.cs, line 474](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L474-L475):

```csharp
Add(l, "Memory and drive", "trim", "SSD TRIM", "Tells your SSDs which blocks are free so they keep their speed. Hard disks are skipped.", "Low", true, true, false,
    j => -1, Trim);
```

[See the code that applies and undoes this](#code)

<a name="code"></a>
## The code that makes the changes

Copied from the source of version 1.3.0. Open a block to read it, or follow the link to the file on GitHub.

<details>
<summary><code>CleanKit.RunItem</code> in Feature_Clean.cs, lines 490-500</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L490-L500)

```csharp
public static void RunItem(CleanItem c, CleanJob job)
{
    job.Operation = c.Title;
    try
    {
        long f = c.Run(job);
        job.Note(c.Title + ": done" + (c.Id == "ram" ? ", " + Util.Bytes(f) + " of memory freed" : f > 0 ? ", " + Util.Bytes(f) + " freed" : ""));
    }
    catch (OperationCanceledException) { job.Note(c.Title + ": cancelled"); throw; }
    catch (Exception ex) { job.Fail(c.Title, ex); }
}
```

</details>

<details>
<summary><code>CleanKit.DelRec</code> in Feature_Clean.cs, lines 130-171</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L130-L171)

```csharp
static long DelRec(string dir, DateTime cut, bool removeSelf, CleanJob job)
{
    long freed = 0;
    job.Check();
    job.Current = dir;
    try
    {
        foreach (string f in Directory.EnumerateFiles(dir).ToList())
        {
            job.Check();
            try
            {
                FileInfo fi = new FileInfo(f);
                Interlocked.Increment(ref job.Scanned);
                if (fi.LastWriteTime > cut) continue;
                long l = fi.Length;
                fi.Attributes = FileAttributes.Normal;
                fi.Delete();
                freed += l;
                Interlocked.Add(ref job.Freed, l);
                long c = Interlocked.Increment(ref job.Cleaned);
                if ((c & 31) == 0) job.Current = f;
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) { job.Skip(f, ex is UnauthorizedAccessException ? "in use or protected" : "in use"); }
        }
    }
    catch (OperationCanceledException) { throw; }
    catch (Exception ex) { job.Skip(dir, ex.Message); }
    try
    {
        foreach (string s in Directory.EnumerateDirectories(dir).ToList())
        {
            if (IsLink(s)) continue;
            freed += DelRec(s, cut, true, job);
        }
    }
    catch (OperationCanceledException) { throw; }
    catch (Exception ex) { job.Skip(dir, ex.Message); }
    if (removeSelf) { try { Directory.Delete(dir, false); } catch { } }
    return freed;
}
```

</details>

<details>
<summary><code>CleanKit.DeleteFiles</code> in Feature_Clean.cs, lines 202-223</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L202-L223)

```csharp
static long DeleteFiles(string dir, string pattern, CleanJob job)
{
    long t = 0;
    try
    {
        if (Directory.Exists(dir))
            foreach (string f in Directory.EnumerateFiles(dir, pattern).ToList())
            {
                job.Check();
                try
                {
                    FileInfo fi = new FileInfo(f); long l = fi.Length; fi.Attributes = FileAttributes.Normal; fi.Delete(); t += l;
                    Interlocked.Add(ref job.Freed, l); Interlocked.Increment(ref job.Cleaned); job.Current = f;
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex) { job.Skip(f, ex.Message); }
            }
    }
    catch (OperationCanceledException) { throw; }
    catch (Exception ex) { job.Skip(dir, ex.Message); }
    return t;
}
```

</details>

<details>
<summary><code>CleanKit.BrowserCaches</code> in Feature_Clean.cs, lines 356-381</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L356-L381)

```csharp
static string[] BrowserCaches()
{
    List<string> l = new List<string>();
    string[] roots = new string[] { Path.Combine(Local, @"Google\Chrome\User Data"), Path.Combine(Local, @"Microsoft\Edge\User Data"), Path.Combine(Local, @"BraveSoftware\Brave-Browser\User Data") };
    foreach (string r in roots)
    {
        try
        {
            if (!Directory.Exists(r)) continue;
            foreach (string prof in Directory.GetDirectories(r))
            {
                string n = Path.GetFileName(prof);
                if (n != "Default" && !n.StartsWith("Profile ")) continue;
                foreach (string c in new string[] { "Cache", "Code Cache", "GPUCache" })
                {
                    string p = Path.Combine(prof, c);
                    if (Directory.Exists(p)) l.Add(p);
                }
            }
        }
        catch { }
    }
    string ff = Path.Combine(Local, @"Mozilla\Firefox\Profiles");
    try { if (Directory.Exists(ff)) foreach (string prof in Directory.GetDirectories(ff)) { string p = Path.Combine(prof, "cache2"); if (Directory.Exists(p)) l.Add(p); } } catch { }
    return l.ToArray();
}
```

</details>

<details>
<summary><code>CleanKit.ShaderRun</code> in Feature_Clean.cs, lines 399-409</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L399-L409)

```csharp
static long ShaderRun(string[] dirs, CleanJob job)
{
    string g = RunningGame();
    if (g != null)
    {
        job.Note("Shader cache skipped: " + g + " is running. Close the game and try again.");
        job.Skip(string.Join("; ", dirs), "game running: " + g);
        return 0;
    }
    return DelMany(dirs, 0, job);
}
```

</details>

<details>
<summary><code>CleanKit.ClearEventLogs</code> in Feature_Clean.cs, lines 264-277</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L264-L277)

```csharp
static long ClearEventLogs(CleanJob job)
{
    long before = EventLogSize(job);
    Util.RunResult r = RunCancelable("wevtutil.exe", "el", job, 20000);
    foreach (string line in (r.Out ?? "").Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
    {
        job.Check();
        job.Current = line.Trim();
        RunCancelable("wevtutil.exe", "cl \"" + line.Trim() + "\"", job, 20000);
    }
    long freed = Math.Max(0, before - EventLogSize(job));
    Interlocked.Add(ref job.Freed, freed);
    return freed;
}
```

</details>

<details>
<summary><code>CleanKit.CleanWindowsUpdate</code> in Feature_Clean.cs, lines 279-299</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L279-L299)

```csharp
static long CleanWindowsUpdate(CleanJob job)
{
    string dir = Path.Combine(Win, @"SoftwareDistribution\Download");
    bool wu = GameMode.SvcRunning("wuauserv"), bits = GameMode.SvcRunning("BITS");
    long f = 0;
    try
    {
        job.Operation = "Pausing the update service";
        if (wu) RunCancelable("net.exe", "stop wuauserv /y", job, 30000);
        if (bits) RunCancelable("net.exe", "stop bits /y", job, 30000);
        job.Operation = "Deleting update downloads";
        f = DelRec(dir, DateTime.Now, false, job);
    }
    finally
    {
        // always give the services back, even when cancelled
        if (bits) Util.Run("net.exe", "start bits", 30000);
        if (wu) Util.Run("net.exe", "start wuauserv", 30000);
    }
    return f;
}
```

</details>

<details>
<summary><code>CleanKit.ComponentCleanup</code> in Feature_Clean.cs, lines 301-309</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L301-L309)

```csharp
static long ComponentCleanup(CleanJob job)
{
    long before = FreeOnSystemDrive();
    job.Current = "DISM is working. This step cannot be paused and can take several minutes.";
    RunCancelable("dism.exe", "/Online /Cleanup-Image /StartComponentCleanup", job, 40 * 60 * 1000);
    long freed = Math.Max(0, FreeOnSystemDrive() - before);
    Interlocked.Add(ref job.Freed, freed);
    return freed;
}
```

</details>

<details>
<summary><code>CleanKit.RamPurge</code> in Feature_Clean.cs, lines 311-320</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L311-L320)

```csharp
static long RamPurge(CleanJob job)
{
    // Open apps are never emptied out of RAM (that makes them stutter while they page back in),
    // and nothing is touched while a game or OBS is running.
    if (GameMode.LiveCount > 0 || GameMode.ObsRunning()) { job.Note("Free memory now: skipped because a game or OBS is running"); return 0; }
    double before = GameMode.AvailMB();
    Native.MemoryCommand(3);
    Native.MemoryCommand(4);
    return (long)(Math.Max(0, GameMode.AvailMB() - before) * 1048576);   // memory, not disk: not added to space recovered
}
```

</details>

<details>
<summary><code>CleanKit.Trim</code> in Feature_Clean.cs, lines 324-338</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L324-L338)

```csharp
static long Trim(CleanJob job)
{
    List<string> o = new List<string>();
    foreach (KeyValuePair<string, string> v in DriveKit.FixedVolumes())
    {
        job.Check();
        if (!DriveKit.IsSsd(v.Value)) { o.Add(v.Key + " skipped (" + (v.Value.EndsWith("HDD") ? "hard disk" : "type unknown") + ")"); continue; }
        job.Current = "Trimming " + v.Key;
        Util.RunResult r = RunCancelable("defrag.exe", v.Key + " /L", job, 10 * 60 * 1000);
        o.Add(v.Key + (r.TimedOut ? " took too long" : r.Code == 0 ? " trimmed" : " could not be trimmed (code " + r.Code + ")"));
    }
    _trimOut = o.Count == 0 ? "no fixed drives found" : string.Join("; ", o.ToArray());
    job.Note("TRIM: " + _trimOut);
    return 0;
}
```

</details>

<details>
<summary><code>CleanKit.EmptyRecycle</code> in Feature_Clean.cs, lines 346-354</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L346-L354)

```csharp
static long EmptyRecycle(CleanJob job)
{
    long before = RecycleSize();
    job.Current = "Emptying the Recycle Bin";
    int r = SHEmptyRecycleBinW(IntPtr.Zero, null, 0x7);
    if (r != 0 && r != unchecked((int)0x8000FFFF)) throw new InvalidOperationException("Recycle Bin returned 0x" + r.ToString("X"));
    Interlocked.Add(ref job.Freed, before);
    return before;
}
```

</details>

<details>
<summary><code>CleanKit.SetSchedule</code> in Feature_Clean.cs, lines 530-537</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Clean.cs#L530-L537)

```csharp
public static string SetSchedule(string mode)
{
    if (mode == "Off") { Util.Run("schtasks.exe", "/Delete /TN \"" + TaskName + "\" /F", 15000); return null; }
    string exe = System.Reflection.Assembly.GetExecutingAssembly().Location;
    string sc = mode == "Monthly" ? "/SC MONTHLY /D 1" : "/SC WEEKLY /D SUN";
    Util.RunResult r = Util.Run("schtasks.exe", "/Create /TN \"" + TaskName + "\" /TR \"\\\"" + exe + "\\\" --cleanup\" " + sc + " /ST 12:00 /RL HIGHEST /F", 20000);
    return r.Code == 0 ? null : ((r.Out ?? "") + (r.Err ?? "")).Trim();
}
```

</details>
