<div align="center">

<img src="docs/logo.png" width="140" alt="IXC PC Ready logo">

# IXC PC Ready

**A free performance toolkit for Windows gamers and streamers.**<br>
Made by [InFerNoxC](https://github.com/infernoxc)

<a href="https://github.com/infernoxc/ixc-pc-ready/releases/download/v1.2.0/IXC-PC-Ready.exe"><img src="docs/download.svg" width="440" alt="Download IXC PC Ready"></a>

[All versions and checksums](https://github.com/infernoxc/ixc-pc-ready/releases) | [What it does to your PC](docs/README.md)

</div>

## Install in 3 steps

There is just **one file** to download.

1. Press **Download IXC PC Ready** above. You get one file, **`IXC-PC-Ready.exe`**.
2. Double-click it and click **Yes** when Windows asks for permission.
3. Click **Yes** on the install question. A shortcut appears on your Desktop and the app opens.

From then on, just double-click **IXC PC Ready** on your Desktop. You can delete the downloaded file.

Would rather not install? Click **No** in step 3 and it runs once without installing.

**You need:** Windows 10 or 11 (64-bit). Nothing else, no extra downloads.

> **Windows says "Windows protected your PC"?** The app is new and not yet code-signed, so Windows shows this for every new unsigned program. Click **More info**, then **Run anyway**. The full source is in this repository, and each release has a `.sha256` file so you can check your download is untouched.

To remove it later: **Settings > Apps > Installed apps > IXC PC Ready > Uninstall**.

## What it is

IXC PC Ready reads your hardware, shows which app is using your CPU, GPU and RAM in real time, and helps you get a smoother PC for gaming and streaming. **Nothing changes until you press a button, flip a switch or turn on an automatic option.**

![Game Mode](docs/screenshots/game-mode.png)

## Nothing hidden

Every option has a **?** beside it. Hover or click it to see what it does, what it does not do and how to undo it, with a link to the exact registry values, commands and source code:

**[What IXC PC Ready does to your PC](docs/README.md)**

## What you get

| Page | What it does |
|---|---|
| **Dashboard** | Live CPU, GPU, RAM and disk load, temperatures, and plain-English findings (mismatched RAM, monitor refresh rate not being used, no antivirus, and more). CPU temperature is read from MSI Afterburner or HWiNFO when one of them is running, because Windows does not expose it without a driver. |
| **Processes** | Every running app with its own CPU, GPU, RAM and VRAM use. Games are marked. |
| **Game Mode** | Detects your game the moment it starts and shows a live list of what it is doing. Modes: Competitive, Streaming, Heavy games, Silent/battery, Custom. Ends by itself when the game closes and puts everything back. |
| **App Profiles** | Every installed app and game, with CPU priority, disk priority, graphics card and fullscreen optimizations. Settings are written into Windows itself, so they stay after a restart with or without this app running. The page shows what the registry holds for each program. |
| **Clean & Optimize** | Choose what to clean: temp files, shader caches, crash dumps, update cache, Windows component store, memory. SSD TRIM for SSD and NVMe drives. |
| **Debloat** | Remove apps and switch off services you do not need, each marked Safe, Caution or Avoid. |
| **Updates** | Scans every installed app through winget, updates the ones you pick with live output and a plain-language reason if one fails, and checks drivers. |
| **Startup & Services** | Everything that starts with Windows, with an on/off switch. Protected items (security, drivers, anti-cheat) are locked. |
| **Installed Apps** | Every installed app and game, its size, and what it is using right now. |
| **Crash Center** | Reads 30 days of Windows logs and explains why apps crashed and what looks mismatched on your PC. |
| **Taskbar** | Icon position, search, button grouping, clock seconds, auto-hide, colour and ready-made styles, using the settings Windows itself has. Works alongside StartAllBack and opens its settings. |
| **Smart Tune** | Gaming, Balanced, Competitive, Streaming, Low-end and Laptop levels. Each button shows how many of its settings are on right now, read from Windows. Old values are saved first. DNS speed test and page file size. |
| **Game Overlays** | Block the Steam, Discord, EA, Epic and Ubisoft in-game overlays and Vulkan layers, and switch them back on. |
| **Settings & About** | Restore points, reset everything the app changed, export and import your choices, check for updates. |

## New in 1.3.0

- A **Taskbar** page: position, search, grouping, clock seconds, auto-hide, colour and ready-made styles, each with Reset.
- **Virtual memory:** a table of suggested sizes for 4 to 64 GB of RAM, clear "Applied" messages, and the size boxes now show their numbers.
- **Game Overlays:** every item says what it is, whether to block it and exactly what changes.
- An explanation for every option, linked to its code.
- **Reset** buttons on options and sections: they put back what this app changed.
- A Windows restore point before the first change you start in a session.
- App Profiles: per-setting reset, DPI scaling override and one-click recommended priorities.
- DNS speed test, leftover scan after uninstalling, selective updates.
- The in-app update now reopens the new version reliably.

The window is resizable and adapts to any monitor, including portrait.

More screenshots: [Dashboard](docs/screenshots/dashboard.png), [Smart Tune](docs/screenshots/smart-tune.png), [App Profiles](docs/screenshots/app-profiles.png), [Game Overlays](docs/screenshots/game-overlays.png), [Taskbar](docs/screenshots/taskbar.png), [Clean & Optimize](docs/screenshots/clean.png), [Debloat](docs/screenshots/debloat.png), [Startup & Services](docs/screenshots/startup.png), [Crash Center](docs/screenshots/crash-report.png), [Settings](docs/screenshots/settings.png).

## Updating

Press **Check for update** at the bottom left. The app downloads the new release from this page, checks it against its `.sha256` file, replaces itself and opens again.

## How to use it (first time)

1. Open **Dashboard** and read the findings. They tell you what is worth fixing on *your* PC.
2. Open **Smart Tune** and press **Apply all recommended**. **Revert all** or the **Reset** buttons put the old values back.
3. Open **Startup & Services** and switch off what you do not need at boot.
4. Before a gaming session, open **Game Mode**, choose which apps may be closed, and press **Start Game Mode**.

## Safety

- No account and no telemetry. The network is used for the update check against GitHub (can be switched off), winget and Windows Update when you use the Updates page, the DNS speed test when you start it, and links you click.
- Old values are saved before Windows settings change, and a restore point is made first. [What a reset cannot undo](docs/README.md#safety-net): deleted temporary files, removed apps and installed updates.
- Startup items are switched off, never deleted.
- Defender, Firewall, UAC and anti-cheat are never turned off. Windows Update is never disabled; Game Mode's heavy mode and the update cache cleaner stop its service for a short time and start it again.
- Priority settings are never written for Vanguard or Riot programs.
- It never changes your FPS cap or in-game settings.
- Game Mode never closes your game, OBS or anti-cheat, and gives paused services back when it ends.
- Tested on every change by [applying and resetting the settings on a clean Windows machine](tests/CleanMachineTest.cs). No test covers every PC, so keep restore points switched on.

The app asks for administrator rights because reading system data and changing services needs it.

## FAQ

**Will it make my FPS jump by a huge amount?** No tool can do that honestly. It removes background load, so you get steadier frame times and fewer stutters, mostly on PCs that are busy or misconfigured.

**Is it safe with Valorant, PUBG, Fortnite and other anti-cheat games?** Yes. It does not inject into, read the memory of, or modify any game. Anti-cheat services are locked and never touched.

**Something looks wrong after a change.** Press the **Reset** button of that option, or *Settings & About > Reset everything this app changed*, or use System Restore.

**Where are my settings and backups?** In `C:\ProgramData\InFerNoxC\PC-Ready`. The *Settings & About* page has an "Open data folder" button.

**How do I start it with Windows?** *Settings & About > Start with Windows*. It is off by default.

**It found a problem I do not understand.** Open the *Crash Center* page and press *Save report*. Attach that file when you [open an issue](https://github.com/infernoxc/ixc-pc-ready/issues/new).

## Build from source

You only need Windows. The .NET Framework compiler that ships with Windows is used, so there is nothing to install.

```
powershell -ExecutionPolicy Bypass -File build\build.ps1
```

The app is built to `build\out\IXC-PC-Ready.exe`, and the single release file plus its checksum are copied to `dist\`.

## Contributing

Bug reports and ideas are welcome in [Issues](https://github.com/infernoxc/ixc-pc-ready/issues). Please include your Windows version and, if you can, the saved Crash Report.

## Licence

MIT, see [LICENSE](LICENSE). Copyright (c) 2026 InFerNoxC.
