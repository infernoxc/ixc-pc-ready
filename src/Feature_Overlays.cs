using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Microsoft.Win32;

namespace InfernoXC
{
    public class OverlaySource
    {
        public string Name, What;
        public List<string> Files = new List<string>();
    }

    public class VkLayer
    {
        public RegistryHive Hive;
        public string Key, Json;
        public bool Enabled, Overlay;
    }

    /// <summary>
    /// Stops other programs' overlay DLLs from loading into games. Nothing is deleted or edited: a "may not run" rule
    /// is added to the file and removed again to undo. RTSS and OBS are never touched, and no game process is opened.
    /// </summary>
    public static class OverlayKit
    {
        static readonly SecurityIdentifier Interactive = new SecurityIdentifier("S-1-5-4");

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

        static void Find(string dir, string[] names, int depth, List<string> into)
        {
            try
            {
                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
                foreach (string f in Directory.GetFiles(dir, "*.dll"))
                    if (names.Any(n => string.Equals(n, Path.GetFileName(f), StringComparison.OrdinalIgnoreCase))) into.Add(f);
                if (depth <= 0) return;
                foreach (string d in Directory.GetDirectories(dir))
                {
                    // games keep their own copies: never touch anything inside a game folder
                    string n = Path.GetFileName(d).ToLowerInvariant();
                    if (n == "steamapps" || n == "games" || (File.GetAttributes(d) & FileAttributes.ReparsePoint) != 0) continue;
                    Find(d, names, depth - 1, into);
                }
            }
            catch { }
        }

        static string Reg(RegistryKey root, string key, string value)
        {
            try { using (RegistryKey k = root.OpenSubKey(key)) return k == null ? null : k.GetValue(value) as string; }
            catch { return null; }
        }

        public static List<OverlaySource> Scan()
        {
            string local = Environment.GetEnvironmentVariable("LOCALAPPDATA") ?? "";
            string roam = Environment.GetEnvironmentVariable("APPDATA") ?? "";
            string pf = Environment.GetEnvironmentVariable("ProgramW6432") ?? @"C:\Program Files";
            string pf86 = Environment.GetEnvironmentVariable("ProgramFiles(x86)") ?? @"C:\Program Files (x86)";
            List<OverlaySource> res = new List<OverlaySource>();

            string steam = (Reg(Registry.CurrentUser, @"Software\Valve\Steam", "SteamPath") ?? Reg(Registry.LocalMachine, @"SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath") ?? "").Replace('/', '\\');
            Add(res, "Steam overlay", "Steam's in-game menu and chat. Blocking it also stops in-game purchases that open through Steam.",
                new[] { steam }, new[] { "GameOverlayRenderer.dll", "GameOverlayRenderer64.dll", "SteamOverlayVulkanLayer.dll", "SteamOverlayVulkanLayer64.dll" }, 0);
            Add(res, "Discord overlay", "Discord's in-game voice bubbles and notifications. Voice chat itself keeps working.",
                new[] { Path.Combine(local, "Discord"), Path.Combine(roam, "discord") }, new[] { "DiscordHook.dll", "DiscordHook64.dll" }, 6);
            Add(res, "EA app overlay", "The EA in-game menu.", new[] { Path.Combine(pf, "Electronic Arts"), Path.Combine(pf86, "Origin") }, new[] { "IGO32.dll", "IGO64.dll" }, 3);
            Add(res, "Epic overlay", "The Epic Games in-game menu.", new[] { Path.Combine(pf86, @"Epic Games\Launcher"), Path.Combine(pf86, @"Epic Games\Epic Online Services") }, new[] { "EOSOVH-Win32-Shipping.dll", "EOSOVH-Win64-Shipping.dll" }, 7);
            Add(res, "Ubisoft overlay", "The Ubisoft Connect in-game menu.", new[] { Path.Combine(pf86, @"Ubisoft\Ubisoft Game Launcher") }, new[] { "overlay.dll", "overlay64.dll" }, 1);
            return res;
        }

