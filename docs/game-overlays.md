# Game Overlays

[All pages](README.md) | [Download](https://github.com/infernoxc/ixc-pc-ready/releases/latest)

Stops chosen launcher overlays from loading into games.

**What it does not do:** It does not touch game files, anti-cheat, RTSS or OBS capture.

**How to undo:** Allow all again.

## On this page

**Sections of this page:** [Vulkan layers](#sec-vulkan-layers)

**Buttons:** [Block all overlays](#btn-blockall)

**Overlays:** [Steam overlay](#over-steam-overlay), [Discord overlay](#over-discord-overlay), [EA app overlay](#over-ea-app-overlay), [Epic overlay](#over-epic-overlay), [Ubisoft overlay](#over-ubisoft-overlay)

[The code that makes the changes](#code)

## Sections of this page

<a name="sec-vulkan-layers"></a>
### Vulkan layers

Add-ons Windows loads into Vulkan games. Switch on means blocked. Overlay layers can be blocked.

- **Does not:** RTSS, OBS capture and graphics-driver layers cannot be blocked here, because your frame cap, stream capture or games would break. If one is already blocked, you can allow it again.
- **Undo:** Switch it back.

**Exactly what changes on your PC**

```
HKLM or HKCU\SOFTWARE\Khronos\Vulkan\ImplicitLayers
    <layer .json> = 1 (blocked) or 0 (allowed)
```

## Buttons

<a name="btn-blockall"></a>
### Block all overlays

Blocks every overlay listed on this page after you confirm.

- **Does not:** RTSS, OBS and driver layers stay as they are.
- **Undo:** Allow all again.

[See the code that applies and undoes this](#code)

## Overlays

<a name="over-steam-overlay"></a>
### Steam overlay

Stops Steam's in-game menu loading into games.

- **Does not:** Also stops in-game purchases that open through Steam. Does not touch Steam games or your account. A Steam update can undo the block.
- **Undo:** Switch it off, or Allow all again.

**Exactly what changes on your PC**

```
Deny 'execute' on the overlay's DLL files for signed-in users:
icacls "<file>.dll" /deny *S-1-5-4:(X)     undo: icacls "<file>.dll" /remove:d *S-1-5-4
```

Declared in [Feature_Overlays.cs, line 93](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Overlays.cs#L93-L94):

```csharp
Add(res, "Steam overlay", "Steam's in-game menu and chat. Blocking it also stops in-game purchases that open through Steam.",
    new[] { steam }, new[] { "GameOverlayRenderer.dll", "GameOverlayRenderer64.dll", "SteamOverlayVulkanLayer.dll", "SteamOverlayVulkanLayer64.dll" }, 0);
```

[See the code that applies and undoes this](#code)

<a name="over-discord-overlay"></a>
### Discord overlay

Stops Discord's in-game bubbles loading.

- **Does not:** Voice chat and messages keep working. A Discord update can undo the block.
- **Undo:** Switch it off.

**Exactly what changes on your PC**

```
Deny 'execute' on the overlay's DLL files for signed-in users:
icacls "<file>.dll" /deny *S-1-5-4:(X)     undo: icacls "<file>.dll" /remove:d *S-1-5-4
```

Declared in [Feature_Overlays.cs, line 95](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Overlays.cs#L95-L96):

```csharp
Add(res, "Discord overlay", "Discord's in-game voice bubbles and notifications. Voice chat itself keeps working.",
    new[] { Path.Combine(local, "Discord"), Path.Combine(roam, "discord") }, new[] { "DiscordHook.dll", "DiscordHook64.dll" }, 6);
```

[See the code that applies and undoes this](#code)

<a name="over-ea-app-overlay"></a>
### EA app overlay

Stops the EA in-game menu loading.

- **Does not:** Some EA games may expect it. A launcher update can undo the block.
- **Undo:** Switch it off.

**Exactly what changes on your PC**

```
Deny 'execute' on the overlay's DLL files for signed-in users:
icacls "<file>.dll" /deny *S-1-5-4:(X)     undo: icacls "<file>.dll" /remove:d *S-1-5-4
```

Declared in [Feature_Overlays.cs, line 97](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Overlays.cs#L97):

```csharp
Add(res, "EA app overlay", "The EA in-game menu.", new[] { Path.Combine(pf, "Electronic Arts"), Path.Combine(pf86, "Origin") }, new[] { "IGO32.dll", "IGO64.dll" }, 3);
```

[See the code that applies and undoes this](#code)

<a name="over-epic-overlay"></a>
### Epic overlay

Stops the Epic Games in-game menu loading.

- **Does not:** Friends and purchases inside the overlay stop working.
- **Undo:** Switch it off.

**Exactly what changes on your PC**

```
Deny 'execute' on the overlay's DLL files for signed-in users:
icacls "<file>.dll" /deny *S-1-5-4:(X)     undo: icacls "<file>.dll" /remove:d *S-1-5-4
```

Declared in [Feature_Overlays.cs, line 98](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Overlays.cs#L98):

```csharp
Add(res, "Epic overlay", "The Epic Games in-game menu.", new[] { Path.Combine(pf86, @"Epic Games\Launcher"), Path.Combine(pf86, @"Epic Games\Epic Online Services") }, new[] { "EOSOVH-Win32-Shipping.dll", "EOSOVH-Win64-Shipping.dll" }, 7);
```

[See the code that applies and undoes this](#code)

<a name="over-ubisoft-overlay"></a>
### Ubisoft overlay

Stops the Ubisoft Connect in-game menu loading.

- **Does not:** Some Ubisoft games may expect it.
- **Undo:** Switch it off.

**Exactly what changes on your PC**

```
Deny 'execute' on the overlay's DLL files for signed-in users:
icacls "<file>.dll" /deny *S-1-5-4:(X)     undo: icacls "<file>.dll" /remove:d *S-1-5-4
```

Declared in [Feature_Overlays.cs, line 99](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Overlays.cs#L99):

```csharp
Add(res, "Ubisoft overlay", "The Ubisoft Connect in-game menu.", new[] { Path.Combine(pf86, @"Ubisoft\Ubisoft Game Launcher") }, new[] { "overlay.dll", "overlay64.dll" }, 1);
```

[See the code that applies and undoes this](#code)

<a name="code"></a>
## The code that makes the changes

Copied from the source of version 1.3.0. Open a block to read it, or follow the link to the file on GitHub.

<details>
<summary><code>OverlayKit.IsBlocked</code> in Feature_Overlays.cs, lines 35-44</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Overlays.cs#L35-L44)

```csharp
public static bool IsBlocked(string file)
{
    try
    {
        foreach (FileSystemAccessRule r in File.GetAccessControl(file).GetAccessRules(true, false, typeof(SecurityIdentifier)))
            if (r.AccessControlType == AccessControlType.Deny && r.IdentityReference.Equals(Interactive) && (r.FileSystemRights & FileSystemRights.ExecuteFile) != 0) return true;
    }
    catch { }
    return false;
}
```

</details>

<details>
<summary><code>OverlayKit.SetBlocked</code> in Feature_Overlays.cs, lines 46-57</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Overlays.cs#L46-L57)

```csharp
public static string SetBlocked(string file, bool block)
{
    try
    {
        FileSecurity s = File.GetAccessControl(file);
        FileSystemAccessRule rule = new FileSystemAccessRule(Interactive, FileSystemRights.ExecuteFile, AccessControlType.Deny);
        if (block) s.AddAccessRule(rule); else s.RemoveAccessRule(rule);
        File.SetAccessControl(file, s);
        return IsBlocked(file) == block ? null : "Windows did not keep the change.";
    }
    catch (Exception ex) { Log.Err("overlay " + file, ex); return ex.Message; }
}
```

</details>

<details>
<summary><code>OverlayKit.IsKeepTool</code> in Feature_Overlays.cs, lines 146-151</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Overlays.cs#L146-L151)

```csharp
/// <summary>OBS capture and the RTSS frame limiter: never blocked here, but may be switched back on.</summary>
public static bool IsKeepTool(string json)
{
    string n = Path.GetFileName(json ?? "").ToLowerInvariant();
    return n.StartsWith("obs-") || n.StartsWith("rtss");
}
```

</details>

<details>
<summary><code>OverlayKit.CanSet</code> in Feature_Overlays.cs, lines 153-153</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Overlays.cs#L153)

```csharp
public static bool CanSet(VkLayer l, bool enabled) { return l.Overlay || (enabled && IsKeepTool(l.Json)); }
```

</details>

<details>
<summary><code>OverlayKit.SetLayer</code> in Feature_Overlays.cs, lines 180-192</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Overlays.cs#L180-L192)

```csharp
public static string SetLayer(VkLayer l, bool enabled)
{
    if (!CanSet(l, enabled)) return "This layer is left alone.";
    if (Settings.Get(Key0(l), "").Length == 0) Settings.Set(Key0(l), l.Enabled ? "1" : "0");
    try
    {
        using (RegistryKey k = RegistryKey.OpenBaseKey(l.Hive, RegistryView.Registry64).OpenSubKey(l.Key, true))
            k.SetValue(l.Json, enabled ? 0 : 1, RegistryValueKind.DWord);
        l.Enabled = enabled;
        return null;
    }
    catch (Exception ex) { Log.Err("vk set", ex); return ex.Message; }
}
```

</details>

<details>
<summary><code>OverlayKit.ResetLayer</code> in Feature_Overlays.cs, lines 164-178</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Overlays.cs#L164-L178)

```csharp
/// <summary>Puts a layer back to how it was before this app first switched it.</summary>
public static bool ResetLayer(VkLayer l)
{
    string was = Settings.Get(Key0(l), "");
    if (was.Length == 0) return false;
    try
    {
        using (RegistryKey k = RegistryKey.OpenBaseKey(l.Hive, RegistryView.Registry64).OpenSubKey(l.Key, true))
            k.SetValue(l.Json, was == "1" ? 0 : 1, RegistryValueKind.DWord);
        l.Enabled = was == "1";
        Settings.Set(Key0(l), "");
        return true;
    }
    catch (Exception ex) { Log.Err("vk reset", ex); return false; }
}
```

</details>
