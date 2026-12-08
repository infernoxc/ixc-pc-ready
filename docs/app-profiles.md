# App Profiles

[All pages](README.md) | [Download](https://github.com/infernoxc/ixc-pc-ready/releases/latest)

Sets priority, graphics card, fullscreen and DPI behaviour per program. Windows itself applies them, even when this app is closed.

**What it does not do:** It does not inject into or modify any program file. Anti-cheat and core Windows programs are never changed.

**How to undo:** Reset to original, per program.

## On this page

**Buttons:** [Set up all my games](#btn-setupgames), [Recommended priorities](#btn-recprio)

**Profile settings:** [CPU priority](#prof-cpu-priority), [Disk priority (I/O)](#prof-disk-priority--i-o), [Graphics card](#prof-graphics-card), [Fullscreen optimizations](#prof-fullscreen-optimizations), [High DPI scaling override](#prof-high-dpi-scaling-override)

[The code that makes the changes](#code)

## Buttons

<a name="btn-setupgames"></a>
### Set up all my games

For every detected game: CPU and disk priority High, graphics High performance, fullscreen optimizations off, DPI by application.

- **Does not:** Does not change programs that are not games. Protected and anti-cheat programs are skipped.
- **Undo:** Reset to original, per program.

[See the code that applies and undoes this](#code)

<a name="btn-recprio"></a>
### Recommended priorities

Games High; OBS and Wave Link Above normal; Discord, browsers, launchers and background apps Below normal.

- **Does not:** Does not use Low or Realtime, and leaves unknown programs alone. The list is shown before anything changes.
- **Undo:** Reset to original, per program.

[See the code that applies and undoes this](#code)

## Profile settings

<a name="prof-cpu-priority"></a>
### CPU priority

How much processor time the program gets against others. Options: Not set, Low, Below normal, Normal, Above normal, High. Windows applies it every time the program starts.

- **Does not:** Does not make the CPU faster and never uses Realtime. Anti-cheat and core Windows programs cannot be changed.
- **Undo:** Choose Not set, or Reset to original.

**Exactly what changes on your PC**

```
HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\<program.exe>\PerfOptions
    CpuPriorityClass = 1 Low, 5 Below normal, 2 Normal, 6 Above normal, 3 High
```

Declared in [Feature_Profiles.cs, line 778](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L778):

```csharp
AddSetting(e, "CPU priority", "How much processor time this program gets against others. Windows applies it every time the program starts.",
```

[See the code that applies and undoes this](#code)

<a name="prof-disk-priority--i-o"></a>
### Disk priority (I/O)

Which program the drive serves first when it is busy.

- **Does not:** Does not make the drive faster.
- **Undo:** Choose Not set, or Reset to original.

**Exactly what changes on your PC**

```
...\Image File Execution Options\<program.exe>\PerfOptions
    IoPriority = 1 Low, 2 Normal, 3 High
```

Declared in [Feature_Profiles.cs, line 784](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L784):

```csharp
AddSetting(e, "Disk priority (I/O)", "Which program the drive serves first when it is busy.",
```

[See the code that applies and undoes this](#code)

<a name="prof-graphics-card"></a>
### Graphics card

Which GPU Windows uses for the program.

- **Does not:** Does not change driver settings. With one graphics card it makes no difference.
- **Undo:** Choose Not set.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\DirectX\UserGpuPreferences
    <program path> = GpuPreference=1; (power saving) or 2; (high performance)
```

Declared in [Feature_Profiles.cs, line 789](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L789):

```csharp
AddSetting(e, "Graphics card", "Which GPU Windows uses for this program. High performance picks the fast card on laptops and mixed setups.",
```

[See the code that applies and undoes this](#code)

<a name="prof-fullscreen-optimizations"></a>
### Fullscreen optimizations

Turning them off makes the game use classic exclusive fullscreen.

- **Does not:** Does not change resolution or refresh rate. Alt+Tab can be slower. The effect differs per game.
- **Undo:** Set it back to on, or Reset to original.

**Exactly what changes on your PC**

```
HKCU\Software\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers
    <program path> = ~ DISABLEDXMAXIMIZEDWINDOWEDMODE
```

Declared in [Feature_Profiles.cs, line 800](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L800):

```csharp
AddSetting(e, "Fullscreen optimizations", "Turned off gives the game exclusive control of the screen path, which many players prefer for steadier frame times.",
```

[See the code that applies and undoes this](#code)

<a name="prof-high-dpi-scaling-override"></a>
### High DPI scaling override

The Compatibility tab setting 'Override high DPI scaling behaviour'. Application: the program scales itself. System: Windows stretches it. System (Enhanced): Windows redraws text sharper.

- **Does not:** Does nothing visible when Windows display scaling is 100%. Does not change in-game resolution.
- **Undo:** Choose Not set, or Reset to original.

**Exactly what changes on your PC**

```
HKCU\...\AppCompatFlags\Layers
    <program path> = ~ HIGHDPIAWARE (Application), DPIUNAWARE (System), GDIDPISCALING DPIUNAWARE (Enhanced)
```

Declared in [Feature_Profiles.cs, line 812](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L812):

```csharp
AddSetting(e, "High DPI scaling override", "Compatibility tab, Change high DPI settings. Application lets the game handle scaling itself. It matters when Windows scaling is above 100%.",
```

[See the code that applies and undoes this](#code)

<a name="code"></a>
## The code that makes the changes

Copied from the source of version 1.3.0. Open a block to read it, or follow the link to the file on GitHub.

<details>
<summary><code>ProfileEngine.SetPerf</code> in Feature_Profiles.cs, lines 141-166</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L141-L166)

```csharp
/// <summary>Sets (value &gt;= 0) or removes (value &lt; 0) a PerfOptions value. Windows applies it every time the program starts, with or without this app.</summary>
public static string SetPerf(string exe, string valueName, int val)
{
    exe = NormExe(exe);
    if (exe.Length == 0) return "No program name.";
    if (IsProtected(exe)) return exe + " is an anti-cheat, security or core Windows program. It is never changed.";
    if (NoIfeo.Contains(exe)) return exe + " belongs to a Riot game protected by Vanguard, which watches this registry area. Priority for it is not written here.";
    try
    {
        if (val >= 0)
        {
            using (RegistryKey k = Registry.LocalMachine.CreateSubKey(IfeoRoot + "\\" + exe + "\\PerfOptions"))
                k.SetValue(valueName, val, RegistryValueKind.DWord);
        }
        else
        {
            using (RegistryKey k = Registry.LocalMachine.OpenSubKey(IfeoRoot + "\\" + exe + "\\PerfOptions", true))
                if (k != null) k.DeleteValue(valueName, false);
            CleanupIfeo(exe);
        }
        int back = ReadIfeo(exe, valueName);
        if (back != val) return "Windows did not keep the value (read back " + back + ").";
        return null;
    }
    catch (Exception ex) { Log.Err("ifeo " + exe, ex); return ex.Message; }
}
```

</details>

<details>
<summary><code>ProfileEngine.CleanupIfeo</code> in Feature_Profiles.cs, lines 168-184</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L168-L184)

```csharp
static void CleanupIfeo(string exe)
{
    try
    {
        using (RegistryKey root = Registry.LocalMachine.OpenSubKey(IfeoRoot, true))
        {
            if (root == null) return;
            bool poEmpty;
            using (RegistryKey po = root.OpenSubKey(exe + "\\PerfOptions")) poEmpty = po != null && po.ValueCount == 0 && po.SubKeyCount == 0;
            if (poEmpty) root.DeleteSubKey(exe + "\\PerfOptions", false);
            bool exeEmpty;
            using (RegistryKey ek = root.OpenSubKey(exe)) exeEmpty = ek != null && ek.ValueCount == 0 && ek.SubKeyCount == 0;
            if (exeEmpty) root.DeleteSubKey(exe, false);
        }
    }
    catch { }
}
```

</details>

<details>
<summary><code>ProfileEngine.SetGpu</code> in Feature_Profiles.cs, lines 186-203</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L186-L203)

```csharp
public static string SetGpu(string path, int pref)
{
    try
    {
        using (RegistryKey k = Registry.CurrentUser.CreateSubKey(GpuKey))
        {
            string cur = Convert.ToString(k.GetValue(path) ?? "");
            List<string> tokens = cur.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Where(t => !t.StartsWith("GpuPreference=", StringComparison.OrdinalIgnoreCase)).ToList();
            if (pref > 0) tokens.Insert(0, "GpuPreference=" + pref);
            if (tokens.Count == 0) k.DeleteValue(path, false);
            else k.SetValue(path, string.Join(";", tokens.ToArray()) + ";", RegistryValueKind.String);
            string back = Convert.ToString(k.GetValue(path) ?? "");
            if (ParseGpu(back) != (pref > 0 ? pref : -1)) return "Windows did not keep the graphics preference.";
        }
        return null;
    }
    catch (Exception ex) { Log.Err("gpu pref", ex); return ex.Message; }
}
```

</details>

<details>
<summary><code>ProfileEngine.SetFsoHive</code> in Feature_Profiles.cs, lines 205-218</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L205-L218)

```csharp
static void SetFsoHive(RegistryKey root, string path, bool off)
{
    using (RegistryKey k = root.CreateSubKey(LayerKey))
    {
        string cur = Convert.ToString(k.GetValue(path) ?? "");
        List<string> tokens = cur.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(t => t != "~").ToList();
        bool has = tokens.Contains(FsoFlag);
        if (off && !has) tokens.Add(FsoFlag);
        else if (!off && has) tokens.Remove(FsoFlag);
        else return;
        if (tokens.Count == 0) k.DeleteValue(path, false);
        else k.SetValue(path, "~ " + string.Join(" ", tokens.ToArray()), RegistryValueKind.String);
    }
}
```

</details>

<details>
<summary><code>ProfileEngine.SetFsoUser</code> in Feature_Profiles.cs, lines 220-225</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L220-L225)

```csharp
/// <summary>Used by Reset: only the value this app writes (current user). A flag set for all users stays.</summary>
public static string SetFsoUser(string path, bool off)
{
    try { SetFsoHive(Registry.CurrentUser, path, off); return null; }
    catch (Exception ex) { Log.Err("fso reset", ex); return ex.Message; }
}
```

</details>

<details>
<summary><code>ProfileEngine.SetFso</code> in Feature_Profiles.cs, lines 227-236</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L227-L236)

```csharp
public static string SetFso(string path, bool off)
{
    try
    {
        SetFsoHive(Registry.CurrentUser, path, off);
        if (!off) { try { SetFsoHive(Registry.LocalMachine, path, false); } catch { } }
        return null;
    }
    catch (Exception ex) { Log.Err("fso", ex); return ex.Message; }
}
```

</details>

<details>
<summary><code>ProfileEngine.BackupOnce</code> in Feature_Profiles.cs, lines 253-274</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L253-L274)

```csharp
/// <summary>Remembers what the registry held before this app first changed a program.</summary>
public static void BackupOnce(ProgEntry e)
{
    lock (Lk)
    {
        try
        {
            List<string> lines = File.Exists(BackupFile) ? File.ReadAllLines(BackupFile, Encoding.UTF8).ToList() : new List<string>();
            if (lines.Any(l => l.StartsWith(e.Exe + "\t", StringComparison.OrdinalIgnoreCase))) return;
            ProgState s = e.St;
            List<string> paths = e.Paths.Count == 0 ? new List<string> { "" } : e.Paths;
            foreach (string p in paths)
            {
                int gp = -1; bool fs = false;
                if (p.Length > 0) { gp = ParseGpu(ReadGpu(p)); fs = s.Fso; }
                lines.Add(e.Exe + "\t" + s.Cpu + "\t" + s.Io + "\t" + p + "\t" + gp + "\t" + (fs ? "1" : "0"));
            }
            File.WriteAllLines(BackupFile, lines.ToArray(), Encoding.UTF8);
        }
        catch (Exception ex) { Log.Err("profile backup", ex); }
    }
}
```

</details>

<details>
<summary><code>ProfileEngine.Apply</code> in Feature_Profiles.cs, lines 508-526</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L508-L526)

```csharp
/// <summary>Applies CPU / I/O priority, graphics preference and fullscreen setting to a program, recording originals first. Returns a list of problems (empty when all good).</summary>
public static List<string> Apply(ProgEntry e, int cpu, int io, int gpu, bool fso, bool touchCpu, bool touchGpu)
{
    List<string> errs = new List<string>();
    if (IsProtected(e.Exe)) { errs.Add(e.Exe + " is protected and is never changed."); return errs; }
    BackupOnce(e);
    if (touchCpu && !IfeoBlocked(e.Exe))
    {
        string a = SetPerf(e.Exe, "CpuPriorityClass", cpu); if (a != null) errs.Add("CPU priority: " + a);
        a = SetPerf(e.Exe, "IoPriority", io); if (a != null) errs.Add("I/O priority: " + a);
    }
    if (touchGpu)
        foreach (string p in e.Paths)
        {
            string a = SetGpu(p, gpu); if (a != null) errs.Add("Graphics: " + a);
            a = SetFso(p, fso); if (a != null) errs.Add("Fullscreen: " + a);
        }
    return errs;
}
```

</details>

<details>
<summary><code>ProfileEngine.Reset</code> in Feature_Profiles.cs, lines 321-356</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L321-L356)

```csharp
/// <summary>Puts a program back to what it was before this app touched it (or to "not set" when nothing was recorded).</summary>
public static string Reset(ProgEntry e)
{
    string err = null;
    lock (Lk)
    {
        List<string> rest = new List<string>();
        List<string[]> mine = new List<string[]>();
        try
        {
            if (File.Exists(BackupFile))
                foreach (string l in File.ReadAllLines(BackupFile, Encoding.UTF8))
                {
                    string[] f = l.Split('\t');
                    if (f.Length >= 6 && string.Equals(f[0], e.Exe, StringComparison.OrdinalIgnoreCase)) mine.Add(f); else rest.Add(l);
                }
        }
        catch { }
        if (mine.Count == 0) return null;   // never changed by this app: leave whatever is there
        int cpu = int.Parse(mine[0][1]), io = int.Parse(mine[0][2]);
        if (!IsProtected(e.Exe) && !IfeoBlocked(e.Exe))
        {
            string a = SetPerf(e.Exe, "CpuPriorityClass", cpu); if (a != null) err = a;
            a = SetPerf(e.Exe, "IoPriority", io); if (a != null) err = a;
        }
        foreach (string p in e.Paths)
        {
            string[] m = mine.FirstOrDefault(f => string.Equals(f[3], p, StringComparison.OrdinalIgnoreCase));
            int gp = m != null ? int.Parse(m[4]) : -1; bool fs = m != null && m[5] == "1";
            string a = SetGpu(p, gp); if (a != null) err = a;
            a = SetFsoUser(p, fs); if (a != null) err = a;
        }
        try { if (rest.Count == 0) File.Delete(BackupFile); else File.WriteAllLines(BackupFile, rest.ToArray(), Encoding.UTF8); } catch { }
    }
    return err;
}
```

</details>

<details>
<summary><code>ProfileEngine.ResetAll</code> in Feature_Profiles.cs, lines 293-313</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Profiles.cs#L293-L313)

```csharp
/// <summary>Puts back every program this app has a saved original for. Returns how many.</summary>
public static int ResetAll()
{
    Dictionary<string, ProgEntry> map = new Dictionary<string, ProgEntry>(StringComparer.OrdinalIgnoreCase);
    try
    {
        if (File.Exists(BackupFile))
            foreach (string l in File.ReadAllLines(BackupFile, Encoding.UTF8))
            {
                string[] f = l.Split('\t');
                if (f.Length < 6) continue;
                ProgEntry e;
                if (!map.TryGetValue(f[0], out e)) { e = new ProgEntry(); e.Exe = f[0]; map[f[0]] = e; }
                if (f[3].Length > 0) e.Paths.Add(f[3]);
            }
    }
    catch (Exception ex) { Log.Err("profile reset all", ex); }
    int n = 0;
    foreach (ProgEntry e in map.Values) { if (Reset(e) == null) n++; ProfileExtras.ResetDpi(e); }
    return n;
}
```

</details>

<details>
<summary><code>ProfileExtras.SetDpi</code> in Feature_ProfExtras.cs, lines 40-55</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_ProfExtras.cs#L40-L55)

```csharp
public static string SetDpi(string path, int mode)
{
    try
    {
        string cur = ReadLayers(path);
        // remember the first state once, for Reset
        if (Settings.Get("dpi0|" + path, "-") == "-") Settings.Set("dpi0|" + path, DpiMode(cur).ToString());
        string next = WithDpi(cur, mode);
        using (RegistryKey k = Registry.CurrentUser.CreateSubKey(LayerKey))
        {
            if (next.Length == 0) k.DeleteValue(path, false); else k.SetValue(path, next, RegistryValueKind.String);
        }
        return DpiMode(ReadLayers(path)) == mode ? null : "Windows did not keep the DPI setting.";
    }
    catch (Exception ex) { Log.Err("dpi", ex); return ex.Message; }
}
```

</details>

<details>
<summary><code>ProfileExtras.ResetDpi</code> in Feature_ProfExtras.cs, lines 57-67</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_ProfExtras.cs#L57-L67)

```csharp
public static string ResetDpi(ProgEntry e)
{
    string err = null;
    foreach (string p in e.Paths)
    {
        int was;
        if (!int.TryParse(Settings.Get("dpi0|" + p, "-"), out was)) continue;
        string a = SetDpi(p, was); if (a != null) err = a;
    }
    return err;
}
```

</details>