        static void Add(List<OverlaySource> res, string name, string what, string[] dirs, string[] names, int depth)
        {
            OverlaySource s = new OverlaySource { Name = name, What = what };
            foreach (string d in dirs) Find(d, names, depth, s.Files);
            if (s.Files.Count > 0) res.Add(s);
        }

        // ------------------------------------------------------------- Vulkan layers

        static readonly string[] VkKeys = new string[] { @"SOFTWARE\Khronos\Vulkan\ImplicitLayers", @"SOFTWARE\WOW6432Node\Khronos\Vulkan\ImplicitLayers" };

        /// <summary>Only known overlay layers can be switched. Driver layers, RTSS and OBS stay as they are.</summary>
        public static bool IsOverlayLayer(string json)
        {
            string n = Path.GetFileName(json ?? "").ToLowerInvariant();
            if (n.Contains("obs") || n.Contains("rtss")) return false;
            return new[] { "steamoverlay", "steamfossilize", "eosoverlay", "discord", "galaxy", "overwolf", "ow-", "medal", "ubisoft", "rockstar" }.Any(x => n.Contains(x));
        }

        public static List<VkLayer> Layers()
        {
            List<VkLayer> res = new List<VkLayer>();
            foreach (RegistryHive h in new[] { RegistryHive.LocalMachine, RegistryHive.CurrentUser })
                foreach (string key in VkKeys)
                {
                    try
                    {
                        using (RegistryKey k = RegistryKey.OpenBaseKey(h, RegistryView.Registry64).OpenSubKey(key))
                        {
                            if (k == null) continue;
                            foreach (string name in k.GetValueNames())
                            {
                                object v = k.GetValue(name);
                                if (!(v is int)) continue;
                                res.Add(new VkLayer { Hive = h, Key = key, Json = name, Enabled = (int)v == 0, Overlay = IsOverlayLayer(name) });
                            }
                        }
                    }
                    catch (Exception ex) { Log.Err("vk layers", ex); }
                }
            return res;
        }

        /// <summary>OBS capture and the RTSS frame limiter: never blocked here, but may be switched back on.</summary>
        public static bool IsKeepTool(string json)
        {
            string n = Path.GetFileName(json ?? "").ToLowerInvariant();
            return n.StartsWith("obs-") || n.StartsWith("rtss");
        }

        public static bool CanSet(VkLayer l, bool enabled) { return l.Overlay || (enabled && IsKeepTool(l.Json)); }

        public static string LayerNote(VkLayer l)
        {
            if (l.Overlay) return l.Enabled ? "Loads into Vulkan games" : "Blocked";
            if (IsKeepTool(l.Json)) return l.Enabled ? "Capture or frame limiter: locked on, so it cannot be blocked by mistake" : "Switched off in Windows. Turn this switch off to allow it again";
            return "Driver or tool layer, left alone";
        }

        static string Key0(VkLayer l) { return ("vk0|" + l.Hive + "|" + l.Key + "|" + l.Json).Replace("=", "-").Trim(); }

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
    }

    public class OverlaysPage : PageBase
    {
        readonly TextBlock _msg;
        readonly StackPanel _host;
        List<OverlaySource> _src = new List<OverlaySource>();
        List<VkLayer> _vk = new List<VkLayer>();
        bool _busy;

        public OverlaysPage() : base("Game Overlays", "Overlays load code into your game. Block the ones you do not use. RTSS (your frame limiter) and OBS capture are never touched.")
        {
            StackPanel top = new StackPanel();
            _msg = UK.T("Looking for overlays...", "Body");
            _msg.Margin = new Thickness(0, 0, 0, 10);
            top.Children.Add(_msg);
            WrapPanel b = new WrapPanel();
            b.Children.Add(UK.Btn("Block all overlays", true, delegate { All(true); }));
            b.Children.Add(Help.AfterButton("btn.blockall"));
            b.Children.Add(UK.Btn("Allow all again (undo)", false, delegate { All(false); }));
            b.Children.Add(UK.Btn("Rescan", false, delegate { Load(); }));
            top.Children.Add(b);
            Body.Children.Add(UK.Card(top));
            _host = new StackPanel();
            Body.Children.Add(_host);
        }

