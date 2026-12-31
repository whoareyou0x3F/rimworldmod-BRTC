using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ColonyMessenger
{
    /// <summary>A flat button drawn by a function: text, an icon glyph, or a portrait.</summary>
    internal sealed class Flat : Control
    {
        private readonly Action<Graphics, Rectangle, bool> paint;
        private bool over;

        public Flat(Action<Graphics, Rectangle, bool> paint)
        {
            this.paint = paint;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { over = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            paint(e.Graphics, ClientRectangle, over && Enabled);
        }

        public static Action<Graphics, Rectangle, bool> Glyph(Func<string> glyph, Func<Color> color) => (g, r, over) =>
        {
            if (over)
                Look.Fill(g, r, Look.S(6), Look.Field);
            TextRenderer.DrawText(g, glyph(), Look.Icons, r, color(), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        };
    }

    internal sealed class PawnInfo
    {
        public string Id, Name;
        public Color Color;
    }

    internal sealed class MainForm : Form
    {
        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] private static extern int GetWindowThreadProcessId(IntPtr h, out int pid);
        [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int value, int size);

        private readonly Options o;
        private readonly Client client = new Client();
        private readonly Avatars avatars;
        private readonly Feed feed;
        private readonly TextBox input;
        private readonly Panel inputBox, bottom, top, searchBox;
        private readonly TextBox search;
        private readonly Label searchHint;
        private readonly Flat person;
        private readonly AlertBar alerts;
        private string personName = "";
        private Color personColor;
        private readonly Flat pause, gear, who, mode, send;
        private readonly Flat[] tabs;
        private readonly Label status, hint;
        private readonly ToolTip tip = new ToolTip();
        private readonly NotifyIcon tray;
        private readonly Timer timer = new Timer { Interval = 3000 }, bundle = new Timer { Interval = 900 };
        private readonly Icon plain, dotted;

        private PawnInfo to;
        private bool makeSay, canMakeSay, playing, paused, asleep, canTalk, reallyClose;
        private string colony = "", date = "", version = "";
        private int unread, waitingSince;
        private string waitingFor = "", waitingName = "";
        private readonly List<Msg> toNotify = new List<Msg>();

        // for the test run
        public Action<string> TestLog;
        public int Notified;
        public Client Client => client;
        public Feed Feed => feed;

        private static int S(float v) => Look.S(v);

        public MainForm(Options options)
        {
            o = options;
            Text = "Colony Messenger";
            Font = Look.Body;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Look.Back;
            ForeColor = Look.Light;
            MinimumSize = new Size(S(320), S(360));
            Size = new Size(S(420), S(640));
            StartPosition = FormStartPosition.WindowsDefaultLocation;
            plain = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            dotted = WithDot(plain);
            Icon = plain;
            KeyPreview = true;
            if (o.InfoFile.Length > 0)
                client.InfoFile = o.InfoFile;
            avatars = new Avatars(client, this);
            feed = new Feed(avatars) { Dock = DockStyle.Fill, Notice = T.S("searching"), Hides = o.Hides };
            feed.PawnClicked += m => Talk(new PawnInfo { Id = m.Pawn, Name = m.Name, Color = m.Color });
            feed.GameClicked += m => ShowInGame("event=" + m.Id);
            alerts = new AlertBar(o.Folded) { Dock = DockStyle.Top, Visible = false };
            alerts.Clicked += a => ShowInGame("alert=" + Uri.EscapeDataString(a.Id));
            alerts.FoldedChanged += v =>
            {
                o.Folded = v;
                o.Save(this);
            };

            // ---- top: colony and date, tabs, pause, settings
            top = new Panel { Dock = DockStyle.Top, Height = S(78), BackColor = Look.Panel };
            top.Paint += PaintTop;
            gear = new Flat(Flat.Glyph(() => "\uE713", () => Look.Light)) { Size = new Size(S(32), S(32)), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            gear.Click += (s, e) => ShowMenu(gear, new Point(gear.Width, gear.Height + S(4)), ToolStripDropDownDirection.BelowLeft);
            pause = new Flat(Flat.Glyph(() => paused ? "\uE768" : "\uE769", () => paused ? Look.Yellow : Look.Light)) { Size = gear.Size, Anchor = gear.Anchor, Visible = false };
            pause.Click += (s, e) => client.AskLater("POST", "/v1/pause?on=" + (paused ? 0 : 1), "", a => Later(AskState));
            tabs = new Flat[3];
            string[] names = { "all", "talk", "game" };
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                tabs[i] = new Flat((g, r, over) =>
                {
                    bool on = (int)feed.View == n && feed.Person.Length == 0;
                    Look.Fill(g, r, S(13), on ? Look.Yellow : over ? Color.FromArgb(58, 61, 71) : Look.Field);
                    TextRenderer.DrawText(g, T.S(names[n]), Look.Name, r, on ? Look.Dark : Look.Light, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }) { Size = new Size(Math.Max(S(52), TextRenderer.MeasureText(T.S(names[i]), Look.Name).Width + S(18)), S(26)), Top = S(44) };
                tabs[i].Left = i == 0 ? S(12) : tabs[i - 1].Right + S(6);
                tabs[i].Click += (s, e) =>
                {
                    Filter(null);
                    feed.View = (View)n;
                    ShowAlerts();
                };
                top.Controls.Add(tabs[i]);
            }
            person = new Flat((g, r, over) =>
            {
                bool on = feed.Person.Length > 0;
                Look.Fill(g, r, S(13), on ? Look.Yellow : over ? Color.FromArgb(58, 61, 71) : Look.Field);
                TextRenderer.DrawText(g, on ? personName : T.S("person"), Look.Name, r, on ? Look.Dark : Look.Light, Look.Line | TextFormatFlags.HorizontalCenter);
            }) { Top = S(44), Height = S(26) };
            person.Click += (s, e) => PickPerson();
            searchBox = new Panel { Top = S(44), Height = S(26), BackColor = Look.Panel };
            searchBox.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Look.Fill(e.Graphics, searchBox.ClientRectangle, S(8), Look.Field);
            };
            searchHint = new Label { AutoSize = false, BackColor = Look.Field, ForeColor = Look.Dim, Font = Look.Small, Text = T.S("search"), UseMnemonic = false, Cursor = Cursors.IBeam, TextAlign = ContentAlignment.MiddleLeft };
            search = new TextBox { BorderStyle = BorderStyle.None, BackColor = Look.Field, ForeColor = Look.Light, MaxLength = 80, Font = Look.Small };
            searchHint.Click += (s, e) => search.Focus();
            searchBox.Click += (s, e) => search.Focus();
            search.TextChanged += (s, e) =>
            {
                searchHint.Visible = search.Text.Length == 0;
                feed.Search = search.Text.Trim();
            };
            searchBox.Controls.Add(searchHint);
            searchBox.Controls.Add(search);
            top.Controls.Add(person);
            top.Controls.Add(searchBox);
            top.Controls.Add(pause);
            top.Controls.Add(gear);
            top.Resize += (s, e) =>
            {
                gear.Location = new Point(top.Width - gear.Width - S(8), S(8));
                pause.Location = new Point(gear.Left - pause.Width - S(2), S(8));
                ArrangeTop();
                top.Invalidate();
            };

            // ---- bottom: who, talk or make say, the text, send
            bottom = new Panel { Dock = DockStyle.Bottom, Height = S(52), BackColor = Look.Panel };
            who = new Flat((g, r, over) =>
            {
                Look.Fill(g, r, S(10), over ? Color.FromArgb(58, 61, 71) : Look.Field);
                if (to == null)
                {
                    TextRenderer.DrawText(g, T.S("who"), Look.Small, r, Look.Dim, Look.Line | TextFormatFlags.HorizontalCenter);
                    return;
                }
                avatars.Draw(g, new Rectangle(S(4), S(4), S(26), S(26)), to.Id, to.Name, to.Color);
                TextRenderer.DrawText(g, to.Name, Look.Name, new Rectangle(S(36), 0, r.Width - S(40), r.Height), to.Color, Look.Line);
            });
            who.Click += (s, e) => PickPawn();
            mode = new Flat((g, r, over) =>
            {
                Look.Fill(g, r, S(10), over ? Color.FromArgb(58, 61, 71) : Look.Field);
                TextRenderer.DrawText(g, T.S(makeSay ? "modesay" : "modetalk"), Look.Small, r, makeSay ? Look.Yellow : Look.Light, Look.Line | TextFormatFlags.HorizontalCenter);
            }) { Visible = false };
            mode.Click += (s, e) =>
            {
                makeSay = !makeSay;
                Arrange();
                Hint();
            };
            inputBox = new Panel { BackColor = Look.Panel };
            inputBox.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Look.Fill(e.Graphics, inputBox.ClientRectangle, S(10), Look.Field);
            };
            hint = new Label { AutoSize = false, BackColor = Look.Field, ForeColor = Look.Dim, UseMnemonic = false, AutoEllipsis = true, Cursor = Cursors.IBeam, TextAlign = ContentAlignment.MiddleLeft };
            hint.Click += (s, e) => input.Focus();
            input = new TextBox { BorderStyle = BorderStyle.None, BackColor = Look.Field, ForeColor = Look.Light, MaxLength = 500, Font = Look.Body };
            input.TextChanged += (s, e) =>
            {
                send.Invalidate();
                hint.Visible = input.Text.Length == 0;
            };
            input.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter)
                    return;
                e.SuppressKeyPress = true;
                Send();
            };
            inputBox.Controls.Add(hint);
            inputBox.Controls.Add(input);
            inputBox.Click += (s, e) => input.Focus();
            send = new Flat((g, r, over) =>
            {
                bool ready = to != null && canTalk && input.Text.Trim().Length > 0;
                using (var b = new SolidBrush(ready ? Look.Yellow : Look.Field))
                    g.FillEllipse(b, 0, 0, r.Width - 1, r.Height - 1);
                TextRenderer.DrawText(g, "\uE724", Look.Icons, r, ready ? Look.Dark : Look.Dim, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            });
            send.Click += (s, e) => Send();
            bottom.Controls.AddRange(new Control[] { who, mode, inputBox, send });
            bottom.Resize += (s, e) => Arrange();
            status = new Label { Dock = DockStyle.Bottom, AutoSize = false, Height = S(22), Font = Look.Small, ForeColor = Look.Dim, Padding = new Padding(S(12), 0, S(8), 0), TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, Visible = false, AutoEllipsis = true };

            Controls.Add(feed);
            Controls.Add(alerts); // docked after "top", so it sits right under it
            Controls.Add(status);
            Controls.Add(bottom);
            Controls.Add(top);
            tip.SetToolTip(gear, T.S("settings"));
            tip.SetToolTip(person, T.S("persontip"));
            tip.SetToolTip(who, T.S("whotip"));
            tip.SetToolTip(mode, T.S("modetip"));
            tip.SetToolTip(send, T.S("send"));

            tray = new NotifyIcon { Icon = plain, Text = "Colony Messenger", Visible = true };
            tray.MouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                    ShowUp();
                else if (e.Button == MouseButtons.Right)
                    ShowMenu(null, Cursor.Position, ToolStripDropDownDirection.AboveLeft);
            };
            tray.BalloonTipClicked += (s, e) => ShowUp();
            tray.BalloonTipShown += (s, e) => TestLog?.Invoke("Windows shows the notification");

            client.LinkChanged += l => Later(() => OnLink(l));
            client.Events += (fresh, list) => Later(() => OnEvents(fresh, list));
            timer.Tick += (s, e) =>
            {
                if (Visible && WindowState != FormWindowState.Minimized)
                    AskState(); // only while somebody can see it
            };
            bundle.Tick += (s, e) => Notify();
            Activated += (s, e) => ReadAll();
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    Close();
            };
            o.Place(this);
            TopMost = o.TopMost;
            Arrange();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int on = 1;
            DwmSetWindowAttribute(Handle, 20, ref on, 4); // dark title bar
        }

        /// <summary>Once, when the program starts: also when it starts hidden in the tray.</summary>
        public void Begin()
        {
            CreateHandle();
            CreateControl();
            timer.Start();
            client.Start();
        }

        private void Later(Action a)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                try
                {
                    BeginInvoke(a);
                }
                catch (InvalidOperationException)
                {
                }
            }
        }

        // ---------------------------------------------------------------- what is shown

        private void ArrangeTop()
        {
            int right = top.Width - S(10), x = tabs[2].Right + S(6);
            string name = feed.Person.Length > 0 ? personName : T.S("person");
            int w = Math.Min(S(100), TextRenderer.MeasureText(name, Look.Name).Width + S(18));
            person.Visible = x + w <= right;
            person.SetBounds(x, S(44), w, S(26));
            x += w + S(6);
            searchBox.Visible = right - x >= S(56);
            searchBox.SetBounds(x, S(44), Math.Max(S(56), right - x), S(26));
            search.SetBounds(S(9), (searchBox.Height - search.Height) / 2, searchBox.Width - S(16), search.Height);
            searchHint.SetBounds(S(11), S(3), searchBox.Width - S(16), searchBox.Height - S(6));
        }

        /// <summary>Only the conversations of this one; null: everybody.</summary>
        private void Filter(Msg m)
        {
            personName = m == null ? "" : m.Me ? T.S("me") : m.Name;
            feed.Person = m == null ? "" : m.Pawn;
            if (m != null && !m.Me)
                Talk(new PawnInfo { Id = m.Pawn, Name = m.Name, Color = m.Color }, false);
            ArrangeTop();
            ShowAlerts();
            person.Invalidate();
            foreach (Flat f in tabs)
                f.Invalidate();
        }

        private void PickPerson()
        {
            var menu = new ContextMenuStrip { Renderer = new DarkMenu(), Font = Look.Body, MaximumSize = new Size(S(320), S(520)) };
            menu.Items.Add(new ToolStripMenuItem(T.S("all"), null, (s, e) => Filter(null)) { Checked = feed.Person.Length == 0 });
            foreach (Msg m in feed.Speakers())
            {
                Msg q = m;
                menu.Items.Add(new ToolStripMenuItem((m.Me ? T.S("me") : m.Name).Replace("&", "&&"), null, (s, e) => Filter(q)) { Checked = feed.Person == m.Pawn });
            }
            menu.Closed += (s, e) => BeginInvoke((Action)menu.Dispose);
            menu.Show(person, new Point(0, person.Height + S(4)), ToolStripDropDownDirection.BelowRight);
        }

        // for the test run
        public void TestAlert()
        {
            TestLog?.Invoke("alerts: " + alerts.Labels);
            alerts.ClickFirst();
        }

        public void TestPerson() => Filter(feed.LastTalk());

        /// <summary>A picture of the settings menu, after a click on one switch: it must stay open.</summary>
        public void TestMenu(string file)
        {
            ShowMenu(gear, new Point(gear.Width, gear.Height + S(4)), ToolStripDropDownDirection.BelowLeft);
            foreach (string key in new[] { "n_on", "n_danger", "n_on" })
            {
                foreach (ToolStripItem i in open.Items)
                {
                    if (i.Text == T.S(key))
                        i.PerformClick(); // "danger" does nothing while notifications are off
                }
            }
            open.Update();
            using (var b = new Bitmap(open.Width, open.Height))
            {
                open.DrawToBitmap(b, new Rectangle(Point.Empty, b.Size));
                b.Save(file);
            }
            TestLog?.Invoke("menu: " + (open.Visible && o.Notify && o.Danger ? "ok, stays open" : "FAIL") + "; notifications " + o.Notify + ", danger " + o.Danger);
            open.Close();
        }

        public void TestSwitches()
        {
            bool alertsWere = o.ShowAlerts, lettersWere = o.ShowLetters, noticesWere = o.ShowNotices, notifyWas = o.Notify;
            int all = feed.Rows;
            o.ShowAlerts = o.ShowLetters = o.ShowNotices = false;
            Switched();
            int talk = feed.Rows;
            bool list = alerts.Visible;
            o.ShowAlerts = alertsWere;
            o.ShowLetters = lettersWere;
            o.ShowNotices = noticesWere;
            Switched();
            o.Notify = false;
            bool wants = o.Wants(new Msg { Kind = "letter", Level = "danger" }, false);
            o.Notify = notifyWas;
            TestLog?.Invoke("switches: " + (talk < all && !list && feed.Rows == all && !wants ? "ok" : "FAIL") + " (" + all + " rows, all game kinds off " + talk + ", on again " + feed.Rows + ")");
        }

        private void Switched()
        {
            feed.Again();
            ShowAlerts();
        }

        public void TestSearch(string text)
        {
            Filter(null);
            search.Text = text;
        }

        private void ShowAlerts() => alerts.Visible = playing && o.ShowAlerts && alerts.Count > 0 && feed.View != View.Talk && feed.Person.Length == 0;

        /// <summary>Moves the game's camera to what an alert or a message is about, and brings the game to the front.</summary>
        private void ShowInGame(string what) => client.AskLater("POST", "/v1/jump?" + what, "", a => Later(() =>
        {
            TestLog?.Invoke("jump " + what + ": " + (a == null ? "no answer" : a.Code.ToString()));
            if (a == null || a.Code != 200 || TestLog != null)
                return;
            foreach (System.Diagnostics.Process p in System.Diagnostics.Process.GetProcesses())
            {
                using (p)
                {
                    if (p.ProcessName.StartsWith("RimWorld", StringComparison.OrdinalIgnoreCase) && p.MainWindowHandle != IntPtr.Zero)
                        SetForegroundWindow(p.MainWindowHandle);
                }
            }
        }));

        // ---------------------------------------------------------------- from the game

        private void OnLink(Link l)
        {
            TestLog?.Invoke("link: " + l);
            if (l != Link.Connected)
            {
                playing = false;
                canTalk = false;
                feed.Clear();
                avatars.Clear();
                to = null;
                Waiting(null, null);
                feed.Notice = T.S(l == Link.NotSetUp ? "notsetup" : l == Link.NoGame ? "nogame" : "searching");
                feed.Invalidate();
            }
            else
            {
                feed.Notice = T.S("empty");
            }
            AskState();
            Refresh2();
        }

        private void OnEvents(bool fresh, List<Dictionary<string, object>> list)
        {
            if (fresh)
            {
                feed.Clear();
                avatars.Clear();
                Filter(null);
                to = null;
                AskState();
            }
            var add = new List<Msg>();
            foreach (Dictionary<string, object> e in list)
            {
                Msg m = Msg.From(e);
                add.Add(m);
                TestLog?.Invoke("event: " + m.Kind + " " + (m.Old ? "(old) " : "") + (m.Talk ? m.Name + " -> " + m.To : m.Level + " " + m.Title) + ": " + m.Text);
                if (m.Old)
                    continue;
                if (m.Kind == "alert")
                    AskState(); // the list at the top has changed too
                bool reply = m.Talk && !m.Me && m.Pawn == waitingFor;
                if (reply)
                    Waiting(null, null);
                if (m.Talk && !m.Me)
                    avatars.Refresh(m.Pawn);
                if (!m.Me && o.Wants(m, reply))
                    toNotify.Add(m);
                if (!m.Me && m.Kind != "message" && !o.Hides(m) && !IsFront())
                    unread++;
            }
            feed.Add(add);
            if (to == null)
            {
                Msg last = feed.LastTalk();
                if (last != null)
                    Talk(new PawnInfo { Id = last.Pawn, Name = last.Name, Color = last.Color }, false);
                else
                    FirstPawn();
            }
            if (toNotify.Count > 0 && !bundle.Enabled)
                bundle.Start(); // several at once become one notification
            ShowUnread();
        }

        private void AskState() => client.AskLater("GET", "/v1/state", null, a => Later(() =>
        {
            Dictionary<string, object> s = a != null && a.Code == 200 ? Json.Object(a.Text) : new Dictionary<string, object>();
            playing = s.Bool("playing");
            paused = s.Bool("paused");
            asleep = s.Bool("asleep");
            canTalk = s.Bool("canTalk") && playing;
            canMakeSay = s.Bool("canMakeSay") && playing;
            colony = s.Str("colony");
            date = playing ? s.Str("date") + "  " + s.Str("hour") : "";
            version = s.Str("game");
            var now = new List<GameAlert>();
            if (playing && s.ContainsKey("alerts"))
            {
                foreach (object x in s.List("alerts"))
                {
                    var q = (Dictionary<string, object>)x;
                    now.Add(new GameAlert { Id = q.Str("id"), Label = q.Str("label"), Text = q.Str("text"), Color = Look.Hex(q.Str("color")) });
                }
            }
            alerts.Set(now);
            ShowAlerts();
            Refresh2();
        }));

        private void Refresh2()
        {
            pause.Visible = playing;
            tip.SetToolTip(pause, T.S(paused ? "resume" : "pause"));
            if (mode.Visible != canMakeSay)
            {
                mode.Visible = canMakeSay;
                makeSay &= canMakeSay;
                Arrange();
            }
            pause.Invalidate();
            send.Invalidate();
            who.Invalidate();
            top.Invalidate();
            Hint();
            StatusLine();
        }

        private bool error;

        private void StatusLine(string problem = null)
        {
            string text = "";
            Color color = Look.Dim;
            if (problem != null)
            {
                text = problem;
                color = Color.FromArgb(245, 130, 120);
                error = true;
            }
            else if (error)
                return; // stays until the next message is written
            else if (client.Link == Link.Connected && asleep)
            {
                text = T.S("asleep");
                color = Look.Yellow;
            }
            else if (waitingFor.Length > 0 && Environment.TickCount - waitingSince > 90000)
                Waiting(null, null);
            else if (waitingFor.Length > 0)
            {
                text = T.S(paused ? "waitpause" : "typing", waitingName);
                color = paused ? Look.Yellow : Look.Dim;
            }
            status.Text = text;
            status.ForeColor = color;
            status.Height = Math.Max(S(22), Look.Measure(text, Look.Small, Math.Max(S(100), ClientSize.Width - S(24)), out _).Height + S(6));
            status.Visible = text.Length > 0;
        }

        private void PaintTop(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool on = client.Link == Link.Connected;
            using (var b = new SolidBrush(!on ? Color.FromArgb(120, 122, 132) : asleep || paused ? Look.Yellow : Color.FromArgb(110, 215, 125)))
                g.FillEllipse(b, S(13), S(18), S(9), S(9));
            string title = !on ? "Colony Messenger" : playing ? (colony.Length > 0 ? colony : "RimWorld") : T.S("menu");
            string sub = on && playing ? date + (paused ? "  ·  " + T.S("paused") : "") : version.Length > 0 && on ? "RimWorld " + version : "";
            int w = (pause.Visible ? pause.Left : gear.Left) - S(34);
            TextRenderer.DrawText(g, title, Look.Name, new Rectangle(S(30), S(sub.Length > 0 ? 5 : 12), w, S(20)), Look.Light, Look.Line);
            if (sub.Length > 0)
                TextRenderer.DrawText(g, sub, Look.Small, new Rectangle(S(30), S(22), w, S(17)), Look.Dim, Look.Line);
        }

        // ---------------------------------------------------------------- talking

        private void Arrange()
        {
            int h = S(34), y = (bottom.Height - h) / 2, x = S(8);
            who.SetBounds(x, y, Math.Min(S(118), bottom.Width / 3), h);
            x = who.Right + S(6);
            if (mode.Visible || canMakeSay)
            {
                mode.SetBounds(x, y, TextRenderer.MeasureText(T.S(makeSay ? "modesay" : "modetalk"), Look.Small).Width + S(12), h);
                x = mode.Right + S(6);
            }
            send.SetBounds(bottom.Width - S(8) - h, y, h, h);
            inputBox.SetBounds(x, y, Math.Max(S(40), send.Left - S(6) - x), h);
            input.SetBounds(S(10), (h - input.Height) / 2, inputBox.Width - S(18), input.Height);
            hint.SetBounds(S(13), S(4), inputBox.Width - S(21), h - S(8)); // right of the caret, which stays visible
            inputBox.Invalidate();
            mode.Invalidate();
        }

        private void Hint() => hint.Text = to == null || !playing ? T.S("hintnone") : T.S(makeSay ? "hintsay" : "hint", to.Name);

        private void Talk(PawnInfo p, bool focus = true)
        {
            to = p;
            who.Invalidate();
            Hint();
            send.Invalidate();
            if (focus)
                input.Focus();
        }

        private void Pawns(Action<List<PawnInfo>> done) => client.AskLater("GET", "/v1/pawns", null, a => Later(() =>
        {
            var list = new List<PawnInfo>();
            if (a != null && a.Code == 200)
            {
                foreach (object x in Json.Object(a.Text).List("pawns"))
                {
                    var p = (Dictionary<string, object>)x;
                    list.Add(new PawnInfo { Id = p.Str("id"), Name = p.Str("name"), Color = Look.Hex(p.Str("color")) });
                }
            }
            done(list);
        }));

        private void FirstPawn() => Pawns(list =>
        {
            if (to == null && list.Count > 0)
                Talk(list[0], false);
        });

        private void PickPawn() => Pawns(list =>
        {
            var menu = new ContextMenuStrip { Renderer = new DarkMenu(), Font = Look.Body, MaximumSize = new Size(S(320), S(520)) };
            foreach (PawnInfo p in list)
            {
                PawnInfo q = p;
                menu.Items.Add(new ToolStripMenuItem(p.Name.Replace("&", "&&"), null, (s, e) => Talk(q)) { Checked = to != null && to.Id == p.Id });
            }
            if (list.Count == 0)
                menu.Items.Add(new ToolStripMenuItem(T.S("hintnone")) { Enabled = false });
            menu.Closed += (s, e) => BeginInvoke((Action)menu.Dispose);
            menu.Show(who, new Point(0, -S(4)), ToolStripDropDownDirection.AboveRight);
        });

        private void Waiting(string pawn, string name)
        {
            waitingFor = pawn ?? "";
            waitingName = name ?? "";
            waitingSince = Environment.TickCount;
            StatusLine();
        }

        public void Send()
        {
            string text = input.Text.Trim();
            if (text.Length == 0 || to == null || !playing)
                return;
            PawnInfo p = to;
            error = false;
            input.Clear();
            client.AskLater("POST", "/v1/say?to=" + Uri.EscapeDataString(p.Id) + "&mode=" + (makeSay ? "say" : "talk"), text, a => Later(() =>
            {
                if (a != null && a.Code == 200)
                {
                    Waiting(p.Id, p.Name);
                    AskState();
                    return;
                }
                if (input.Text.Length == 0)
                {
                    input.Text = text; // nothing is lost
                    input.SelectionStart = text.Length;
                }
                Dictionary<string, object> why = a == null ? null : Json.Object(a.Text);
                StatusLine(T.S("failed", why == null ? T.S("noanswer") : why.Str("error") == "asleep" ? T.S("asleep") : why.Str("message")));
                TestLog?.Invoke("send failed: " + (a == null ? "no answer" : a.Text));
            }));
        }

        public void SendText(string text)
        {
            input.Text = text;
            Send();
        }

        // ---------------------------------------------------------------- notifications and the tray

        private bool IsFront() => Visible && WindowState != FormWindowState.Minimized && GetForegroundWindow() == Handle;

        private static bool GameInFront()
        {
            try
            {
                GetWindowThreadProcessId(GetForegroundWindow(), out int pid);
                using (var p = System.Diagnostics.Process.GetProcessById(pid))
                    return p.ProcessName.StartsWith("RimWorld", StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void Notify()
        {
            bundle.Stop();
            List<Msg> list = toNotify.GetRange(0, toNotify.Count);
            toNotify.Clear();
            if (list.Count == 0 || IsFront() || o.Quiet && GameInFront())
                return;
            // the most serious one is shown; the rest are a number
            Msg m = list.FindLast(x => x.Level == "danger") ?? list.FindLast(x => !x.Talk && x.Level == "bad") ?? list[list.Count - 1];
            string title = m.Talk ? m.Name + (m.To.Length > 0 ? " → " + m.To : "") : m.Title.Length > 0 ? m.Title : colony.Length > 0 ? colony : "RimWorld";
            string text = m.Text + (list.Count > 1 ? "\n+ " + T.S("more", list.Count - 1) : "");
            if (title.Length > 60)
                title = title.Substring(0, 59) + "…";
            if (text.Length > 250)
                text = text.Substring(0, 249) + "…";
            tray.ShowBalloonTip(6000, title, text, m.Level == "danger" ? ToolTipIcon.Warning : ToolTipIcon.None);
            Notified++;
            TestLog?.Invoke("notification: " + title + " | " + text.Replace("\n", " / "));
        }

        private void ReadAll()
        {
            unread = 0;
            error = false;
            ShowUnread();
            AskState();
        }

        private void ShowUnread()
        {
            Text = unread > 0 ? "(" + unread + ") Colony Messenger" : "Colony Messenger";
            tray.Icon = unread > 0 ? dotted : plain;
            tray.Text = Text;
        }

        private static Icon WithDot(Icon icon)
        {
            using (var b = new Bitmap(32, 32))
            using (Graphics g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawIcon(new Icon(icon, 32, 32), new Rectangle(0, 0, 32, 32));
                using (var r = new SolidBrush(Color.FromArgb(235, 60, 60)))
                    g.FillEllipse(r, 18, 0, 13, 13);
                return Icon.FromHandle(b.GetHicon());
            }
        }

        public void ShowUp()
        {
            Show();
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;
            Activate();
        }

        private ContextMenuStrip open; // for the test run

        private void ShowMenu(Control at, Point where, ToolStripDropDownDirection way)
        {
            var menu = new ContextMenuStrip { Renderer = new DarkMenu(), Font = Look.Body };
            var switches = new HashSet<ToolStripItem>();
            var kinds = new List<ToolStripMenuItem>(); // these do nothing while notifications are off
            ToolStripMenuItem Tick(string key, bool on, Action<bool> set)
            {
                var item = new ToolStripMenuItem(T.S(key)) { Checked = on };
                item.Click += (s, e) =>
                {
                    set(item.Checked = !item.Checked);
                    foreach (ToolStripMenuItem k in kinds)
                        k.Enabled = o.Notify;
                    Switched();
                    o.Save(this);
                };
                menu.Items.Add(item);
                switches.Add(item);
                return item;
            }
            // a switch leaves the menu open, so that several can be turned at once
            ToolStripItem clicked = null;
            menu.ItemClicked += (s, e) => clicked = e.ClickedItem;
            menu.Closing += (s, e) => e.Cancel = e.CloseReason == ToolStripDropDownCloseReason.ItemClicked && clicked is ToolStripMenuItem m && (switches.Contains(m) || !m.Enabled);
            if (at == null)
            {
                menu.Items.Add(T.S("open"), null, (s, e) => ShowUp());
                menu.Items.Add(new ToolStripSeparator());
            }
            menu.Items.Add(new ToolStripMenuItem(T.S("s_title")) { Enabled = false });
            Tick("s_alerts", o.ShowAlerts, v => o.ShowAlerts = v);
            Tick("s_letters", o.ShowLetters, v => o.ShowLetters = v);
            Tick("n_notices", o.ShowNotices, v => o.ShowNotices = v);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem(T.S("n_title")) { Enabled = false });
            Tick("n_on", o.Notify, v => o.Notify = v);
            kinds.Add(Tick("n_danger", o.Danger, v => o.Danger = v));
            kinds.Add(Tick("n_alerts", o.Alerts, v => o.Alerts = v));
            kinds.Add(Tick("n_letters", o.Letters, v => o.Letters = v));
            kinds.Add(Tick("n_reply", o.Replies, v => o.Replies = v));
            kinds.Add(Tick("n_talk", o.Talk, v => o.Talk = v));
            kinds.Add(Tick("n_notices", o.Notices, v => o.Notices = v));
            kinds.Add(Tick("n_quiet", o.Quiet, v => o.Quiet = v));
            foreach (ToolStripMenuItem k in kinds)
                k.Enabled = o.Notify;
            menu.Items.Add(new ToolStripSeparator());
            Tick("topmost", o.TopMost, v => TopMost = o.TopMost = v);
            Tick("autostart", Options.AutoStart, v => Options.AutoStart = v);
            menu.Items.Add(T.S("pickfile"), null, (s, e) => PickFile());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(T.S("exit"), null, (s, e) => Quit());
            menu.Closed += (s, e) => BeginInvoke((Action)menu.Dispose);
            open = menu;
            if (at != null)
                menu.Show(at, where, way);
            else
            {
                Activate2();
                menu.Show(where, way);
            }
        }

        [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr h);

        private void Activate2() => SetForegroundWindow(Handle); // so the tray menu closes on a click elsewhere

        private void PickFile()
        {
            using (var d = new OpenFileDialog { Filter = "app.json|app.json", CheckFileExists = true })
            {
                try
                {
                    d.InitialDirectory = Path.GetDirectoryName(client.InfoFile);
                }
                catch (ArgumentException)
                {
                }
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    client.InfoFile = d.FileName;
                    o.InfoFile = string.Equals(d.FileName, Client.DefaultInfo, StringComparison.OrdinalIgnoreCase) ? "" : d.FileName;
                    o.Save(this);
                }
            }
        }

        public void Quit()
        {
            reallyClose = true;
            client.Stopping = true;
            Close();
            Application.Exit();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            o.Save(this);
            if (!reallyClose && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                if (!o.ToldTray)
                {
                    o.ToldTray = true;
                    o.Save(this);
                    tray.ShowBalloonTip(4000, "Colony Messenger", T.S("intray"), ToolTipIcon.None);
                }
                return;
            }
            tray.Visible = false;
            tray.Dispose();
            base.OnFormClosing(e);
        }
    }
}
