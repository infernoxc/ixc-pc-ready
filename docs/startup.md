# Startup and Services

[All pages](README.md) | [Download](https://github.com/infernoxc/ixc-pc-ready/releases/latest)

Chooses what starts with Windows.

**What it does not do:** It never deletes a startup item or service. Security, graphics, audio, network and anti-cheat entries are locked.

**How to undo:** Switch the item on again.

## On this page

**Sections of this page:** [Startup apps](#sec-startup-apps), [Scheduled tasks at sign-in](#sec-scheduled-tasks-at-sign-in), [Background services from installed apps](#sec-background-services-from-installed-apps), [Optional Windows services](#sec-optional-windows-services)

**Optional Windows services:** [Connected User Experiences and Telemetry](#winsvc-diagtrack), [Downloaded Maps Manager](#winsvc-mapsbroker), [Windows Error Reporting](#winsvc-wersvc), [Xbox Live Auth Manager](#winsvc-xblauthmanager), [Xbox Live Game Save](#winsvc-xblgamesave), [Xbox Live Networking](#winsvc-xboxnetapisvc), [Xbox Accessory Management](#winsvc-xboxgipsvc), [Geolocation Service](#winsvc-lfsvc), [Retail Demo Service](#winsvc-retaildemo), [Fax](#winsvc-fax), [Phone Service](#winsvc-phonesvc), [Remote Registry](#winsvc-remoteregistry), [SysMain (Superfetch)](#winsvc-sysmain), [Windows Search indexer](#winsvc-wsearch), [Touch Keyboard and Handwriting](#winsvc-tabletinputservice)

[The code that makes the changes](#code)

## Sections of this page

<a name="sec-startup-apps"></a>
### Startup apps

Programs that open when you sign in. Switch off to stop one opening by itself.

- **Does not:** Does not uninstall or delete it. You can still open it yourself.
- **Undo:** Switch it on.

**Exactly what changes on your PC**

```
Explorer\StartupApproved (the same switch Task Manager uses)
```

<a name="sec-scheduled-tasks-at-sign-in"></a>
### Scheduled tasks at sign-in

Background tasks installed by apps.

- **Does not:** Windows' own tasks are hidden and never changed. Nothing is deleted.
- **Undo:** Switch it on.

**Exactly what changes on your PC**

```
Task Scheduler: task Enabled = false
```

<a name="sec-background-services-from-installed-apps"></a>
### Background services from installed apps

Helpers that run all the time. Off sets them to start only when needed.

- **Does not:** Does not delete the service. Hardware, audio, network, security and anti-cheat services are locked.
- **Undo:** Switch it on.

**Exactly what changes on your PC**

```
sc config "<service>" start= demand   (on: start= auto)
```

<a name="sec-optional-windows-services"></a>
### Optional Windows services

Built-in services that can safely start only when needed.

- **Does not:** Does not disable or delete them.
- **Undo:** Switch it on.

**Exactly what changes on your PC**

```
sc config "<service>" start= demand   (on: start= auto)
```

## Optional Windows services

<a name="winsvc-diagtrack"></a>
### Connected User Experiences and Telemetry

Sends usage data to Microsoft. Safe to set to Manual.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "DiagTrack" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 223](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L223):

```csharp
new WinSvc { Name = "DiagTrack", Title = "Connected User Experiences and Telemetry", Why = "Sends usage data to Microsoft. Safe to set to Manual." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-mapsbroker"></a>
### Downloaded Maps Manager

Only needed by the Maps app.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "MapsBroker" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 224](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L224):

```csharp
new WinSvc { Name = "MapsBroker", Title = "Downloaded Maps Manager", Why = "Only needed by the Maps app." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-wersvc"></a>
### Windows Error Reporting

Uploads crash reports to Microsoft.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "WerSvc" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 225](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L225):

```csharp
new WinSvc { Name = "WerSvc", Title = "Windows Error Reporting", Why = "Uploads crash reports to Microsoft." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-xblauthmanager"></a>
### Xbox Live Auth Manager

Only needed for Xbox / Game Pass sign-in. Leave on if you use those.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "XblAuthManager" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 226](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L226):

```csharp
new WinSvc { Name = "XblAuthManager", Title = "Xbox Live Auth Manager", Why = "Only needed for Xbox / Game Pass sign-in. Leave on if you use those." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-xblgamesave"></a>
### Xbox Live Game Save

Cloud saves for Xbox titles.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "XblGameSave" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 227](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L227):

```csharp
new WinSvc { Name = "XblGameSave", Title = "Xbox Live Game Save", Why = "Cloud saves for Xbox titles." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-xboxnetapisvc"></a>
### Xbox Live Networking

Xbox networking features.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "XboxNetApiSvc" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 228](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L228):

```csharp
new WinSvc { Name = "XboxNetApiSvc", Title = "Xbox Live Networking", Why = "Xbox networking features." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-xboxgipsvc"></a>
### Xbox Accessory Management

Only for Xbox controllers and accessories.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "XboxGipSvc" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 229](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L229):

```csharp
new WinSvc { Name = "XboxGipSvc", Title = "Xbox Accessory Management", Why = "Only for Xbox controllers and accessories." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-lfsvc"></a>
### Geolocation Service

Location for apps. Not needed on a desktop.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "lfsvc" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 230](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L230):

```csharp
new WinSvc { Name = "lfsvc", Title = "Geolocation Service", Why = "Location for apps. Not needed on a desktop." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-retaildemo"></a>
### Retail Demo Service

Store demo mode. Never needed.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "RetailDemo" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 231](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L231):

```csharp
new WinSvc { Name = "RetailDemo", Title = "Retail Demo Service", Why = "Store demo mode. Never needed." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-fax"></a>
### Fax

Never needed.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "Fax" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 232](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L232):

```csharp
new WinSvc { Name = "Fax", Title = "Fax", Why = "Never needed." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-phonesvc"></a>
### Phone Service

Phone Link calling.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "PhoneSvc" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 233](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L233):

```csharp
new WinSvc { Name = "PhoneSvc", Title = "Phone Service", Why = "Phone Link calling." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-remoteregistry"></a>
### Remote Registry

Lets other PCs edit your registry. Better off.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "RemoteRegistry" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 234](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L234):

```csharp
new WinSvc { Name = "RemoteRegistry", Title = "Remote Registry", Why = "Lets other PCs edit your registry. Better off." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-sysmain"></a>
### SysMain (Superfetch)

Preloads apps into RAM. Not useful on an SSD.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "SysMain" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 235](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L235):

```csharp
new WinSvc { Name = "SysMain", Title = "SysMain (Superfetch)", Why = "Preloads apps into RAM. Not useful on an SSD." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-wsearch"></a>
### Windows Search indexer

Indexes files in the background. Leave on if you search often.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "WSearch" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 236](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L236):

```csharp
new WinSvc { Name = "WSearch", Title = "Windows Search indexer", Why = "Indexes files in the background. Leave on if you search often." },
```

[See the code that applies and undoes this](#code)

<a name="winsvc-tabletinputservice"></a>
### Touch Keyboard and Handwriting

Only for touch screens and pens.

- **Does not:** Sets it to Manual, not Disabled, so Windows can still start it when something needs it. Nothing is deleted.
- **Undo:** Switch it on (automatic).

**Exactly what changes on your PC**

```
sc config "TabletInputService" start= demand   (on: start= auto)
```

Declared in [Feature_Start.cs, line 237](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L237):

```csharp
new WinSvc { Name = "TabletInputService", Title = "Touch Keyboard and Handwriting", Why = "Only for touch screens and pens." }
```

[See the code that applies and undoes this](#code)

<a name="code"></a>
## The code that makes the changes

Copied from the source of version 1.3.0. Open a block to read it, or follow the link to the file on GitHub.

<details>
<summary><code>StartMgr.SetApproved</code> in Feature_Start.cs, lines 99-115</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L99-L115)

```csharp
static bool SetApproved(StartItem s, bool enable)
{
    RegistryKey root = s.Hive == "HKLM" ? Registry.LocalMachine : Registry.CurrentUser;
    using (RegistryKey k = root.CreateSubKey(s.Approved))
    {
        byte[] b = new byte[12];
        b[0] = (byte)(enable ? 2 : 3);
        if (!enable)
        {
            long ft = DateTime.UtcNow.ToFileTimeUtc();
            byte[] t = BitConverter.GetBytes(ft);
            Array.Copy(t, 0, b, 4, 8);
        }
        k.SetValue(s.ValueName, b, RegistryValueKind.Binary);
    }
    return true;
}
```

</details>

<details>
<summary><code>StartMgr.SetTask</code> in Feature_Start.cs, lines 178-185</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L178-L185)

```csharp
static void SetTask(StartItem s, bool enable)
{
    Type t = Type.GetTypeFromProgID("Schedule.Service");
    dynamic svc = Activator.CreateInstance(t);
    svc.Connect();
    dynamic task = svc.GetFolder("\\").GetTask(s.TaskPath);
    task.Enabled = enable;
}
```

</details>

<details>
<summary><code>StartMgr.SetService</code> in Feature_Start.cs, lines 255-259</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L255-L259)

```csharp
static void SetService(StartItem s, bool enable)
{
    Util.RunResult r = Util.Run("sc.exe", "config \"" + s.SvcName + "\" start= " + (enable ? "auto" : "demand"), 20000);
    if (r.Code != 0) throw new InvalidOperationException(((r.Out ?? "") + (r.Err ?? "")).Trim());
}
```

</details>

<details>
<summary><code>StartMgr.StateNow</code> in Feature_Start.cs, lines 269-279</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L269-L279)

```csharp
static string StateNow(StartItem s)
{
    if (s.Kind != "Service") return s.Enabled ? "1" : "0";
    using (RegistryKey k = Registry.LocalMachine.OpenSubKey(SvcRoot + s.SvcName))
    {
        object v = k == null ? null : k.GetValue("Start"), d = k == null ? null : k.GetValue("DelayedAutostart");
        string type = (v is int ? (int)v : 3) == 2 ? (d is int && (int)d == 1 ? "delayed-auto" : "auto") : (v is int && (int)v == 4) ? "disabled" : "demand";
        // sc.exe drops the delayed-start flag, even on a manual or disabled service, so remember it as it is
        return type + "|" + (d is int ? ((int)d).ToString() : "-");
    }
}
```

</details>

<details>
<summary><code>StartMgr.PutDelayedFlag</code> in Feature_Start.cs, lines 281-290</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L281-L290)

```csharp
static void PutDelayedFlag(string service, string flag)
{
    int value;
    using (RegistryKey k = Registry.LocalMachine.OpenSubKey(SvcRoot + service, true))
    {
        if (k == null) return;
        if (int.TryParse(flag, out value)) k.SetValue("DelayedAutostart", value, RegistryValueKind.DWord);
        else k.DeleteValue("DelayedAutostart", false);
    }
}
```

</details>

<details>
<summary><code>StartMgr.SetEnabled</code> in Feature_Start.cs, lines 331-335</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L331-L335)

```csharp
public static void SetEnabled(StartItem s, bool enable)
{
    if (Settings.Get(Key0(s), "").Length == 0) Settings.Set(Key0(s), StateNow(s));
    Apply(s, enable);
}
```

</details>

<details>
<summary><code>StartMgr.Reset</code> in Feature_Start.cs, lines 294-311</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/2c10e7e2525ae175b57bff75cdc983f90e171ea0/src/Feature_Start.cs#L294-L311)

```csharp
/// <summary>Puts one startup item back to how it was before this app first switched it.</summary>
public static bool Reset(StartItem s)
{
    string was = Settings.Get(Key0(s), "");
    if (was.Length == 0) return false;
    if (s.Kind == "Service")
    {
        string[] p = was.Split('|');
        Util.RunResult r = Util.Run("sc.exe", "config \"" + s.SvcName + "\" start= " + p[0], 20000);
        if (r.Code != 0) throw new InvalidOperationException(((r.Out ?? "") + (r.Err ?? "")).Trim());
        if (p.Length > 1) PutDelayedFlag(s.SvcName, p[1]);
        s.Enabled = p[0] == "auto" || p[0] == "delayed-auto";
    }
    else Apply(s, was == "1");
    Settings.Set(Key0(s), "");
    Log.Info("Startup " + s.Kind + " '" + s.Name + "' reset");
    return true;
}
```

</details>
