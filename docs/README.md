# What IXC PC Ready does to your PC

Every option in the app has a **?** next to it. It says what the option does, what it does not do, how to undo it, and links to the page here with the exact registry values, commands and source code.

| Page in the app | Options explained |
|---|---|
| [Dashboard](dashboard.md) | page overview |
| [Processes](processes.md) | page overview |
| [Game Mode](game-mode.md) | 22 |
| [Clean and Optimize](clean.md) | 23 |
| [Updates](updates.md) | 8 |
| [Smart Tune](smart-tune.md) | 32 |
| [App Profiles](app-profiles.md) | 7 |
| [Game Overlays](game-overlays.md) | 20 |
| [Taskbar](taskbar.md) | 22 |
| [Installed Apps](installed-apps.md) | 4 |
| [Startup and Services](startup.md) | 19 |
| [Debloat](debloat.md) | 99 |
| [Crash Center](crash-center.md) | 6 |
| [About and Settings](settings.md) | 13 |

## Safety net

- Before the first change you start in a session (a setting, a clean-up, an uninstall, Game Mode) the app makes a Windows restore point. If Windows cannot make one, it says so and asks before going on. App updates have their own restore point option. Scheduled and automatic runs do not make one.
- Settings the app changes are saved first. The **Reset** buttons write the saved value back.
- A reset cannot bring back deleted temporary files, reinstall a removed app by itself, or undo an installed update.

## How this is tested

On every change, GitHub builds the app on a clean Windows Server machine, applies its reversible settings, resets them and compares Windows before and after ([the test](../tests/CleanMachineTest.cs), [the runs](https://github.com/infernoxc/ixc-pc-ready/actions)). Removing apps, installing updates and uninstalling programs are not run by that test. A test machine is not your PC: hardware, drivers and Windows editions differ, so keep the restore point switched on.
