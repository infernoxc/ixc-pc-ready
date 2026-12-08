# Installed Apps

[All pages](README.md) | [Download](https://github.com/infernoxc/ixc-pc-ready/releases/latest)

Lists installed programs, uninstalls them with their own uninstaller and finds what they leave behind.

**What it does not do:** It does not remove a leftover without your tick and confirmation.

**How to undo:** Files go to the Recycle Bin and registry keys are exported first.

## On this page

**Buttons:** [Find all leftovers](#btn-leftovers)

**Leftovers after uninstalling:** [Registry leftover](#left-registry), [Folder leftover](#left-folder), [Shortcut leftover](#left-shortcut)

[The code that makes the changes](#code)

## Buttons

<a name="btn-leftovers"></a>
### Find all leftovers

Finds entries for programs that are gone: dead uninstall entries, broken shortcuts and program folders with no program in them.

- **Does not:** Does not remove anything by itself. It can miss things, and a folder with files in it is never ticked for you.
- **Undo:** Files: Recycle Bin. Registry: double-click the saved .reg file.

[See the code that applies and undoes this](#code)

## Leftovers after uninstalling

<a name="left-registry"></a>
### Registry leftover

A registry key left behind by a removed program.

- **Does not:** Removed only if ticked. It is exported to a .reg file first, and left alone if that export fails.
- **Undo:** Double-click the saved .reg file.

[See the code that applies and undoes this](#code)

<a name="left-folder"></a>
### Folder leftover

A folder left behind by a removed program.

- **Does not:** Removed only if ticked. Look inside first if it has files.
- **Undo:** Restore it from the Recycle Bin.

[See the code that applies and undoes this](#code)

<a name="left-shortcut"></a>
### Shortcut leftover

A shortcut pointing to something that no longer exists.

- **Does not:** Does not touch any program.
- **Undo:** Restore it from the Recycle Bin.

[See the code that applies and undoes this](#code)

<a name="code"></a>
## The code that makes the changes

Copied from the source of version 1.3.0. Open a block to read it, or follow the link to the file on GitHub.

<details>
<summary><code>AppsPage.DoUninstall</code> in Feature_Apps.cs, lines 352-370</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Apps.cs#L352-L370)

```csharp
void DoUninstall()
{
    AppRow a = Sel();
    if (a == null) return;
    if (string.IsNullOrEmpty(a.Uninstall)) { _msg.Text = a.Name + " has no uninstaller registered" + (a.Launcher != null ? " - uninstall games from " + a.Launcher + "." : "."); return; }
    MessageBoxResult r = Dlg.Show("Uninstall " + a.Name + "?\n\nThe app's own uninstaller will open.", Brand.Name, MessageBoxButton.YesNo, MessageBoxImage.Question);
    if (r != MessageBoxResult.Yes) return;
    if (!Safety.Ready()) return;
    try
    {
        ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c \"" + a.Uninstall + "\"");
        psi.UseShellExecute = false; psi.CreateNoWindow = true;
        Process.Start(psi);
        Log.Info("Uninstall launched: " + a.Name);
        _msg.Text = "Uninstaller started for " + a.Name + ". When it has finished, select the same entry and press Scan leftovers to find files and settings it left behind.";
        _loaded = false;
    }
    catch (Exception ex) { _msg.Text = "Could not start uninstaller: " + ex.Message; }
}
```

</details>

<details>
<summary><code>AppsPage.RemoveLeftovers</code> in Feature_Apps.cs, lines 334-350</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Apps.cs#L334-L350)

```csharp
void RemoveLeftovers()
{
    List<LeftoverItem> chosen = _leftRows.Where(kv => kv.Value.Visibility == Visibility.Visible && kv.Key.Selected).Select(kv => kv.Key).ToList();
    int sel = chosen.Count;
    if (sel == 0) { _msg.Text = "Nothing is ticked."; return; }
    if (Dlg.Show("Remove " + sel + " leftover item" + (sel == 1 ? "" : "s") + " of " + _leftApp.Name + "?\n\nRegistry keys are backed up first and files go to the Recycle Bin.", Brand.Name, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
    if (!Safety.Ready()) return;
    AppRow app = _leftApp; List<LeftoverItem> items = chosen;
    _msg.Text = "Removing...";
    UK.Bg(delegate { int ok, failed; string dir = Leftovers.Remove(app, items, out ok, out failed); return new object[] { ok, failed, dir }; }, delegate(object o)
    {
        object[] r = (object[])o;
        _msg.Text = "Removed " + r[0] + " item(s)" + ((int)r[1] > 0 ? ", " + r[1] + " could not be removed (see the log)" : "") + ". Backup and list: " + r[2];
        _leftHost.Children.Clear();
        _loaded = false;
    });
}
```

</details>