        public override void Shown() { Load(); }

        void Load()
        {
            if (_busy) return;
            _busy = true;
            UK.Bg(delegate { return new object[] { OverlayKit.Scan(), OverlayKit.Layers() }; }, delegate(object o)
            {
                _busy = false;
                object[] r = o as object[];
                if (r == null) { _msg.Text = "The scan could not finish. See the log."; return; }
                _src = (List<OverlaySource>)r[0]; _vk = (List<VkLayer>)r[1];
                Build();
            });
        }

        void Build()
        {
            _host.Children.Clear();
            int blocked = 0;
            foreach (OverlaySource s in _src)
            {
                OverlaySource src = s;
                bool all = s.Files.All(f => OverlayKit.IsBlocked(f));
                if (all) blocked++;
                ToggleButton sw = UK.Sw(all);
                sw.Click += delegate { if (sw.IsChecked != true || Safety.Ready()) Block(src, sw.IsChecked == true); Build(); };
                _host.Children.Add(UK.Card(Help.Mark(UK.Row(s.Name + (all ? "   (blocked)" : "   (allowed)"), s.What + " " + s.Files.Count + " file(s) found.", null, sw, true), "over." + s.Name)));
                Safety.WithReset((Border)((Border)_host.Children[_host.Children.Count - 1]).Child, "Allow this overlay again", delegate { Block(src, false); Build(); });
            }
            StackPanel layers = new StackPanel();
            foreach (VkLayer l in _vk)
            {
                VkLayer layer = l;
                ToggleButton sw = UK.Sw(!l.Enabled);
                bool restore = !l.Overlay && !l.Enabled && OverlayKit.IsKeepTool(l.Json);
                sw.IsEnabled = l.Overlay || restore;
                sw.Click += delegate { if (sw.IsChecked == true && !Safety.Ready()) { Build(); return; } string e = OverlayKit.SetLayer(layer, sw.IsChecked != true); if (e != null) _msg.Text = e; Build(); };
                layers.Children.Add(Safety.WithReset(Help.Mark(UK.Row(Path.GetFileName(l.Json), OverlayKit.LayerNote(l), null, sw, false), "sec.Vulkan layers"), "Back to how it was before this app", delegate { if (!OverlayKit.ResetLayer(layer)) _msg.Text = "Nothing to reset for that layer."; Build(); }));
            }
            if (_vk.Count > 0) Safety.SectionReset(layers, "Reset this section", delegate { foreach (VkLayer x in _vk) OverlayKit.ResetLayer(x); Build(); });
            if (_vk.Count > 0) _host.Children.Add(UK.Section("Vulkan layers", "Switch on = blocked", layers, false, null));
            _msg.Text = _src.Count == 0 ? "No overlay files were found on this PC."
                : blocked + " of " + _src.Count + " overlays blocked. Switch on = blocked. Close the launcher and the game first; an update of that launcher can undo a block.";
        }

        void Block(OverlaySource s, bool block)
        {
            List<string> bad = s.Files.Select(f => OverlayKit.SetBlocked(f, block)).Where(e => e != null).ToList();
            TuneKit.Record((block ? "Blocked " : "Allowed ") + s.Name + (bad.Count > 0 ? " (" + bad.Count + " file(s) failed)" : ""));
        }

        void All(bool block)
        {
            if (block && Dlg.Show("Block every overlay listed here?\n\nSteam, Discord, EA, Epic and Ubisoft in-game menus will not appear, including purchases made through them. RTSS and OBS stay on. Allow all again puts everything back.", Brand.Name, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            if (block && !Safety.Ready()) return;
            foreach (OverlaySource s in _src) Block(s, block);
            foreach (VkLayer l in _vk.Where(x => x.Overlay)) OverlayKit.SetLayer(l, !block);
            Build();
        }
    }
}
