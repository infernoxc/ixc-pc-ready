using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace InfernoXC
{
    /// <summary>Virtual memory (page file) with sizes that fit the installed RAM. The old setting is kept for undo.</summary>
    public static class PagefileKit
    {
        const string Key = @"SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management";
        public const string Managed = @"?:\pagefile.sys";

        public static void Recommend(double ramGb, out int min, out int max)
        {
            if (ramGb <= 17) { min = 8192; max = 16384; }
            else if (ramGb <= 34) { min = 4096; max = 16384; }
            else { min = 4096; max = 8192; }
        }

        /// <summary>Null when the sizes can be used, otherwise why not. Sizes are in MB.</summary>
        public static string Check(int min, int max, double freeGb, int currentMb)
        {
            if (min < 1024) return "The starting size must be at least 1024 MB. Smaller can stop crash dumps and some games.";
            if (max < min) return "The maximum cannot be smaller than the starting size.";
            if (max > 65536) return "More than 65536 MB gives nothing on a gaming PC.";
            double need = (max - currentMb) / 1024.0 + 10;
            if (freeGb < need) return "Not enough free space on the Windows drive: " + freeGb.ToString("0") + " GB free, " + need.ToString("0") + " GB needed.";
            return null;
        }

        public static string[] Read()
        {
            using (RegistryKey k = Registry.LocalMachine.OpenSubKey(Key))
                return (k == null ? null : k.GetValue("PagingFiles") as string[]) ?? new string[0];
        }

        public static string Describe(string[] v)
        {
            if (v.Length == 0 || v.All(x => x.Trim().Length == 0)) return "No page file";
            if (v.Any(x => x.StartsWith("?:"))) return "Managed by Windows";
            return string.Join(", ", v.Where(x => x.Trim().Length > 0).Select(x =>
            {
                string[] p = x.Split(' ');
                if (p.Length < 3) return x;
                return p[0].Substring(p[0].IndexOf('\\') >= 4 ? p[0].IndexOf('\\') - 2 : 0, 2) + (p[1] == "0" ? " size chosen by Windows" : " " + p[1] + " to " + p[2] + " MB");
            }).ToArray());
        }

        static void Write(string[] v)
        {
            using (RegistryKey k = Registry.LocalMachine.OpenSubKey(Key, true)) k.SetValue("PagingFiles", v, RegistryValueKind.MultiString);
            if (!Read().SequenceEqual(v)) throw new InvalidOperationException("Windows did not keep the setting.");
        }

        public static string Apply(string[] v)
        {
            try
            {
                if (Settings.Get("pagefile_backup", "") == "") Settings.Set("pagefile_backup", string.Join("|", Read()));
                Write(v);
                TuneKit.Record("Virtual memory: " + Describe(v));
                return null;
            }
            catch (Exception ex) { Log.Err("pagefile", ex); return ex.Message; }
        }

        public static string Undo()
        {
            try
            {
                string b = Settings.Get("pagefile_backup", "");
                if (b == "") return "Nothing to undo: this app has not changed it.";
                Write(b.Split('|'));
                Settings.Set("pagefile_backup", "");
                TuneKit.Record("Virtual memory put back");
                return null;
            }
            catch (Exception ex) { Log.Err("pagefile undo", ex); return ex.Message; }
        }

        public static string SystemDrive { get { return Path.GetPathRoot(Environment.SystemDirectory); } }

        public static Expander Panel(double ramGb)
        {
            StackPanel sp = new StackPanel();
            int rmin, rmax;
            Recommend(ramGb, out rmin, out rmax);
            TextBlock now = UK.T("Now: " + Describe(Read()), "H2");
            TextBlock note = UK.T("Recommended for " + ramGb.ToString("0") + " GB RAM: " + rmin + " to " + rmax + " MB. This prevents out-of-memory crashes; it does not add FPS. A restart applies it.", "Muted");
            note.Margin = new Thickness(0, 4, 0, 10);
            sp.Children.Add(now); sp.Children.Add(note);

            WrapPanel inputs = new WrapPanel();
            TextBox min = new TextBox { Style = UK.S("Box"), Width = 110, Height = 34, Text = rmin.ToString(), Margin = new Thickness(0, 0, 8, 8) };
            TextBox max = new TextBox { Style = UK.S("Box"), Width = 110, Height = 34, Text = rmax.ToString(), Margin = new Thickness(0, 0, 8, 8) };
            TextBlock a = UK.T("Start (MB)  ", "Body"), b = UK.T("  Maximum (MB)  ", "Body");
            a.VerticalAlignment = b.VerticalAlignment = VerticalAlignment.Center;
            inputs.Children.Add(a); inputs.Children.Add(min); inputs.Children.Add(b); inputs.Children.Add(max);
            sp.Children.Add(inputs);

            TextBlock msg = UK.T("", "Body");
            Action<string, string> done = delegate(string err, string good)
            {
                msg.Text = err ?? good;
                now.Text = "Now: " + Describe(Read()) + (err == null ? "   (restart to apply)" : "");
            };
            WrapPanel btns = new WrapPanel();
            btns.Children.Add(UK.Btn("Apply these sizes", true, delegate
            {
                int lo, hi;
                if (!int.TryParse(min.Text.Trim(), out lo) || !int.TryParse(max.Text.Trim(), out hi)) { msg.Text = "Type whole numbers in MB."; return; }
                string drive = SystemDrive;
                string file = Path.Combine(drive, "pagefile.sys");
                int cur = 0;
                try { cur = (int)(new FileInfo(file).Length / 1048576); } catch { }
                string bad = Check(lo, hi, new DriveInfo(drive).AvailableFreeSpace / 1073741824.0, cur);
                if (bad != null) { msg.Text = bad; return; }
                if (!Safety.Ready()) return;
                done(Apply(new string[] { file + " " + lo + " " + hi }), "Saved. Restart the PC to apply it.");
            }));
            btns.Children.Add(UK.Btn("Use recommended", false, delegate { min.Text = rmin.ToString(); max.Text = rmax.ToString(); }));
            btns.Children.Add(UK.Btn("Let Windows manage", false, delegate { if (Safety.Ready()) done(Apply(new string[] { Managed }), "Windows will manage it after a restart."); }));
            btns.Children.Add(UK.Btn("Reset", false, delegate { done(Undo(), "Put back. Restart to apply."); }));
            sp.Children.Add(btns);
            msg.Margin = new Thickness(0, 8, 0, 0);
            sp.Children.Add(msg);
            return UK.Section("Virtual memory", "Page file size that suits your RAM", sp, false, null);
        }
    }
}
