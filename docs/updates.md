# Updates

[All pages](README.md) | [Download](https://github.com/infernoxc/ixc-pc-ready/releases/latest)

Finds newer versions of your apps (through winget) and drivers (through Windows Update) and installs the ones you choose.

**What it does not do:** It does not update anything until you press a button, unless you switch on the optional schedule.

**How to undo:** An installed update is removed with the app's own uninstaller or a Windows restore point.

## On this page

**Sections of this page:** [Update options](#sec-update-options), [Automatic app updates](#sec-automatic-app-updates), [Update output](#sec-update-output), [Driver updates from Windows Update](#sec-driver-updates-from-windows-update), [Needs attention](#sec-needs-attention)

**Update options:** [Restore point before updating](#upd-upd-restore), [Retry a failed app once](#upd-upd-retry), [Leave open apps alone](#upd-upd-leaveopen)

[The code that makes the changes](#code)

## Sections of this page

<a name="sec-update-options"></a>
### Update options

Rules used by Update all and Update selected.

- **Does not:** They do not update anything by themselves.
- **Undo:** 

<a name="sec-automatic-app-updates"></a>
### Automatic app updates

Optionally updates apps weekly or monthly.

- **Does not:** Open apps and skipped apps are left alone. Off by default.
- **Undo:** Choose Off.

**Exactly what changes on your PC**

```
Task Scheduler task running IXC-PC-Ready.exe --appupdate; each app: winget upgrade --id <id> --exact --silent
```

<a name="sec-update-output"></a>
### Update output

Exactly what winget says, with the reason when something fails.

- **Does not:** It is a record only.
- **Undo:** 

<a name="sec-driver-updates-from-windows-update"></a>
### Driver updates from Windows Update

Asks Windows Update for drivers and installs the ones you choose.

- **Does not:** Does not install Windows feature or quality updates from here. Needs the Windows Update service to be allowed on your PC.
- **Undo:** Device Manager > Roll Back Driver.

**Exactly what changes on your PC**

```
Microsoft.Update.Session: search drivers, download, install
```

<a name="sec-needs-attention"></a>
### Needs attention

Devices that Windows reports as having a problem.

- **Does not:** It does not fix them by itself.
- **Undo:** 

## Update options

<a name="upd-upd-restore"></a>
### Restore point before updating

Makes a Windows restore point first.

- **Does not:** Does not back up your documents. Windows may skip it if a recent one exists.
- **Undo:** Switch it off.

**Exactly what changes on your PC**

```
Checkpoint-Computer -Description 'IXC PC Ready before updates'
```

Declared in [Feature_UpdExtras.cs, line 77](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_UpdExtras.cs#L77):

```csharp
p.Children.Add(Option("upd_restore", true, "Restore point before updating", "Makes a Windows restore point first, so system changes can be rolled back.", false));
```

[See the code that applies and undoes this](#code)

<a name="upd-upd-retry"></a>
### Retry a failed app once

Tries a failed app update a second time.

- **Does not:** Does not retry updates you skipped.
- **Undo:** Switch it off.

Declared in [Feature_UpdExtras.cs, line 78](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_UpdExtras.cs#L78):

```csharp
p.Children.Add(Option("upd_retry", true, "Retry a failed app once", "A second try fixes most download hiccups.", false));
```

[See the code that applies and undoes this](#code)

<a name="upd-upd-leaveopen"></a>
### Leave open apps alone

Skips apps that are running.

- **Does not:** Does not close your apps when on.
- **Undo:** Switch it off.

Declared in [Feature_UpdExtras.cs, line 79](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_UpdExtras.cs#L79):

```csharp
p.Children.Add(Option("upd_leaveopen", false, "Leave open apps alone", "Apps that are running are passed over without asking, so Update all never closes your work.", true));
```

[See the code that applies and undoes this](#code)

<a name="code"></a>
## The code that makes the changes

Copied from the source of version 1.3.0. Open a block to read it, or follow the link to the file on GitHub.

<details>
<summary><code>UpdateKit.UpdateLive</code> in Feature_Updates.cs, lines 277-299</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Updates.cs#L277-L299)

```csharp
/// <summary>Updates one app silently while streaming winget's own output. Returns null on success, otherwise the reason.</summary>
public static string UpdateLive(AppUpdate a, Action<string> line)
{
    if (!IdOk.IsMatch(a.Id)) return "Unexpected package id.";
    if (KnownUserOnly(a.Id))
    {
        string skip = "Skipped: " + a.Name + " only updates from your own (non-admin) account. Open it and let it update itself.";
        if (line != null) line(skip);
        return skip;
    }
    string log = Path.Combine(Paths.Sub("scripts"), "winget-" + Regex.Replace(a.Id, @"[^A-Za-z0-9.]", "_") + ".log");
    string args = "upgrade --id \"" + a.Id + "\" --exact --silent --accept-package-agreements --accept-source-agreements --disable-interactivity --log \"" + log + "\"";
    string output; bool timedOut;
    int code = RunLive("winget.exe", args, 1500000, line, out output, out timedOut);
    if (code != 0 && (output ?? "").IndexOf("--log", StringComparison.OrdinalIgnoreCase) >= 0 && (output ?? "").IndexOf("not", StringComparison.OrdinalIgnoreCase) >= 0 && (output ?? "").Length < 600)
        code = RunLive("winget.exe", args.Substring(0, args.IndexOf(" --log")), 1500000, line, out output, out timedOut);
    string reason = Explain(code, output, timedOut);
    try { File.WriteAllText(LogFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + a.Name + " (" + a.Id + ")  exit " + code + "\r\n" + output + "\r\n" + (reason ?? "OK") + "\r\nwinget log: " + log, Encoding.UTF8); } catch { }
    if (reason == null) { Log.Info("Updated " + a.Name + " to " + a.Available + " (winget)"); TuneKit.Record("Updated app " + a.Name + " to " + a.Available); return null; }
    if (IsUserOnly(code, (output ?? "").ToLowerInvariant())) RememberUserOnly(a.Id);
    Log.Info("Update of " + a.Name + " failed: " + reason.Replace("\n", " | "));
    return reason + "\nFull log: " + log;
}
```

</details>

<details>
<summary><code>UpdateKit.RunLive</code> in Feature_Updates.cs, lines 175-193</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Updates.cs#L175-L193)

```csharp
public static int RunLive(string file, string args, int timeoutMs, Action<string> line, out string output, out bool timedOut)
{
    timedOut = false;
    StringBuilder all = new StringBuilder();
    ProcessStartInfo psi = new ProcessStartInfo(file, args);
    psi.UseShellExecute = false; psi.CreateNoWindow = true;
    psi.RedirectStandardOutput = true; psi.RedirectStandardError = true;
    psi.StandardOutputEncoding = Encoding.UTF8; psi.StandardErrorEncoding = Encoding.UTF8;
    using (Process p = Process.Start(psi))
    {
        System.Threading.Thread t1 = new System.Threading.Thread(delegate() { try { ReadStream(p.StandardOutput, line, all); } catch { } });
        System.Threading.Thread t2 = new System.Threading.Thread(delegate() { try { ReadStream(p.StandardError, line, all); } catch { } });
        t1.IsBackground = t2.IsBackground = true; t1.Start(); t2.Start();
        if (!p.WaitForExit(timeoutMs)) { timedOut = true; try { p.Kill(); } catch { } }
        t1.Join(3000); t2.Join(3000);
        output = all.ToString();
        return timedOut ? -1 : p.ExitCode;
    }
}
```

</details>

<details>
<summary><code>UpdateKit.CloseProcesses</code> in Feature_Updates.cs, lines 221-229</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Updates.cs#L221-L229)

```csharp
public static string CloseProcesses(List<Process> ps)
{
    foreach (Process p in ps) { try { p.CloseMainWindow(); } catch { } }
    for (int i = 0; i < 16; i++) { System.Threading.Thread.Sleep(250); if (ps.All(p => { try { return p.HasExited; } catch { return true; } })) break; }
    int forced = 0;
    foreach (Process p in ps) { try { if (!p.HasExited) { p.Kill(); forced++; } } catch { } }
    System.Threading.Thread.Sleep(600);
    return forced > 0 ? "closed (" + forced + " had to be forced)" : "closed";
}
```

</details>

<details>
<summary><code>UpdateKit.SetSchedule</code> in Feature_Updates.cs, lines 333-340</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Updates.cs#L333-L340)

```csharp
public static string SetSchedule(string mode)
{
    if (mode == "Off") { Util.Run("schtasks.exe", "/Delete /TN \"" + TaskName + "\" /F", 15000); return null; }
    string exe = System.Reflection.Assembly.GetExecutingAssembly().Location;
    string sc = mode == "Monthly" ? "/SC MONTHLY /D 1" : "/SC WEEKLY /D SUN";
    Util.RunResult r = Util.Run("schtasks.exe", "/Create /TN \"" + TaskName + "\" /TR \"\\\"" + exe + "\\\" --appupdate\" " + sc + " /ST 13:00 /RL HIGHEST /F", 20000);
    return r.Code == 0 ? null : ((r.Out ?? "") + (r.Err ?? "")).Trim();
}
```

</details>

<details>
<summary><code>DriverKit.InstallWindowsUpdate</code> in Feature_Updates.cs, lines 511-546</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Updates.cs#L511-L546)

```csharp
        /// <summary>Downloads and installs one driver offered by Windows Update. Returns null on success; reboot says if a restart is needed.</summary>
        public static string InstallWindowsUpdate(WuDriver d, out bool reboot)
        {
            reboot = false;
            if (!Guid.IsMatch(d.Id)) return "Unexpected update id.";
            if (WuOff()) return WuOffText;
            string f = null;
            try
            {
                f = Script(@"$ErrorActionPreference='Stop'
try {
  $id='" + d.Id + @"'
  $s=New-Object -ComObject Microsoft.Update.Session
  $se=$s.CreateUpdateSearcher()
  $r=$se.Search(""IsInstalled=0 and Type='Driver' and IsHidden=0"")
  $c=New-Object -ComObject Microsoft.Update.UpdateColl
  foreach($u in $r.Updates){ if($u.Identity.UpdateID -eq $id){ if(-not $u.EulaAccepted){$u.AcceptEula()}; [void]$c.Add($u) } }
  if($c.Count -eq 0){ Write-Output 'RES|NOTFOUND'; exit 0 }
  $dl=$s.CreateUpdateDownloader(); $dl.Updates=$c; [void]$dl.Download()
  $in=$s.CreateUpdateInstaller(); $in.Updates=$c; $ir=$in.Install()
  Write-Output ('RES|' + $ir.ResultCode + '|' + $ir.RebootRequired)
} catch { Write-Output ('RES|ERR|' + $_.Exception.Message) }");
                Util.RunResult r = Util.Run("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -File \"" + f + "\"", 1500000);
                if (r.TimedOut) return "Took more than 25 minutes, stopped waiting.";
                string res = (r.Out ?? "").Replace("\r", "").Split('\n').FirstOrDefault(x => x.StartsWith("RES|"));
                if (res == null) return "Windows Update gave no answer.";
                string[] p = res.Split('|');
                if (p[1] == "NOTFOUND") return "Windows Update no longer offers this driver.";
                if (p[1] == "ERR") return p.Length > 2 ? p[2] : "Failed.";
                reboot = p.Length > 2 && p[2] == "True";
                if (p[1] == "2" || p[1] == "3") { Log.Info("Installed driver via Windows Update: " + d.Title); TuneKit.Record("Installed driver " + d.Title); return null; }
                return "Windows Update result code " + p[1] + ".";
            }
            catch (Exception ex) { Log.Err("wu install", ex); return ex.Message; }
            finally { try { if (f != null) File.Delete(f); } catch { } }
        }
```

</details>

<details>
<summary><code>UpdatePicks.WithRetry</code> in Feature_UpdExtras.cs, lines 51-58</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_UpdExtras.cs#L51-L58)

```csharp
/// <summary>Runs an update; tries once more if it failed for a reason that was not a deliberate skip.</summary>
public static string WithRetry(Func<string> attempt, bool retry, Action<string> say)
{
    string e = attempt();
    if (e == null || !retry || e.StartsWith("Skipped")) return e;
    if (say != null) say("That failed. Trying once more...");
    return attempt();
}
```

</details>

<details>
<summary><code>UpdatePicks.RestorePoint</code> in Feature_UpdExtras.cs, lines 60-61</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_UpdExtras.cs#L60-L61)

```csharp
/// <summary>Returns a plain sentence; ok is false only when no usable restore point exists.</summary>
public static string RestorePoint(out bool ok) { return RestorePoint("IXC PC Ready before updates", out ok); }
```

</details>

<details>
<summary><code>UpdatePicks.RestorePoint</code> in Feature_UpdExtras.cs, lines 63-72</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_UpdExtras.cs#L63-L72)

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
