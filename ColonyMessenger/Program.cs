using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace ColonyMessenger
{
    /// <summary>The app's settings: a few lines of text in %AppData%\ColonyMessenger\settings.txt.</summary>
    internal sealed class Options
    {
        public bool ShowAlerts = true, ShowLetters = true, ShowNotices = true, Notify = true, Danger = true, Alerts = true, Folded, Letters = true, Replies = true, Talk = false, Notices = false, Quiet = true, TopMost, ToldTray;
        public string InfoFile = "";
        private Rectangle place;
        public static string Path_ = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"ColonyMessenger\settings.txt");

        /// <summary>Not to be listed in the window. The rows are kept: switching a kind on again brings them back.</summary>
        public bool Hides(Msg m) => m.Kind == "alert" && !ShowAlerts || m.Kind == "letter" && !ShowLetters || m.Kind == "message" && !ShowNotices;

        public bool Wants(Msg m, bool reply)
        {
            if (!Notify)
                return false;
            switch (m.Kind)
            {
                case "talk": return reply ? Replies || Talk : Talk;
                case "alert": return m.Level != "neutral" && Alerts; // the everyday ones only show in the window
                case "message": return m.Level == "danger" ? Danger : Notices;
                default: return m.Level == "danger" || m.Level == "bad" ? Danger : Letters;
            }
        }

        public static Options Load()
        {
            var o = new Options();
            try
            {
                foreach (string line in File.ReadAllLines(Path_))
                {
                    int i = line.IndexOf('=');
                    if (i <= 0)
                        continue;
                    string v = line.Substring(i + 1);
                    switch (line.Substring(0, i))
                    {
                        case "danger": o.Danger = v == "1"; break;
                        case "showalerts": o.ShowAlerts = v == "1"; break;
                        case "showletters": o.ShowLetters = v == "1"; break;
                        case "shownotices": o.ShowNotices = v == "1"; break;
                        case "notify": o.Notify = v == "1"; break;
                        case "alerts": o.Alerts = v == "1"; break;
                        case "folded": o.Folded = v == "1"; break;
                        case "letters": o.Letters = v == "1"; break;
                        case "replies": o.Replies = v == "1"; break;
                        case "talk": o.Talk = v == "1"; break;
                        case "notices": o.Notices = v == "1"; break;
                        case "quiet": o.Quiet = v == "1"; break;
                        case "topmost": o.TopMost = v == "1"; break;
                        case "toldtray": o.ToldTray = v == "1"; break;
                        case "file": o.InfoFile = v; break;
                        case "place":
                            string[] p = v.Split(',');
                            o.place = new Rectangle(int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2]), int.Parse(p[3]));
                            break;
                    }
                }
            }
            catch (Exception)
            {
                // no settings yet, or not readable: the defaults
            }
            return o;
        }

        public void Place(Form f)
        {
            if (place.Width < 100 || !Screen.FromRectangle(place).WorkingArea.IntersectsWith(place))
                return;
            f.StartPosition = FormStartPosition.Manual;
            f.Bounds = place;
        }

        public void Save(Form f)
        {
            if (f.WindowState == FormWindowState.Normal)
                place = f.Bounds;
            string B(bool b) => b ? "1" : "0";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path_));
                File.WriteAllLines(Path_, new[]
                {
                    "danger=" + B(Danger), "showalerts=" + B(ShowAlerts), "showletters=" + B(ShowLetters), "shownotices=" + B(ShowNotices), "notify=" + B(Notify), "alerts=" + B(Alerts), "folded=" + B(Folded), "letters=" + B(Letters), "replies=" + B(Replies), "talk=" + B(Talk), "notices=" + B(Notices), "quiet=" + B(Quiet),
                    "topmost=" + B(TopMost), "toldtray=" + B(ToldTray), "file=" + InfoFile, "place=" + place.X + "," + place.Y + "," + place.Width + "," + place.Height,
                });
            }
            catch (Exception)
            {
            }
        }

        private const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";

        public static bool AutoStart
        {
            get
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Run))
                    return k?.GetValue("ColonyMessenger") != null;
            }
            set
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Run))
                {
                    if (value)
                        k.SetValue("ColonyMessenger", "\"" + Application.ExecutablePath + "\" --tray");
                    else
                        k.DeleteValue("ColonyMessenger", false);
                }
            }
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            string test = null, info = null;
            bool hidden = false;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--tray")
                    hidden = true;
                else if (args[i] == "--test" && i + 1 < args.Length)
                    test = args[++i];
                else if (args[i] == "--info" && i + 1 < args.Length)
                    info = args[++i];
                else if (args[i] == "--lang" && i + 1 < args.Length)
                    T.Use(args[++i]);
            }
            // one at a time: a second start shows the first one's window
            using (var one = new Mutex(true, @"Local\ColonyMessenger" + (test == null ? "" : ".test"), out bool first))
            using (var show = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\ColonyMessenger.show" + (test == null ? "" : ".test")))
            {
                if (!first)
                {
                    show.Set();
                    return;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Look.Init();
                if (test != null)
                    Options.Path_ = Path.Combine(test, "app_settings.txt");
                Options o = Options.Load();
                var form = new MainForm(o);
                if (info != null)
                    form.Client.InfoFile = Path.GetFullPath(info); // this time only
                if (test != null)
                    Test.Prepare(form, o, test);
                form.Begin();
                new Thread(() =>
                {
                    while (show.WaitOne())
                        form.BeginInvoke((Action)form.ShowUp);
                }) { IsBackground = true }.Start();
                if (!hidden)
                    form.Show();
                Application.Run();
                GC.KeepAlive(one);
            }
        }
    }

    /// <summary>
    /// --test FOLDER: the app against a running game (tools/run_selftest.ps1 -App). It logs what it gets, sends a
    /// message, takes pictures of its own window, writes app_done.txt and ends. Its settings stay in that folder.
    /// </summary>
    internal static class Test
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool PrintWindow(IntPtr h, IntPtr dc, int flags);

        public static void Prepare(MainForm f, Options o, string folder)
        {
            string log = Path.Combine(folder, "app.log");
            void Write(string s) => File.AppendAllText(log, DateTime.Now.ToString("HH:mm:ss.fff ") + s.Replace("\n", " / ") + "\r\n");
            void Shot(string name)
            {
                using (var b = new Bitmap(f.Width, f.Height))
                {
                    using (Graphics g = Graphics.FromImage(b))
                    {
                        IntPtr dc = g.GetHdc();
                        PrintWindow(f.Handle, dc, 2); // as it is on the screen (this window only, whatever is over it)
                        g.ReleaseHdc(dc);
                    }
                    b.Save(Path.Combine(folder, name + ".png"));
                }
                Write("picture " + name);
            }
            f.TestLog = Write;
            o.Quiet = false; // the game may be in front
            o.Talk = true;
            Write("started");
            int s2 = 0;
            double Used()
            {
                using (var p = System.Diagnostics.Process.GetCurrentProcess())
                    return p.TotalProcessorTime.TotalMilliseconds;
            }
            double usedThen = 0;
            var t = new System.Windows.Forms.Timer { Interval = 1000 };
            t.Tick += (s, e) =>
            {
                if (f.Client.Link != Link.Connected)
                {
                    if (s2 == 0 && f.IsHandleCreated && !File.Exists(Path.Combine(folder, "app_0_waiting.png")))
                        Shot("app_0_waiting");
                    if (s2 > 0)
                        Write("connection lost");
                    return;
                }
                s2++;
                if (s2 == 4)
                    Shot("app_1_history");
                if (s2 == 5)
                    f.SendText(T.S("all") == "All" ? "Is everyone all right?" : f.Client.InfoFile.Contains("demo") ? "다들 괜찮아?" : "Hello from the desktop app! 데스크톱 앱에서 보냅니다.");
                if (s2 == 8)
                    Shot("app_2_sent");
                if (s2 == 10)
                    f.TestAlert();
                if (s2 == 28)
                {
                    Shot("app_3_live");
                    f.Feed.View = View.Game;
                }
                if (s2 == 29)
                {
                    Shot("app_4_game_only");
                    f.TestPerson();
                }
                if (s2 == 30)
                {
                    Shot("app_5_person");
                    f.TestSearch("raid");
                }
                if (s2 == 31)
                    Shot("app_6_search");
                if (s2 == 32)
                {
                    f.TestSearch("");
                    f.TestSwitches();
                    f.TestMenu(Path.Combine(folder, "app_7_menu.png"));
                    f.Hide();
                    GC.Collect();
                    Write("hidden in the tray");
                    usedThen = Used();
                }
                if (s2 == 42)
                {
                    using (var p = System.Diagnostics.Process.GetCurrentProcess())
                        Write("memory: private " + p.PrivateMemorySize64 / 1048576 + " MB, working set " + p.WorkingSet64 / 1048576 + " MB; threads " + p.Threads.Count
                              + "; processor time in the last 10 s, hidden: " + (Used() - usedThen).ToString("0") + " ms; notifications " + f.Notified);
                    File.WriteAllText(Path.Combine(folder, "app_done.txt"), "done");
                    f.Quit();
                }
            };
            t.Start();
        }
    }
}
