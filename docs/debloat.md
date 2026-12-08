# Debloat

[All pages](README.md) | [Download](https://github.com/infernoxc/ixc-pc-ready/releases/latest)

Removes Store apps and disables services you do not need.

**What it does not do:** It does not remove the Microsoft Store, drivers, security parts or system frameworks.

**How to undo:** Services: switch off again. Apps: reinstall from the Microsoft Store.

## On this page

**Services:** [Connected User Experiences and Telemetry](#svc-diagtrack), [WAP push message routing](#svc-dmwappushservice), [Windows Error Reporting](#svc-wersvc), [Program Compatibility Assistant](#svc-pcasvc), [Diagnostics Hub collector](#svc-diagnosticshub-standardcollector-service), [Xbox Live Auth Manager](#svc-xblauthmanager), [Xbox Live Game Save](#svc-xblgamesave), [Xbox Live Networking](#svc-xboxnetapisvc), [Xbox Accessory Management](#svc-xboxgipsvc), [Print Spooler](#svc-spooler), [Printer Extensions and Notifications](#svc-printnotify), [Fax](#svc-fax), [Remote Registry](#svc-remoteregistry), [Remote Desktop Services](#svc-termservice), [Remote Desktop Configuration](#svc-sessionenv), [Remote Desktop port redirector](#svc-umrdpservice), [Windows Remote Management](#svc-winrm), [Routing and Remote Access](#svc-remoteaccess), [Link-Layer Topology Discovery Mapper](#svc-lltdsvc), [Function Discovery Resource Publication](#svc-fdrespub), [SSDP Discovery](#svc-ssdpsrv), [UPnP Device Host](#svc-upnphost), [Internet Connection Sharing](#svc-sharedaccess), [Windows Mobile Hotspot Service](#svc-icssvc), [Bluetooth Support Service](#svc-bthserv), [Bluetooth Audio Gateway](#svc-btagservice), [Wi-Fi Direct Services Connection Manager](#svc-wfdsconmgrsvc), [Windows Search indexer](#svc-wsearch), [Geolocation Service](#svc-lfsvc), [Sensor Monitoring Service](#svc-sensrsvc), [Sensor Service](#svc-sensorservice), [Downloaded Maps Manager](#svc-mapsbroker), [Retail Demo Service](#svc-retaildemo), [Phone Service](#svc-phonesvc), [Wallet Service](#svc-walletservice), [Windows Media Player Network Sharing](#svc-wmpnetworksvc), [Touch Keyboard and Handwriting Panel](#svc-tabletinputservice), [Smart Card](#svc-scardsvr), [Smart Card Device Enumeration](#svc-scdeviceenum), [Parental Controls](#svc-wpcmonsvc), [Windows Insider Service](#svc-wisvc), [Hyper-V Heartbeat](#svc-vmicheartbeat), [Hyper-V Guest Shutdown](#svc-vmicshutdown), [Hyper-V Time Synchronization](#svc-vmictimesync), [Hyper-V Data Exchange](#svc-vmickvpexchange), [Hyper-V Remote Desktop Virtualization](#svc-vmicrdv)

**Apps you can remove:** [News](#app-microsoft-bingnews), [Weather](#app-microsoft-bingweather), [Money](#app-microsoft-bingfinance), [Sports](#app-microsoft-bingsports), [Bing search app](#app-microsoft-bingsearch), [Solitaire and casual games](#app-microsoft-microsoftsolitairecollection), [Microsoft 365 (Office) hub](#app-microsoft-microsoftofficehub), [Feedback Hub](#app-microsoft-windowsfeedbackhub), [Get Help](#app-microsoft-gethelp), [Tips](#app-microsoft-getstarted), [People](#app-microsoft-people), [Maps](#app-microsoft-windowsmaps), [Movies and TV](#app-microsoft-zunevideo), [Media Player](#app-microsoft-zunemusic), [Microsoft To Do](#app-microsoft-todos), [Sticky Notes](#app-microsoft-microsoftstickynotes), [Power Automate](#app-microsoft-powerautomatedesktop), [Dev Home](#app-microsoft-windows-devhome), [New Outlook](#app-microsoft-outlookforwindows), [Mail and Calendar (old)](#app-microsoft-windowscommunicationsapps), [Microsoft Family](#app-microsoftcorporationii-microsoftfamily), [Clipchamp video editor](#app-clipchamp-clipchamp), [Cortana](#app-microsoft-549981c3f5f10), [Copilot app](#app-microsoft-copilot), [Copilot provider](#app-microsoft-windows-ai-copilot-provider), [Widgets (Windows Web Experience Pack)](#app-microsoftwindows-client-webexperience), [Xbox Console Companion](#app-microsoft-xboxapp), [Xbox app](#app-microsoft-gamingapp), [Xbox Game Bar](#app-microsoft-xboxgamingoverlay), [Xbox Game overlay](#app-microsoft-xboxgameoverlay), [Xbox speech overlay](#app-microsoft-xboxspeechtotextoverlay), [Xbox sign-in UI](#app-microsoft-xbox-tcui), [Mixed Reality Portal](#app-microsoft-mixedreality-portal), [3D Viewer](#app-microsoft-microsoft3dviewer), [Print 3D](#app-microsoft-print3d), [3D Builder](#app-microsoft-3dbuilder), [Phone Link](#app-microsoft-yourphone), [Skype](#app-microsoft-skypeapp), [Microsoft Teams (personal)](#app-microsoftteams), [Microsoft Teams (personal, new)](#app-msteams), [Candy Crush and King games](#app-king-com), [Disney+](#app--disney), [TikTok](#app--tiktok), [Instagram](#app--instagram), [Facebook](#app--facebook), [Netflix](#app--netflix), [Prime Video](#app--primevideo), [LinkedIn](#app--linkedin), [Twitter / X](#app--twitter), [Hulu](#app--hulu), [Amazon Alexa](#app--amazonalexa), [Spotify (Store version)](#app--spotifymusic), [Other Store apps](#app-other)

[The code that makes the changes](#code)

## Services

<a name="svc-diagtrack"></a>
### Connected User Experiences and Telemetry

Disables the service. Collects usage data and sends it to Microsoft.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\DiagTrack
    Start = 4 (Disabled), then: sc stop "DiagTrack"
```

Declared in [Feature_Debloat.cs, line 214](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L214):

```csharp
S("Telemetry and diagnostics", "DiagTrack", "Connected User Experiences and Telemetry", "Low", "Collects usage data and sends it to Microsoft."),
```

[See the code that applies and undoes this](#code)

<a name="svc-dmwappushservice"></a>
### WAP push message routing

Disables the service. Used by telemetry and mobile-style push messages.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\dmwappushservice
    Start = 4 (Disabled), then: sc stop "dmwappushservice"
```

Declared in [Feature_Debloat.cs, line 215](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L215):

```csharp
S("Telemetry and diagnostics", "dmwappushservice", "WAP push message routing", "Low", "Used by telemetry and mobile-style push messages."),
```

[See the code that applies and undoes this](#code)

<a name="svc-wersvc"></a>
### Windows Error Reporting

Disables the service. Uploads crash reports. Crash Center reads the event log, not this service.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\WerSvc
    Start = 4 (Disabled), then: sc stop "WerSvc"
```

Declared in [Feature_Debloat.cs, line 216](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L216):

```csharp
S("Telemetry and diagnostics", "WerSvc", "Windows Error Reporting", "Low", "Uploads crash reports. Crash Center reads the event log, not this service."),
```

[See the code that applies and undoes this](#code)

<a name="svc-pcasvc"></a>
### Program Compatibility Assistant

Disables the service. Pops up compatibility prompts for old programs.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\PcaSvc
    Start = 4 (Disabled), then: sc stop "PcaSvc"
```

Declared in [Feature_Debloat.cs, line 217](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L217):

```csharp
S("Telemetry and diagnostics", "PcaSvc", "Program Compatibility Assistant", "Low", "Pops up compatibility prompts for old programs."),
```

[See the code that applies and undoes this](#code)

<a name="svc-diagnosticshub-standardcollector-service"></a>
### Diagnostics Hub collector

Disables the service. Developer diagnostics. Not used while gaming.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\diagnosticshub.standardcollector.service
    Start = 4 (Disabled), then: sc stop "diagnosticshub.standardcollector.service"
```

Declared in [Feature_Debloat.cs, line 218](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L218):

```csharp
S("Telemetry and diagnostics", "diagnosticshub.standardcollector.service", "Diagnostics Hub collector", "Low", "Developer diagnostics. Not used while gaming."),
```

[See the code that applies and undoes this](#code)

<a name="svc-xblauthmanager"></a>
### Xbox Live Auth Manager

Disables the service. Sign-in for Xbox services. Games from the Store and Game Pass need it.

- **Does not:** Does not delete the service or its files. Do not disable it if you use that feature.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\XblAuthManager
    Start = 4 (Disabled), then: sc stop "XblAuthManager"
```

Declared in [Feature_Debloat.cs, line 220](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L220):

```csharp
S("Xbox and Game Pass (only if you do not use them)", "XblAuthManager", "Xbox Live Auth Manager", "Medium", "Sign-in for Xbox services. Games from the Store and Game Pass need it."),
```

[See the code that applies and undoes this](#code)

<a name="svc-xblgamesave"></a>
### Xbox Live Game Save

Disables the service. Cloud saves for Xbox and Store games.

- **Does not:** Does not delete the service or its files. Do not disable it if you use that feature.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\XblGameSave
    Start = 4 (Disabled), then: sc stop "XblGameSave"
```

Declared in [Feature_Debloat.cs, line 221](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L221):

```csharp
S("Xbox and Game Pass (only if you do not use them)", "XblGameSave", "Xbox Live Game Save", "Medium", "Cloud saves for Xbox and Store games."),
```

[See the code that applies and undoes this](#code)

<a name="svc-xboxnetapisvc"></a>
### Xbox Live Networking

Disables the service. Xbox party chat and multiplayer for Store games.

- **Does not:** Does not delete the service or its files. Do not disable it if you use that feature.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\XboxNetApiSvc
    Start = 4 (Disabled), then: sc stop "XboxNetApiSvc"
```

Declared in [Feature_Debloat.cs, line 222](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L222):

```csharp
S("Xbox and Game Pass (only if you do not use them)", "XboxNetApiSvc", "Xbox Live Networking", "Medium", "Xbox party chat and multiplayer for Store games."),
```

[See the code that applies and undoes this](#code)

<a name="svc-xboxgipsvc"></a>
### Xbox Accessory Management

Disables the service. Xbox controller extras. Controllers still work as plain gamepads.

- **Does not:** Does not delete the service or its files. Do not disable it if you use that feature.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\XboxGipSvc
    Start = 4 (Disabled), then: sc stop "XboxGipSvc"
```

Declared in [Feature_Debloat.cs, line 223](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L223):

```csharp
S("Xbox and Game Pass (only if you do not use them)", "XboxGipSvc", "Xbox Accessory Management", "Medium", "Xbox controller extras. Controllers still work as plain gamepads."),
```

[See the code that applies and undoes this](#code)

<a name="svc-spooler"></a>
### Print Spooler

Disables the service. Needed to print. Safe to disable on a PC with no printer. Also closes a long-running source of security bugs.

- **Does not:** Does not delete the service or its files. Do not disable it if you use that feature.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\Spooler
    Start = 4 (Disabled), then: sc stop "Spooler"
```

Declared in [Feature_Debloat.cs, line 225](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L225):

```csharp
S("Printing and fax", "Spooler", "Print Spooler", "Medium", "Needed to print. Safe to disable on a PC with no printer. Also closes a long-running source of security bugs."),
```

[See the code that applies and undoes this](#code)

<a name="svc-printnotify"></a>
### Printer Extensions and Notifications

Disables the service. Pop-ups from printers.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\PrintNotify
    Start = 4 (Disabled), then: sc stop "PrintNotify"
```

Declared in [Feature_Debloat.cs, line 226](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L226):

```csharp
S("Printing and fax", "PrintNotify", "Printer Extensions and Notifications", "Low", "Pop-ups from printers."),
```

[See the code that applies and undoes this](#code)

<a name="svc-fax"></a>
### Fax

Disables the service. Fax support. Almost nobody uses it.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\Fax
    Start = 4 (Disabled), then: sc stop "Fax"
```

Declared in [Feature_Debloat.cs, line 227](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L227):

```csharp
S("Printing and fax", "Fax", "Fax", "Low", "Fax support. Almost nobody uses it."),
```

[See the code that applies and undoes this](#code)

<a name="svc-remoteregistry"></a>
### Remote Registry

Disables the service. Lets other PCs edit your registry. Off is the safe state.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\RemoteRegistry
    Start = 4 (Disabled), then: sc stop "RemoteRegistry"
```

Declared in [Feature_Debloat.cs, line 229](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L229):

```csharp
S("Remote access", "RemoteRegistry", "Remote Registry", "Low", "Lets other PCs edit your registry. Off is the safe state."),
```

[See the code that applies and undoes this](#code)

<a name="svc-termservice"></a>
### Remote Desktop Services

Disables the service. Lets you or others connect to this PC remotely. Keep it if you use Remote Desktop.

- **Does not:** Does not delete the service or its files. Do not disable it if you use that feature.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\TermService
    Start = 4 (Disabled), then: sc stop "TermService"
```

Declared in [Feature_Debloat.cs, line 230](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L230):

```csharp
S("Remote access", "TermService", "Remote Desktop Services", "Medium", "Lets you or others connect to this PC remotely. Keep it if you use Remote Desktop."),
```

[See the code that applies and undoes this](#code)

<a name="svc-sessionenv"></a>
### Remote Desktop Configuration

Disables the service. Goes with Remote Desktop.

- **Does not:** Does not delete the service or its files. Do not disable it if you use that feature.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\SessionEnv
    Start = 4 (Disabled), then: sc stop "SessionEnv"
```

Declared in [Feature_Debloat.cs, line 231](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L231):

```csharp
S("Remote access", "SessionEnv", "Remote Desktop Configuration", "Medium", "Goes with Remote Desktop."),
```

[See the code that applies and undoes this](#code)

<a name="svc-umrdpservice"></a>
### Remote Desktop port redirector

Disables the service. Goes with Remote Desktop.

- **Does not:** Does not delete the service or its files. Do not disable it if you use that feature.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\UmRdpService
    Start = 4 (Disabled), then: sc stop "UmRdpService"
```

Declared in [Feature_Debloat.cs, line 232](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L232):

```csharp
S("Remote access", "UmRdpService", "Remote Desktop port redirector", "Medium", "Goes with Remote Desktop."),
```

[See the code that applies and undoes this](#code)

<a name="svc-winrm"></a>
### Windows Remote Management

Disables the service. Remote administration. Not needed at home.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\WinRM
    Start = 4 (Disabled), then: sc stop "WinRM"
```

Declared in [Feature_Debloat.cs, line 233](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L233):

```csharp
S("Remote access", "WinRM", "Windows Remote Management", "Low", "Remote administration. Not needed at home."),
```

[See the code that applies and undoes this](#code)

<a name="svc-remoteaccess"></a>
### Routing and Remote Access

Disables the service. Turns the PC into a router or VPN server.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\RemoteAccess
    Start = 4 (Disabled), then: sc stop "RemoteAccess"
```

Declared in [Feature_Debloat.cs, line 234](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L234):

```csharp
S("Remote access", "RemoteAccess", "Routing and Remote Access", "Low", "Turns the PC into a router or VPN server."),
```

[See the code that applies and undoes this](#code)

<a name="svc-lltdsvc"></a>
### Link-Layer Topology Discovery Mapper

Disables the service. Draws the network map. Not needed.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\lltdsvc
    Start = 4 (Disabled), then: sc stop "lltdsvc"
```

Declared in [Feature_Debloat.cs, line 236](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L236):

```csharp
S("Network discovery and sharing", "lltdsvc", "Link-Layer Topology Discovery Mapper", "Low", "Draws the network map. Not needed."),
```

[See the code that applies and undoes this](#code)

<a name="svc-fdrespub"></a>
### Function Discovery Resource Publication

Disables the service. Shows this PC to others on the network.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\FDResPub
    Start = 4 (Disabled), then: sc stop "FDResPub"
```

Declared in [Feature_Debloat.cs, line 237](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L237):

```csharp
S("Network discovery and sharing", "FDResPub", "Function Discovery Resource Publication", "Low", "Shows this PC to others on the network."),
```

[See the code that applies and undoes this](#code)

<a name="svc-ssdpsrv"></a>
### SSDP Discovery

Disables the service. Finds UPnP devices. Some routers use UPnP for game port forwarding.

- **Does not:** Does not delete the service or its files. Do not disable it if you use that feature.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\SSDPSRV
    Start = 4 (Disabled), then: sc stop "SSDPSRV"
```

Declared in [Feature_Debloat.cs, line 238](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L238):

```csharp
S("Network discovery and sharing", "SSDPSRV", "SSDP Discovery", "Medium", "Finds UPnP devices. Some routers use UPnP for game port forwarding."),
```

[See the code that applies and undoes this](#code)

<a name="svc-upnphost"></a>
### UPnP Device Host

Disables the service. Hosts UPnP devices on this PC. Not needed for games.

- **Does not:** Does not delete the service or its files. Do not disable it if you use that feature.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\upnphost
    Start = 4 (Disabled), then: sc stop "upnphost"
```

Declared in [Feature_Debloat.cs, line 239](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L239):

```csharp
S("Network discovery and sharing", "upnphost", "UPnP Device Host", "Medium", "Hosts UPnP devices on this PC. Not needed for games."),
```

[See the code that applies and undoes this](#code)

<a name="svc-sharedaccess"></a>
### Internet Connection Sharing

Disables the service. Shares this PC's internet with others.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\SharedAccess
    Start = 4 (Disabled), then: sc stop "SharedAccess"
```

Declared in [Feature_Debloat.cs, line 240](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L240):

```csharp
S("Network discovery and sharing", "SharedAccess", "Internet Connection Sharing", "Low", "Shares this PC's internet with others."),
```

[See the code that applies and undoes this](#code)

<a name="svc-icssvc"></a>
### Windows Mobile Hotspot Service

Disables the service. Mobile hotspot from this PC.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\icssvc
    Start = 4 (Disabled), then: sc stop "icssvc"
```

Declared in [Feature_Debloat.cs, line 241](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L241):

```csharp
S("Network discovery and sharing", "icssvc", "Windows Mobile Hotspot Service", "Low", "Mobile hotspot from this PC."),
```

[See the code that applies and undoes this](#code)

<a name="svc-bthserv"></a>
### Bluetooth Support Service

Disables the service. Needed for any Bluetooth device. Disable only on a PC with no Bluetooth.

- **Does not:** Does not delete the service or its files. Do not disable it if you use that feature.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\bthserv
    Start = 4 (Disabled), then: sc stop "bthserv"
```

Declared in [Feature_Debloat.cs, line 243](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L243):

```csharp
S("Bluetooth and wireless (only if you have none)", "bthserv", "Bluetooth Support Service", "Medium", "Needed for any Bluetooth device. Disable only on a PC with no Bluetooth."),
```

[See the code that applies and undoes this](#code)

<a name="svc-btagservice"></a>
### Bluetooth Audio Gateway

Disables the service. Bluetooth headsets as speakerphones.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\BTAGService
    Start = 4 (Disabled), then: sc stop "BTAGService"
```

Declared in [Feature_Debloat.cs, line 244](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L244):

```csharp
S("Bluetooth and wireless (only if you have none)", "BTAGService", "Bluetooth Audio Gateway", "Low", "Bluetooth headsets as speakerphones."),
```

[See the code that applies and undoes this](#code)

<a name="svc-wfdsconmgrsvc"></a>
### Wi-Fi Direct Services Connection Manager

Disables the service. Wi-Fi Direct to printers and TVs.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\WFDSConMgrSvc
    Start = 4 (Disabled), then: sc stop "WFDSConMgrSvc"
```

Declared in [Feature_Debloat.cs, line 245](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L245):

```csharp
S("Bluetooth and wireless (only if you have none)", "WFDSConMgrSvc", "Wi-Fi Direct Services Connection Manager", "Low", "Wi-Fi Direct to printers and TVs."),
```

[See the code that applies and undoes this](#code)

<a name="svc-wsearch"></a>
### Windows Search indexer

Disables the service. Makes Start and Explorer searches instant. Without it search is slower but works.

- **Does not:** Does not delete the service or its files. Do not disable it if you use that feature.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\WSearch
    Start = 4 (Disabled), then: sc stop "WSearch"
```

Declared in [Feature_Debloat.cs, line 247](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L247):

```csharp
S("Search and indexing", "WSearch", "Windows Search indexer", "Medium", "Makes Start and Explorer searches instant. Without it search is slower but works."),
```

[See the code that applies and undoes this](#code)

<a name="svc-lfsvc"></a>
### Geolocation Service

Disables the service. Location for apps. Not needed on a desktop.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\lfsvc
    Start = 4 (Disabled), then: sc stop "lfsvc"
```

Declared in [Feature_Debloat.cs, line 249](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L249):

```csharp
S("Location, sensors and consumer extras", "lfsvc", "Geolocation Service", "Low", "Location for apps. Not needed on a desktop."),
```

[See the code that applies and undoes this](#code)

<a name="svc-sensrsvc"></a>
### Sensor Monitoring Service

Disables the service. Light and tilt sensors, tablets only.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\SensrSvc
    Start = 4 (Disabled), then: sc stop "SensrSvc"
```

Declared in [Feature_Debloat.cs, line 250](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L250):

```csharp
S("Location, sensors and consumer extras", "SensrSvc", "Sensor Monitoring Service", "Low", "Light and tilt sensors, tablets only."),
```

[See the code that applies and undoes this](#code)

<a name="svc-sensorservice"></a>
### Sensor Service

Disables the service. Tablet sensors.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\SensorService
    Start = 4 (Disabled), then: sc stop "SensorService"
```

Declared in [Feature_Debloat.cs, line 251](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L251):

```csharp
S("Location, sensors and consumer extras", "SensorService", "Sensor Service", "Low", "Tablet sensors."),
```

[See the code that applies and undoes this](#code)

<a name="svc-mapsbroker"></a>
### Downloaded Maps Manager

Disables the service. Offline maps updates.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\MapsBroker
    Start = 4 (Disabled), then: sc stop "MapsBroker"
```

Declared in [Feature_Debloat.cs, line 252](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L252):

```csharp
S("Location, sensors and consumer extras", "MapsBroker", "Downloaded Maps Manager", "Low", "Offline maps updates."),
```

[See the code that applies and undoes this](#code)

<a name="svc-retaildemo"></a>
### Retail Demo Service

Disables the service. Shop demo mode. Never needed.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\RetailDemo
    Start = 4 (Disabled), then: sc stop "RetailDemo"
```

Declared in [Feature_Debloat.cs, line 253](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L253):

```csharp
S("Location, sensors and consumer extras", "RetailDemo", "Retail Demo Service", "Low", "Shop demo mode. Never needed."),
```

[See the code that applies and undoes this](#code)

<a name="svc-phonesvc"></a>
### Phone Service

Disables the service. Phone Link calling.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\PhoneSvc
    Start = 4 (Disabled), then: sc stop "PhoneSvc"
```

Declared in [Feature_Debloat.cs, line 254](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L254):

```csharp
S("Location, sensors and consumer extras", "PhoneSvc", "Phone Service", "Low", "Phone Link calling."),
```

[See the code that applies and undoes this](#code)

<a name="svc-walletservice"></a>
### Wallet Service

Disables the service. Digital wallet.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\WalletService
    Start = 4 (Disabled), then: sc stop "WalletService"
```

Declared in [Feature_Debloat.cs, line 255](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L255):

```csharp
S("Location, sensors and consumer extras", "WalletService", "Wallet Service", "Low", "Digital wallet."),
```

[See the code that applies and undoes this](#code)

<a name="svc-wmpnetworksvc"></a>
### Windows Media Player Network Sharing

Disables the service. Shares your media library on the network.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\WMPNetworkSvc
    Start = 4 (Disabled), then: sc stop "WMPNetworkSvc"
```

Declared in [Feature_Debloat.cs, line 256](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L256):

```csharp
S("Location, sensors and consumer extras", "WMPNetworkSvc", "Windows Media Player Network Sharing", "Low", "Shares your media library on the network."),
```

[See the code that applies and undoes this](#code)

<a name="svc-tabletinputservice"></a>
### Touch Keyboard and Handwriting Panel

Disables the service. Touch screens and pens only.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\TabletInputService
    Start = 4 (Disabled), then: sc stop "TabletInputService"
```

Declared in [Feature_Debloat.cs, line 257](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L257):

```csharp
S("Location, sensors and consumer extras", "TabletInputService", "Touch Keyboard and Handwriting Panel", "Low", "Touch screens and pens only."),
```

[See the code that applies and undoes this](#code)

<a name="svc-scardsvr"></a>
### Smart Card

Disables the service. Smart-card readers. Needed in some offices.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\SCardSvr
    Start = 4 (Disabled), then: sc stop "SCardSvr"
```

Declared in [Feature_Debloat.cs, line 258](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L258):

```csharp
S("Location, sensors and consumer extras", "SCardSvr", "Smart Card", "Low", "Smart-card readers. Needed in some offices."),
```

[See the code that applies and undoes this](#code)

<a name="svc-scdeviceenum"></a>
### Smart Card Device Enumeration

Disables the service. Goes with Smart Card.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\ScDeviceEnum
    Start = 4 (Disabled), then: sc stop "ScDeviceEnum"
```

Declared in [Feature_Debloat.cs, line 259](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L259):

```csharp
S("Location, sensors and consumer extras", "ScDeviceEnum", "Smart Card Device Enumeration", "Low", "Goes with Smart Card."),
```

[See the code that applies and undoes this](#code)

<a name="svc-wpcmonsvc"></a>
### Parental Controls

Disables the service. Family safety rules.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\WpcMonSvc
    Start = 4 (Disabled), then: sc stop "WpcMonSvc"
```

Declared in [Feature_Debloat.cs, line 260](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L260):

```csharp
S("Location, sensors and consumer extras", "WpcMonSvc", "Parental Controls", "Low", "Family safety rules."),
```

[See the code that applies and undoes this](#code)

<a name="svc-wisvc"></a>
### Windows Insider Service

Disables the service. Insider preview builds.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\wisvc
    Start = 4 (Disabled), then: sc stop "wisvc"
```

Declared in [Feature_Debloat.cs, line 261](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L261):

```csharp
S("Location, sensors and consumer extras", "wisvc", "Windows Insider Service", "Low", "Insider preview builds."),
```

[See the code that applies and undoes this](#code)

<a name="svc-vmicheartbeat"></a>
### Hyper-V Heartbeat

Disables the service. Only used inside a virtual machine.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\vmicheartbeat
    Start = 4 (Disabled), then: sc stop "vmicheartbeat"
```

Declared in [Feature_Debloat.cs, line 263](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L263):

```csharp
S("Virtual machine guest services (host PCs do not need them)", "vmicheartbeat", "Hyper-V Heartbeat", "Low", "Only used inside a virtual machine."),
```

[See the code that applies and undoes this](#code)

<a name="svc-vmicshutdown"></a>
### Hyper-V Guest Shutdown

Disables the service. Only used inside a virtual machine.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\vmicshutdown
    Start = 4 (Disabled), then: sc stop "vmicshutdown"
```

Declared in [Feature_Debloat.cs, line 264](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L264):

```csharp
S("Virtual machine guest services (host PCs do not need them)", "vmicshutdown", "Hyper-V Guest Shutdown", "Low", "Only used inside a virtual machine."),
```

[See the code that applies and undoes this](#code)

<a name="svc-vmictimesync"></a>
### Hyper-V Time Synchronization

Disables the service. Only used inside a virtual machine.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\vmictimesync
    Start = 4 (Disabled), then: sc stop "vmictimesync"
```

Declared in [Feature_Debloat.cs, line 265](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L265):

```csharp
S("Virtual machine guest services (host PCs do not need them)", "vmictimesync", "Hyper-V Time Synchronization", "Low", "Only used inside a virtual machine."),
```

[See the code that applies and undoes this](#code)

<a name="svc-vmickvpexchange"></a>
### Hyper-V Data Exchange

Disables the service. Only used inside a virtual machine.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\vmickvpexchange
    Start = 4 (Disabled), then: sc stop "vmickvpexchange"
```

Declared in [Feature_Debloat.cs, line 266](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L266):

```csharp
S("Virtual machine guest services (host PCs do not need them)", "vmickvpexchange", "Hyper-V Data Exchange", "Low", "Only used inside a virtual machine."),
```

[See the code that applies and undoes this](#code)

<a name="svc-vmicrdv"></a>
### Hyper-V Remote Desktop Virtualization

Disables the service. Only used inside a virtual machine.

- **Does not:** Does not delete the service or its files.
- **Undo:** Switch it off: the previous start type is restored. Restart to be sure.

**Exactly what changes on your PC**

```
HKLM\SYSTEM\CurrentControlSet\Services\vmicrdv
    Start = 4 (Disabled), then: sc stop "vmicrdv"
```

Declared in [Feature_Debloat.cs, line 267](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L267):

```csharp
S("Virtual machine guest services (host PCs do not need them)", "vmicrdv", "Hyper-V Remote Desktop Virtualization", "Low", "Only used inside a virtual machine.")
```

[See the code that applies and undoes this](#code)

## Apps you can remove

<a name="app-microsoft-bingnews"></a>
### News

Removes this Store app. Headlines app. Nothing else depends on it.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.BingNews>
```

Declared in [Feature_Debloat.cs, line 39](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L39):

```csharp
A("Microsoft.BingNews", "News", ms, "Low", true, "Headlines app. Nothing else depends on it."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-bingweather"></a>
### Weather

Removes this Store app. Weather app. The taskbar weather is separate.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.BingWeather>
```

Declared in [Feature_Debloat.cs, line 40](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L40):

```csharp
A("Microsoft.BingWeather", "Weather", ms, "Low", true, "Weather app. The taskbar weather is separate."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-bingfinance"></a>
### Money

Removes this Store app. Finance news app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.BingFinance>
```

Declared in [Feature_Debloat.cs, line 41](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L41):

```csharp
A("Microsoft.BingFinance", "Money", ms, "Low", true, "Finance news app."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-bingsports"></a>
### Sports

Removes this Store app. Sports news app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.BingSports>
```

Declared in [Feature_Debloat.cs, line 42](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L42):

```csharp
A("Microsoft.BingSports", "Sports", ms, "Low", true, "Sports news app."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-bingsearch"></a>
### Bing search app

Removes this Store app. Web search shortcut.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.BingSearch>
```

Declared in [Feature_Debloat.cs, line 43](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L43):

```csharp
A("Microsoft.BingSearch", "Bing search app", ms, "Low", true, "Web search shortcut."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-microsoftsolitairecollection"></a>
### Solitaire and casual games

Removes this Store app. Ad-supported card games.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.MicrosoftSolitaireCollection>
```

Declared in [Feature_Debloat.cs, line 44](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L44):

```csharp
A("Microsoft.MicrosoftSolitaireCollection", "Solitaire and casual games", ms, "Low", true, "Ad-supported card games."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-microsoftofficehub"></a>
### Microsoft 365 (Office) hub

Removes this Store app. An ad for Microsoft 365. Installed Office apps are not affected.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.MicrosoftOfficeHub>
```

Declared in [Feature_Debloat.cs, line 45](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L45):

```csharp
A("Microsoft.MicrosoftOfficeHub", "Microsoft 365 (Office) hub", ms, "Low", true, "An ad for Microsoft 365. Installed Office apps are not affected."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-windowsfeedbackhub"></a>
### Feedback Hub

Removes this Store app. Sends feedback to Microsoft.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.WindowsFeedbackHub>
```

Declared in [Feature_Debloat.cs, line 46](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L46):

```csharp
A("Microsoft.WindowsFeedbackHub", "Feedback Hub", ms, "Low", true, "Sends feedback to Microsoft."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-gethelp"></a>
### Get Help

Removes this Store app. Support chat shortcut.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.GetHelp>
```

Declared in [Feature_Debloat.cs, line 47](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L47):

```csharp
A("Microsoft.GetHelp", "Get Help", ms, "Low", true, "Support chat shortcut."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-getstarted"></a>
### Tips

Removes this Store app. Pop-up tips.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.Getstarted>
```

Declared in [Feature_Debloat.cs, line 48](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L48):

```csharp
A("Microsoft.Getstarted", "Tips", ms, "Low", true, "Pop-up tips."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-people"></a>
### People

Removes this Store app. Contacts app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.People>
```

Declared in [Feature_Debloat.cs, line 49](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L49):

```csharp
A("Microsoft.People", "People", ms, "Low", true, "Contacts app."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-windowsmaps"></a>
### Maps

Removes this Store app. Offline maps app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.WindowsMaps>
```

Declared in [Feature_Debloat.cs, line 50](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L50):

```csharp
A("Microsoft.WindowsMaps", "Maps", ms, "Low", true, "Offline maps app."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-zunevideo"></a>
### Movies and TV

Removes this Store app. Video store app. VLC and other players are not affected.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.ZuneVideo>
```

Declared in [Feature_Debloat.cs, line 51](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L51):

```csharp
A("Microsoft.ZuneVideo", "Movies and TV", ms, "Low", true, "Video store app. VLC and other players are not affected."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-zunemusic"></a>
### Media Player

Removes this Store app. The built-in music and video player. Keep it if you use it.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks. Read the note first: you may still need it.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.ZuneMusic>
```

Declared in [Feature_Debloat.cs, line 52](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L52):

```csharp
A("Microsoft.ZuneMusic", "Media Player", ms, "Medium", false, "The built-in music and video player. Keep it if you use it."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-todos"></a>
### Microsoft To Do

Removes this Store app. Task list app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.Todos>
```

Declared in [Feature_Debloat.cs, line 53](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L53):

```csharp
A("Microsoft.Todos", "Microsoft To Do", ms, "Low", false, "Task list app."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-microsoftstickynotes"></a>
### Sticky Notes

Removes this Store app. Desktop notes.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.MicrosoftStickyNotes>
```

Declared in [Feature_Debloat.cs, line 54](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L54):

```csharp
A("Microsoft.MicrosoftStickyNotes", "Sticky Notes", ms, "Low", false, "Desktop notes."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-powerautomatedesktop"></a>
### Power Automate

Removes this Store app. Automation tool most people never open.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.PowerAutomateDesktop>
```

Declared in [Feature_Debloat.cs, line 55](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L55):

```csharp
A("Microsoft.PowerAutomateDesktop", "Power Automate", ms, "Low", true, "Automation tool most people never open."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-windows-devhome"></a>
### Dev Home

Removes this Store app. Developer dashboard.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.Windows.DevHome>
```

Declared in [Feature_Debloat.cs, line 56](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L56):

```csharp
A("Microsoft.Windows.DevHome", "Dev Home", ms, "Low", true, "Developer dashboard."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-outlookforwindows"></a>
### New Outlook

Removes this Store app. Mail app. Remove it if you use a browser or another mail program.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.OutlookForWindows>
```

Declared in [Feature_Debloat.cs, line 57](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L57):

```csharp
A("Microsoft.OutlookForWindows", "New Outlook", ms, "Low", true, "Mail app. Remove it if you use a browser or another mail program."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-windowscommunicationsapps"></a>
### Mail and Calendar (old)

Removes this Store app. Retired mail app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.windowscommunicationsapps>
```

Declared in [Feature_Debloat.cs, line 58](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L58):

```csharp
A("Microsoft.windowscommunicationsapps", "Mail and Calendar (old)", ms, "Low", true, "Retired mail app."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoftcorporationii-microsoftfamily"></a>
### Microsoft Family

Removes this Store app. Parental controls front end.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of MicrosoftCorporationII.MicrosoftFamily>
```

Declared in [Feature_Debloat.cs, line 59](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L59):

```csharp
A("MicrosoftCorporationII.MicrosoftFamily", "Microsoft Family", ms, "Low", true, "Parental controls front end."),
```

[See the code that applies and undoes this](#code)

<a name="app-clipchamp-clipchamp"></a>
### Clipchamp video editor

Removes this Store app. Online-first video editor.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Clipchamp.Clipchamp>
```

Declared in [Feature_Debloat.cs, line 60](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L60):

```csharp
A("Clipchamp.Clipchamp", "Clipchamp video editor", ms, "Low", true, "Online-first video editor."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-549981c3f5f10"></a>
### Cortana

Removes this Store app. Retired assistant.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.549981C3F5F10>
```

Declared in [Feature_Debloat.cs, line 61](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L61):

```csharp
A("Microsoft.549981C3F5F10", "Cortana", ms, "Low", true, "Retired assistant."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-copilot"></a>
### Copilot app

Removes this Store app. The Copilot assistant app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.Copilot>
```

Declared in [Feature_Debloat.cs, line 63](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L63):

```csharp
A("Microsoft.Copilot", "Copilot app", ai, "Low", true, "The Copilot assistant app."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-windows-ai-copilot-provider"></a>
### Copilot provider

Removes this Store app. Background part of Copilot.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.Windows.Ai.Copilot.Provider>
```

Declared in [Feature_Debloat.cs, line 64](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L64):

```csharp
A("Microsoft.Windows.Ai.Copilot.Provider", "Copilot provider", ai, "Low", true, "Background part of Copilot."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoftwindows-client-webexperience"></a>
### Widgets (Windows Web Experience Pack)

Removes this Store app. Powers the Widgets board and news feed. Removing it turns the Widgets button off.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks. Read the note first: you may still need it.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of MicrosoftWindows.Client.WebExperience>
```

Declared in [Feature_Debloat.cs, line 65](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L65):

```csharp
A("MicrosoftWindows.Client.WebExperience", "Widgets (Windows Web Experience Pack)", ai, "Medium", false, "Powers the Widgets board and news feed. Removing it turns the Widgets button off."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-xboxapp"></a>
### Xbox Console Companion

Removes this Store app. Old Xbox app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks. Read the note first: you may still need it.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.XboxApp>
```

Declared in [Feature_Debloat.cs, line 67](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L67):

```csharp
A("Microsoft.XboxApp", "Xbox Console Companion", xb, "Medium", false, "Old Xbox app."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-gamingapp"></a>
### Xbox app

Removes this Store app. Needed for Game Pass and Microsoft Store games. Keep it if you use either.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks. Read the note first: you may still need it.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.GamingApp>
```

Declared in [Feature_Debloat.cs, line 68](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L68):

```csharp
A("Microsoft.GamingApp", "Xbox app", xb, "Medium", false, "Needed for Game Pass and Microsoft Store games. Keep it if you use either."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-xboxgamingoverlay"></a>
### Xbox Game Bar

Removes this Store app. Win+G overlay and capture. OBS does not need it.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks. Read the note first: you may still need it.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.XboxGamingOverlay>
```

Declared in [Feature_Debloat.cs, line 69](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L69):

```csharp
A("Microsoft.XboxGamingOverlay", "Xbox Game Bar", xb, "Medium", false, "Win+G overlay and capture. OBS does not need it."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-xboxgameoverlay"></a>
### Xbox Game overlay

Removes this Store app. Part of Game Bar.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks. Read the note first: you may still need it.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.XboxGameOverlay>
```

Declared in [Feature_Debloat.cs, line 70](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L70):

```csharp
A("Microsoft.XboxGameOverlay", "Xbox Game overlay", xb, "Medium", false, "Part of Game Bar."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-xboxspeechtotextoverlay"></a>
### Xbox speech overlay

Removes this Store app. Part of Game Bar.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks. Read the note first: you may still need it.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.XboxSpeechToTextOverlay>
```

Declared in [Feature_Debloat.cs, line 71](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L71):

```csharp
A("Microsoft.XboxSpeechToTextOverlay", "Xbox speech overlay", xb, "Medium", false, "Part of Game Bar."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-xbox-tcui"></a>
### Xbox sign-in UI

Removes this Store app. Needed by some Store games to sign in.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks. Read the note first: you may still need it.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.Xbox.TCUI>
```

Declared in [Feature_Debloat.cs, line 72](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L72):

```csharp
A("Microsoft.Xbox.TCUI", "Xbox sign-in UI", xb, "Medium", false, "Needed by some Store games to sign in."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-mixedreality-portal"></a>
### Mixed Reality Portal

Removes this Store app. VR headset setup. Not for SteamVR.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.MixedReality.Portal>
```

Declared in [Feature_Debloat.cs, line 74](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L74):

```csharp
A("Microsoft.MixedReality.Portal", "Mixed Reality Portal", mr, "Low", true, "VR headset setup. Not for SteamVR."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-microsoft3dviewer"></a>
### 3D Viewer

Removes this Store app. 3D model viewer.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.Microsoft3DViewer>
```

Declared in [Feature_Debloat.cs, line 75](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L75):

```csharp
A("Microsoft.Microsoft3DViewer", "3D Viewer", mr, "Low", true, "3D model viewer."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-print3d"></a>
### Print 3D

Removes this Store app. 3D printing app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.Print3D>
```

Declared in [Feature_Debloat.cs, line 76](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L76):

```csharp
A("Microsoft.Print3D", "Print 3D", mr, "Low", true, "3D printing app."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-3dbuilder"></a>
### 3D Builder

Removes this Store app. 3D modelling app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.3DBuilder>
```

Declared in [Feature_Debloat.cs, line 77](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L77):

```csharp
A("Microsoft.3DBuilder", "3D Builder", mr, "Low", true, "3D modelling app."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-yourphone"></a>
### Phone Link

Removes this Store app. Links an Android phone or iPhone. Keep it if you use it.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks. Read the note first: you may still need it.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.YourPhone>
```

Declared in [Feature_Debloat.cs, line 79](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L79):

```csharp
A("Microsoft.YourPhone", "Phone Link", co, "Medium", false, "Links an Android phone or iPhone. Keep it if you use it."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoft-skypeapp"></a>
### Skype

Removes this Store app. Retired chat app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of Microsoft.SkypeApp>
```

Declared in [Feature_Debloat.cs, line 80](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L80):

```csharp
A("Microsoft.SkypeApp", "Skype", co, "Low", true, "Retired chat app."),
```

[See the code that applies and undoes this](#code)

<a name="app-microsoftteams"></a>
### Microsoft Teams (personal)

Removes this Store app. Consumer Teams chat.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of MicrosoftTeams>
```

Declared in [Feature_Debloat.cs, line 81](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L81):

```csharp
A("MicrosoftTeams", "Microsoft Teams (personal)", co, "Low", true, "Consumer Teams chat."),
```

[See the code that applies and undoes this](#code)

<a name="app-msteams"></a>
### Microsoft Teams (personal, new)

Removes this Store app. Consumer Teams chat.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of MSTeams>
```

Declared in [Feature_Debloat.cs, line 82](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L82):

```csharp
A("MSTeams", "Microsoft Teams (personal, new)", co, "Low", true, "Consumer Teams chat."),
```

[See the code that applies and undoes this](#code)

<a name="app-king-com"></a>
### Candy Crush and King games

Removes this Store app. Pre-installed sponsored games.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of king.com.*>
```

Declared in [Feature_Debloat.cs, line 84](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L84):

```csharp
A("king.com.*", "Candy Crush and King games", sp, "Low", true, "Pre-installed sponsored games."),
```

[See the code that applies and undoes this](#code)

<a name="app--disney"></a>
### Disney+

Removes this Store app. Streaming app placed by the PC maker.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of *Disney*>
```

Declared in [Feature_Debloat.cs, line 85](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L85):

```csharp
A("*Disney*", "Disney+", sp, "Low", true, "Streaming app placed by the PC maker."),
```

[See the code that applies and undoes this](#code)

<a name="app--tiktok"></a>
### TikTok

Removes this Store app. Sponsored app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of *TikTok*>
```

Declared in [Feature_Debloat.cs, line 86](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L86):

```csharp
A("*TikTok*", "TikTok", sp, "Low", true, "Sponsored app."),
```

[See the code that applies and undoes this](#code)

<a name="app--instagram"></a>
### Instagram

Removes this Store app. Sponsored app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of *Instagram*>
```

Declared in [Feature_Debloat.cs, line 87](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L87):

```csharp
A("*Instagram*", "Instagram", sp, "Low", true, "Sponsored app."),
```

[See the code that applies and undoes this](#code)

<a name="app--facebook"></a>
### Facebook

Removes this Store app. Sponsored app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of *Facebook*>
```

Declared in [Feature_Debloat.cs, line 88](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L88):

```csharp
A("*Facebook*", "Facebook", sp, "Low", true, "Sponsored app."),
```

[See the code that applies and undoes this](#code)

<a name="app--netflix"></a>
### Netflix

Removes this Store app. Streaming app. You can still watch in the browser.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of *Netflix*>
```

Declared in [Feature_Debloat.cs, line 89](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L89):

```csharp
A("*Netflix*", "Netflix", sp, "Low", true, "Streaming app. You can still watch in the browser."),
```

[See the code that applies and undoes this](#code)

<a name="app--primevideo"></a>
### Prime Video

Removes this Store app. Streaming app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of *PrimeVideo*>
```

Declared in [Feature_Debloat.cs, line 90](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L90):

```csharp
A("*PrimeVideo*", "Prime Video", sp, "Low", true, "Streaming app."),
```

[See the code that applies and undoes this](#code)

<a name="app--linkedin"></a>
### LinkedIn

Removes this Store app. Sponsored app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of *LinkedIn*>
```

Declared in [Feature_Debloat.cs, line 91](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L91):

```csharp
A("*LinkedIn*", "LinkedIn", sp, "Low", true, "Sponsored app."),
```

[See the code that applies and undoes this](#code)

<a name="app--twitter"></a>
### Twitter / X

Removes this Store app. Sponsored app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of *Twitter*>
```

Declared in [Feature_Debloat.cs, line 92](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L92):

```csharp
A("*Twitter*", "Twitter / X", sp, "Low", true, "Sponsored app."),
```

[See the code that applies and undoes this](#code)

<a name="app--hulu"></a>
### Hulu

Removes this Store app. Streaming app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of *Hulu*>
```

Declared in [Feature_Debloat.cs, line 93](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L93):

```csharp
A("*Hulu*", "Hulu", sp, "Low", true, "Streaming app."),
```

[See the code that applies and undoes this](#code)

<a name="app--amazonalexa"></a>
### Amazon Alexa

Removes this Store app. Voice assistant app.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of *AmazonAlexa*>
```

Declared in [Feature_Debloat.cs, line 94](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L94):

```csharp
A("*AmazonAlexa*", "Amazon Alexa", sp, "Low", true, "Voice assistant app."),
```

[See the code that applies and undoes this](#code)

<a name="app--spotifymusic"></a>
### Spotify (Store version)

Removes this Store app. Remove only if you use the Spotify desktop installer or the web player.

- **Does not:** Removes it for your Windows account only. Never touches the Store, drivers, security parts or frameworks.
- **Undo:** Reinstall free from the Microsoft Store ('Removed by this app' list).

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full name of *SpotifyMusic*>
```

Declared in [Feature_Debloat.cs, line 95](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L95):

```csharp
A("*SpotifyMusic*", "Spotify (Store version)", sp, "Low", false, "Remove only if you use the Spotify desktop installer or the web player.")
```

[See the code that applies and undoes this](#code)

<a name="app-other"></a>
### Other Store apps

Removes a Store app that is not on the recommended list.

- **Does not:** The app cannot know whether you need it. Never ticked for you.
- **Undo:** Reinstall from the Microsoft Store.

**Exactly what changes on your PC**

```
Remove-AppxPackage -Package <full package name>
```

[See the code that applies and undoes this](#code)

<a name="code"></a>
## The code that makes the changes

Copied from the source of version 1.3.0. Open a block to read it, or follow the link to the file on GitHub.

<details>
<summary><code>Debloater.Protected</code> in Feature_Debloat.cs, lines 109-114</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L109-L114)

```csharp
public static bool Protected(string name)
{
    if (NeverRemove.Any(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase))) return true;
    string l = name.ToLowerInvariant();
    return l.Contains("vclibs") || l.Contains("net.native") || l.Contains("framework") || l.Contains("webview") || l.Contains("runtime") || l.Contains("nvidia") || l.Contains("radeon") || l.Contains("realtek") || l.Contains("advancedmicro") || l.StartsWith("amd") || l.Contains(".amd") || l.Contains("intelcorp") || l.StartsWith("intel") || l.Contains("security") || l.Contains("riotgames") || l.Contains("valve") || l.Contains(".steam") || l.StartsWith("steam") || l.Contains("battleye");
}
```

</details>

<details>
<summary><code>Debloater.Remove</code> in Feature_Debloat.cs, lines 168-177</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L168-L177)

```csharp
public static string Remove(BloatApp a)
{
    if (Protected(a.Name)) return "Protected app, not removed.";
    if (!System.Text.RegularExpressions.Regex.IsMatch(a.FullName, @"^[A-Za-z0-9._\-~]+$")) return "Unexpected package name.";
    Util.RunResult r = Util.Run("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"Remove-AppxPackage -Package '" + a.FullName + "' -ErrorAction Stop\"", 120000);
    if (r.Code != 0) return ((r.Err ?? "").Trim() + " " + (r.Out ?? "").Trim()).Trim().Split('\n')[0];
    try { File.AppendAllText(RemovedFile, a.Family + "\t" + a.Title + "\t" + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\r\n", Encoding.UTF8); } catch { }
    Log.Info("Removed Store app " + a.Name);
    return null;
}
```

</details>

<details>
<summary><code>Debloater.Reinstall</code> in Feature_Debloat.cs, lines 188-191</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L188-L191)

```csharp
public static void Reinstall(string family)
{
    try { Process.Start(new ProcessStartInfo("ms-windows-store://pdp/?PFN=" + family) { UseShellExecute = true }); } catch (Exception ex) { Log.Err(ex); }
}
```

</details>

<details>
<summary><code>SvcKit.Disable</code> in Feature_Debloat.cs, lines 299-320</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L299-L320)

```csharp
/// <summary>Disables a service. The original start type is saved first so Restore puts it back exactly.</summary>
public static string Disable(SvcEntry s)
{
    try
    {
        if (s.Start == 4) return null;
        using (RegistryKey k = Registry.LocalMachine.OpenSubKey(Key + s.Name, true))
        {
            if (k == null) return "Service not found.";
            if (string.IsNullOrEmpty(Settings.Get(Bk(s.Name), "")))
            {
                object v = k.GetValue("Start"), d = k.GetValue("DelayedAutostart");
                Settings.Set(Bk(s.Name), (v is int ? (int)v : 3) + "|" + (d is int ? (int)d : 0));
            }
            k.SetValue("Start", 4, RegistryValueKind.DWord);
        }
        Util.Run("sc.exe", "stop \"" + s.Name + "\"", 15000);
        SvcKit.Record("Disabled service " + s.Name + " (" + s.Title + ")");
        return null;
    }
    catch (Exception ex) { Log.Err("disable service " + s.Name, ex); return ex.Message; }
}
```

</details>

<details>
<summary><code>SvcKit.Restore</code> in Feature_Debloat.cs, lines 325-344</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Debloat.cs#L325-L344)

```csharp
public static string Restore(SvcEntry s)
{
    try
    {
        string bk = Settings.Get(Bk(s.Name), "");
        int start = 3, delayed = 0;
        if (bk.Length > 0) { string[] p = bk.Split('|'); int.TryParse(p[0], out start); if (p.Length > 1) int.TryParse(p[1], out delayed); }
        else if (s.Start != 4) return null;   // this app never changed it
        using (RegistryKey k = Registry.LocalMachine.OpenSubKey(Key + s.Name, true))
        {
            if (k == null) return "Service not found.";
            k.SetValue("Start", start, RegistryValueKind.DWord);
            if (delayed == 1) k.SetValue("DelayedAutostart", 1, RegistryValueKind.DWord); else k.DeleteValue("DelayedAutostart", false);
        }
        Settings.Set(Bk(s.Name), "");
        SvcKit.Record("Restored service " + s.Name + " to " + (start == 2 ? "automatic" : "manual"));
        return null;
    }
    catch (Exception ex) { Log.Err("restore service " + s.Name, ex); return ex.Message; }
}
```

</details>
