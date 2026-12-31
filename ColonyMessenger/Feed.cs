using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ColonyMessenger
{
    internal sealed class Msg
    {
        public string Kind, Text, Title, Name, To, Pawn, ToPawn, Date, Hour, Level;
        public bool Me, Old, CanJump;
        public long Id;
        public Color Color;

        // the text as laid out for a width, so that a new line doesn't measure all the others again
        public int LaidWidth;
        public string Laid;
        public Size LaidSize;
        public TextFormatFlags Flags;

        public void LayOut(string text, Font font, int width)
        {
            if (LaidWidth == width)
                return;
            LaidWidth = width;
            Laid = Look.KeepWords(text, font, width);
            LaidSize = Look.Measure(Laid, font, width, out Flags);
        }

        public bool Talk => Kind == "talk";

        public static Msg From(Dictionary<string, object> o) => new Msg
        {
            Kind = o.Str("kind"), Text = o.Str("text"), Title = o.Str("title"), Name = o.Str("name"), To = o.Str("to"), Pawn = o.Str("pawn"), ToPawn = o.Str("toPawn"), Id = o.Num("id"), CanJump = o.Bool("canJump"),
            Date = o.Str("date"), Hour = o.Str("hour"), Level = o.Str("level"), Me = o.Bool("me"), Old = o.Bool("old"), Color = Look.Hex(o.Str("color")),
        };
    }

    internal enum View { All, Talk, Game }

    /// <summary>Colours, fonts and drawing helpers; the same look as the chat window in the game.</summary>
    internal static class Look
    {
        public static readonly Color Back = Color.FromArgb(26, 27, 32), Panel = Color.FromArgb(34, 36, 42), Field = Color.FromArgb(44, 46, 54),
            Light = Color.FromArgb(240, 240, 245), Dim = Color.FromArgb(150, 152, 164), Yellow = Color.FromArgb(250, 222, 77), Dark = Color.FromArgb(30, 26, 14);

        public static float Scale = 1f;
        public static Font Body, Name, Small, Icons;

        public static int S(float v) => (int)Math.Round(v * Scale);

        public static void Init()
        {
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                Scale = g.DpiX / 96f;
            Body = new Font("Segoe UI", 9.75f);
            Name = new Font("Segoe UI Semibold", 9f);
            Small = new Font("Segoe UI", 8f);
            Icons = new Font("Segoe MDL2 Assets", 11f);
        }

        public static Color Hex(string s)
        {
            try
            {
                return s.Length == 6 ? Color.FromArgb(Convert.ToInt32(s.Substring(0, 2), 16), Convert.ToInt32(s.Substring(2, 2), 16), Convert.ToInt32(s.Substring(4, 2), 16)) : Light;
            }
            catch (FormatException)
            {
                return Light;
            }
        }

        /// <summary>A dark bubble in the speaker's hue, equally dark for every colour, so light text always reads.</summary>
        public static Color Bubble(Color c)
        {
            float max = Math.Max(c.R, Math.Max(c.G, c.B)), min = Math.Min(c.R, Math.Min(c.G, c.B));
            float s = max <= 0 ? 0 : (max - min) / max;
            float to = Math.Min(s, 0.6f) * 0.7f, v = 0.33f * 255f;
            float Part(float x) => max - min < 1f ? 1f : 1f - (max - x) / (max - min) * to;
            return Color.FromArgb((int)(v * Part(c.R)), (int)(v * Part(c.G)), (int)(v * Part(c.B)));
        }

        public static GraphicsPath Round(Rectangle r, int radius)
        {
            var p = new GraphicsPath();
            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d - 1, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d - 1, r.Bottom - d - 1, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d - 1, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Fill(Graphics g, Rectangle r, int radius, Color c)
        {
            using (var b = new SolidBrush(c))
            using (GraphicsPath p = Round(r, radius))
                g.FillPath(b, p);
        }

        private const TextFormatFlags Words = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
        public const TextFormatFlags Line = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter;

        /// <summary>Lines break between words; only a text with a word wider than the line (a link) breaks inside words.</summary>
        public static Size Measure(string s, Font f, int width, out TextFormatFlags flags)
        {
            flags = Words;
            Size size = TextRenderer.MeasureText(s, f, new Size(width, int.MaxValue), flags);
            if (size.Width <= width)
                return size;
            flags |= TextFormatFlags.TextBoxControl;
            return TextRenderer.MeasureText(s, f, new Size(width, int.MaxValue), flags);
        }

        /// <summary>
        /// Windows breaks Korean between any two syllables; it is written with spaces, so its lines should break
        /// there. Texts without Hangul are left to Windows.
        /// </summary>
        public static string KeepWords(string s, Font f, int width)
        {
            bool hangul = false;
            foreach (char c in s)
                hangul |= c >= '\uAC00' && c <= '\uD7A3';
            if (!hangul)
                return s;
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            {
                int space = LineWidth(g, "a a", f) - LineWidth(g, "aa", f);
                var b = new System.Text.StringBuilder();
                foreach (string line in s.Split('\n'))
                {
                    if (b.Length > 0)
                        b.Append('\n');
                    int x = 0;
                    foreach (string word in line.Split(' '))
                    {
                        int w = LineWidth(g, word, f);
                        if (x > 0 && x + space + w > width - 2)
                        {
                            b.Append('\n');
                            x = 0;
                        }
                        else if (x > 0)
                        {
                            b.Append(' ');
                            x += space;
                        }
                        b.Append(word);
                        x += w;
                    }
                }
                return b.ToString();
            }
        }

        public static int LineWidth(Graphics g, string s, Font f) =>
            TextRenderer.MeasureText(g, s, f, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding).Width;
    }

    /// <summary>Round portraits from the game, asked for once and again after a minute when the pawn speaks.</summary>
    internal sealed class Avatars
    {
        private sealed class Entry
        {
            public Bitmap Picture;
            public int At;
            public bool Asking;
        }

        private readonly Dictionary<string, Entry> all = new Dictionary<string, Entry>();
        private readonly Client client;
        private readonly Control owner;
        public event Action Changed;

        public Avatars(Client client, Control owner)
        {
            this.client = client;
            this.owner = owner;
        }

        public void Clear()
        {
            foreach (Entry e in all.Values)
                e.Picture?.Dispose();
            all.Clear();
        }

        public void Refresh(string pawn)
        {
            if (all.TryGetValue(pawn, out Entry e) && !e.Asking && Environment.TickCount - e.At > 60000)
                Ask(pawn, e);
        }

        private void Ask(string pawn, Entry e)
        {
            e.Asking = true;
            e.At = Environment.TickCount;
            client.AskLater("GET", "/v1/portrait?pawn=" + Uri.EscapeDataString(pawn), null, a =>
            {
                Bitmap small = null;
                if (a != null && a.Code == 200)
                {
                    try
                    {
                        // keep only the size that is shown
                        int n = Look.S(40);
                        using (var full = new Bitmap(new System.IO.MemoryStream(a.Body)))
                        {
                            small = new Bitmap(n, n);
                            using (Graphics g = Graphics.FromImage(small))
                            {
                                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                                g.DrawImage(full, 0, 0, n, n);
                            }
                        }
                    }
                    catch (Exception)
                    {
                        small = null;
                    }
                }
                if (!owner.IsHandleCreated)
                    return;
                owner.BeginInvoke((Action)(() =>
                {
                    e.Asking = false;
                    if (small == null)
                        return;
                    e.Picture?.Dispose();
                    e.Picture = small;
                    Changed?.Invoke();
                }));
            });
        }

        public void Draw(Graphics g, Rectangle r, string pawn, string name, Color color)
        {
            if (!all.TryGetValue(pawn ?? "", out Entry e))
            {
                e = new Entry();
                all[pawn ?? ""] = e;
                if (!string.IsNullOrEmpty(pawn))
                    Ask(pawn, e);
            }
            Color back = Color.FromArgb((color.R + 60) / 4, (color.G + 60) / 4, (color.B + 68) / 4);
            using (var b = new SolidBrush(back))
                g.FillEllipse(b, r);
            if (e.Picture != null)
                g.DrawImage(e.Picture, r);
            else if (!string.IsNullOrEmpty(name))
                TextRenderer.DrawText(g, name.Substring(0, 1).ToUpper(), Look.Body, r, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            using (var p = new Pen(color, Look.S(1.5f)))
                g.DrawEllipse(p, r);
        }
    }

    /// <summary>The list of bubbles and game messages. Only what is visible is drawn; heights are measured once per width.</summary>
    internal sealed class Feed : Control
    {
        private const int Keep = 500;

        private sealed class Row
        {
            public Msg M;
            public int Y, H, BubbleW, TextH;
            public bool Day, Compact, Time;
        }

        private readonly List<Msg> all = new List<Msg>();
        private readonly List<Row> rows = new List<Row>();
        private readonly Avatars avatars;
        private int total, scroll, unseen, dragFrom = -1, dragScroll;
        private bool stuck = true;
        private View view;

        public string Notice = "";              // shown when there is nothing to list
        public Func<Msg, bool> Hides = m => false; // switched off in the menu
        public event Action<Msg> PawnClicked, GameClicked;

        public Feed(Avatars avatars)
        {
            this.avatars = avatars;
            avatars.Changed += Invalidate;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Look.Back;
        }

        public int Count => all.Count;

        public Msg LastTalk() => all.FindLast(m => m.Talk && !m.Me);

        public View View
        {
            get => view;
            set
            {
                view = value;
                stuck = true;
                Layout2();
            }
        }

        private string person = "", search = "";

        /// <summary>Only what this one says or is told; empty: everybody.</summary>
        public string Person
        {
            get => person;
            set
            {
                person = value;
                View = View.All;
            }
        }

        public string Search
        {
            get => search;
            set
            {
                search = value;
                View = view;
            }
        }

        /// <summary>Who has spoken, the latest first.</summary>
        public List<Msg> Speakers()
        {
            var list = new List<Msg>();
            for (int i = all.Count - 1; i >= 0; i--)
            {
                Msg m = all[i];
                if (m.Talk && !list.Exists(x => x.Pawn == m.Pawn))
                    list.Add(m);
            }
            return list;
        }

        public void Clear()
        {
            all.Clear();
            stuck = true;
            unseen = 0;
            Layout2();
        }

        public void Add(List<Msg> list)
        {
            all.AddRange(list);
            if (all.Count > Keep)
                all.RemoveRange(0, all.Count - Keep);
            if (!stuck)
                unseen += list.FindAll(Shown).Count;
            Layout2();
        }

        /// <summary>After a switch was turned.</summary>
        public void Again() => View = view;

        public int Rows => rows.Count; // for the test run

        private bool Shown(Msg m)
        {
            if (Hides(m))
                return false;
            if (view != View.All && view == View.Talk != m.Talk)
                return false;
            if (person.Length > 0 && (!m.Talk || m.Pawn != person && m.ToPawn != person))
                return false;
            return search.Length == 0 || Has(m.Text) || Has(m.Title) || Has(m.Name);
        }

        private bool Has(string s) => s.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            Layout2();
        }

        private static int S(float v) => Look.S(v);

        private bool HasTitle(Msg m) => m.Title.Length > 0 && m.Title != m.Text;

        private static string Short(string s) => s.Length <= 400 ? s : s.Substring(0, 399).TrimEnd() + "…";

        private void Layout2()
        {
            rows.Clear();
            int w = ClientSize.Width - S(12), y = S(8);
            if (w > S(120))
            {
                Row prev = null;
                foreach (Msg m in all)
                {
                    if (!Shown(m))
                        continue;
                    var r = new Row { M = m, Day = prev == null || prev.M.Date != m.Date, Time = true };
                    int h = r.Day ? S(30) : 0;
                    if (m.Talk)
                    {
                        r.Compact = prev != null && !r.Day && prev.M.Talk && prev.M.Me == m.Me && prev.M.Pawn == m.Pawn && prev.M.To == m.To;
                        int max = w - S(m.Me ? 90 : 58 + 44) - S(20);
                        m.LayOut(m.Text, Look.Body, max);
                        Size t = m.LaidSize;
                        r.BubbleW = Math.Min(t.Width, max) + S(20);
                        r.TextH = t.Height;
                        h += r.TextH + S(13) + (r.Compact || m.Me ? 0 : S(19));
                        if (!r.Compact && !m.Me)
                            h = Math.Max(h, S(40) + (r.Day ? S(30) : 0));
                        if (r.Compact && prev.M.Hour == m.Hour)
                            prev.Time = false;
                    }
                    else
                    {
                        m.LayOut(Short(m.Text), Look.Small, w - S(10 + 13 + 48));
                        r.TextH = m.LaidSize.Height;
                        h += r.TextH + S(12) + (HasTitle(m) ? S(19) : 0);
                    }
                    y += prev == null ? 0 : r.Compact ? S(3) : !m.Talk && !prev.M.Talk && !r.Day ? S(4) : S(10);
                    r.Y = y;
                    r.H = h;
                    y += h;
                    rows.Add(r);
                    prev = r;
                }
            }
            total = y + S(10);
            Clamp();
            Invalidate();
        }

        private void Clamp()
        {
            int max = Math.Max(0, total - Height);
            if (stuck)
                scroll = max;
            scroll = Math.Max(0, Math.Min(scroll, max));
            stuck = scroll >= max - S(4);
            if (stuck)
                unseen = 0;
        }

        private void ScrollTo(int to)
        {
            stuck = false;
            scroll = to;
            Clamp();
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e) => ScrollTo(scroll - e.Delta * S(60) / 120);

        // ---------------------------------------------------------------- mouse

        private Rectangle Pill => new Rectangle(Width / 2 - S(80), Height - S(34), S(160), S(26));

        private Rectangle Thumb()
        {
            if (total <= Height)
                return Rectangle.Empty;
            int h = Math.Max(S(30), Height * Height / total);
            return new Rectangle(Width - S(8), (int)((long)(Height - h) * scroll / (total - Height)), S(5), h);
        }

        private Row At(int y)
        {
            y += scroll;
            return rows.Find(r => y >= r.Y && y < r.Y + r.H);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus();
            if (e.X >= Width - S(12) && total > Height)
            {
                Rectangle t = Thumb();
                if (!t.IsEmpty && (e.Y < t.Y || e.Y > t.Bottom))
                    ScrollTo((int)((long)e.Y * total / Height) - Height / 2);
                dragFrom = e.Y;
                dragScroll = scroll;
                return;
            }
            if (unseen > 0 && Pill.Contains(e.Location))
            {
                stuck = true;
                Clamp();
                Invalidate();
                return;
            }
            Row r = At(e.Y);
            if (r == null)
                return;
            if (e.Button == MouseButtons.Right)
            {
                var menu = new ContextMenuStrip { Renderer = new DarkMenu(), ShowImageMargin = false };
                menu.Items.Add(T.S("copy"), null, (s, a) => Clipboard.SetText(HasTitle(r.M) ? r.M.Title + "\r\n" + r.M.Text : r.M.Text));
                menu.Closed += (s, a) => BeginInvoke((Action)menu.Dispose);
                menu.Show(this, e.Location);
            }
            else if (r.M.Talk && !r.M.Me && e.X < S(56))
            {
                PawnClicked?.Invoke(r.M);
            }
            else if (r.M.CanJump)
            {
                GameClicked?.Invoke(r.M);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (dragFrom >= 0 && e.Button == MouseButtons.Left)
            {
                int room = Height - Thumb().Height;
                if (room > 0)
                    ScrollTo(dragScroll + (int)((long)(e.Y - dragFrom) * (total - Height) / room));
                return;
            }
            Row r = At(e.Y);
            Cursor = unseen > 0 && Pill.Contains(e.Location) || r != null && (r.M.CanJump || r.M.Talk && !r.M.Me && e.X < S(56)) ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseUp(MouseEventArgs e) => dragFrom = -1;

        // ---------------------------------------------------------------- drawing

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (rows.Count == 0)
            {
                Rectangle r = Rectangle.Inflate(ClientRectangle, -S(28), 0);
                string Notice = all.Count > 0 ? T.S("nomatch") : this.Notice;
                int h = Look.Measure(Notice, Look.Body, r.Width, out TextFormatFlags flags).Height;
                TextRenderer.DrawText(g, Notice, Look.Body, new Rectangle(r.X, Math.Max(0, (Height - h) / 2), r.Width, h + S(4)), Look.Dim, flags | TextFormatFlags.HorizontalCenter);
                return;
            }
            int w = ClientSize.Width - S(12);
            foreach (Row r in rows)
            {
                int y = r.Y - scroll;
                if (y + r.H < 0)
                    continue;
                if (y > Height)
                    break;
                if (r.Day)
                {
                    int dw = TextRenderer.MeasureText(r.M.Date, Look.Small).Width + S(16);
                    var pill = new Rectangle((w - dw) / 2, y + S(4), dw, S(20));
                    Look.Fill(g, pill, S(10), Look.Field);
                    TextRenderer.DrawText(g, r.M.Date, Look.Small, pill, Look.Dim, Look.Line | TextFormatFlags.HorizontalCenter);
                    y += S(30);
                }
                if (r.M.Talk)
                    Bubble(g, r, y, w);
                else
                    Card(g, r, y, w);
            }
            Rectangle thumb = Thumb();
            if (!thumb.IsEmpty)
                Look.Fill(g, thumb, S(3), Color.FromArgb(80, 83, 95));
            if (unseen > 0)
            {
                Look.Fill(g, Pill, S(13), Color.FromArgb(76, 140, 242));
                TextRenderer.DrawText(g, T.S("more", unseen) + "  ↓", Look.Small, Pill, Color.White, Look.Line | TextFormatFlags.HorizontalCenter);
            }
        }

        private void Bubble(Graphics g, Row r, int y, int w)
        {
            Msg m = r.M;
            int x = m.Me ? w - S(8) - r.BubbleW : S(58);
            if (!m.Me && !r.Compact)
            {
                avatars.Draw(g, new Rectangle(S(9), y, S(40), S(40)), m.Pawn, m.Name, m.Color);
                int nw = Math.Min(Look.LineWidth(g, m.Name, Look.Name), w - S(80));
                TextRenderer.DrawText(g, m.Name, Look.Name, new Rectangle(x, y, nw + S(2), S(17)), m.Color, Look.Line);
                if (m.To.Length > 0)
                    TextRenderer.DrawText(g, "→ " + m.To, Look.Small, new Rectangle(x + nw + S(6), y, Math.Max(0, w - x - nw - S(10)), S(17)), Look.Dim, Look.Line);
                y += S(19);
            }
            var b = new Rectangle(x, y, r.BubbleW, r.TextH + S(13));
            Look.Fill(g, b, S(12), m.Me ? Look.Yellow : Look.Bubble(m.Color));
            TextRenderer.DrawText(g, m.Laid, Look.Body, new Rectangle(b.X + S(10), b.Y + S(6), b.Width - S(20) + 1, r.TextH + 1), m.Me ? Look.Dark : Look.Light, m.Flags);
            if (!r.Time)
                return;
            string t = m.Me && m.To.Length > 0 ? "→ " + m.To + "  " + m.Hour : m.Hour;
            if (m.Me)
                TextRenderer.DrawText(g, t, Look.Small, new Rectangle(S(8), b.Bottom - S(17), Math.Max(0, b.X - S(13)), S(17)), Look.Dim, Look.Line | TextFormatFlags.Right);
            else
                TextRenderer.DrawText(g, t, Look.Small, new Rectangle(b.Right + S(5), b.Bottom - S(17), S(44), S(17)), Look.Dim, Look.Line);
        }

        private void Card(Graphics g, Row r, int y, int w)
        {
            Msg m = r.M;
            int h = r.H - (r.Day ? S(30) : 0), x = S(10);
            using (var b = new SolidBrush(Look.Panel))
                g.FillRectangle(b, x, y, w - x, h);
            using (var b = new SolidBrush(m.Color))
                g.FillRectangle(b, x, y, S(3), h);
            int tx = x + S(13), tw = w - S(10 + 13 + 48), ty = y + S(6);
            TextRenderer.DrawText(g, m.Hour, Look.Small, new Rectangle(w - S(50), y + S(5), S(46), S(16)), Look.Dim, Look.Line | TextFormatFlags.Right);
            if (HasTitle(m))
            {
                TextRenderer.DrawText(g, m.Title, Look.Name, new Rectangle(tx, ty - S(1), tw, S(18)), m.Color, Look.Line);
                ty += S(19);
            }
            TextRenderer.DrawText(g, m.Laid, Look.Small, new Rectangle(tx, ty, tw, r.TextH + 1), HasTitle(m) ? Color.FromArgb(205, 207, 217) : m.Color, m.Flags);
        }
    }

    internal sealed class GameAlert
    {
        public string Id, Label, Text;
        public Color Color;
    }

    /// <summary>What is wrong in the colony right now: a number that folds the list, then one chip each; as in the game.</summary>
    internal sealed class AlertBar : Control
    {
        private const int MaxLines = 3;

        private readonly List<KeyValuePair<Rectangle, int>> chips = new List<KeyValuePair<Rectangle, int>>(); // -1: the number, -2: the rest
        private readonly ToolTip tip = new ToolTip { AutoPopDelay = 30000, InitialDelay = 300 };
        private List<GameAlert> list = new List<GameAlert>();
        private int over = -9, rest;
        private bool folded;

        public event Action<GameAlert> Clicked;
        public event Action<bool> FoldedChanged;

        public AlertBar(bool folded)
        {
            this.folded = folded;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Look.Panel;
            Font = Look.Small;
        }

        private static int S(float v) => Look.S(v);

        public int Count => list.Count;

        public string Labels => string.Join(", ", list.ConvertAll(a => a.Label)); // for the test run

        public void ClickFirst()
        {
            if (list.Count > 0)
                Clicked?.Invoke(list[0]);
        }

        public void Set(List<GameAlert> alerts)
        {
            bool same = alerts.Count == list.Count;
            for (int i = 0; same && i < list.Count; i++)
                same = alerts[i].Id == list[i].Id && alerts[i].Label == list[i].Label;
            list = alerts;
            if (!same)
                Arrange();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            Arrange();
        }

        private static int Wide(string s, int max) => Math.Min(max, TextRenderer.MeasureText(s, Look.Small).Width + S(10));

        private void Arrange()
        {
            chips.Clear();
            rest = 0;
            int right = Width - S(10), h = S(21), gap = S(4), x = S(12), y = S(1), line = 1;
            if (list.Count > 0 && right > S(100))
            {
                int w = Wide(T.S("alerts", list.Count), S(120));
                chips.Add(new KeyValuePair<Rectangle, int>(new Rectangle(x, y, w, h), -1));
                x += w + gap;
                for (int i = 0; i < list.Count && !folded; i++)
                {
                    w = Wide(list[i].Label, Math.Min(right - S(12), S(230)));
                    int more = i < list.Count - 1 && line == MaxLines ? S(42) : 0;
                    if (x + w + more > right)
                    {
                        if (line == MaxLines)
                        {
                            rest = i;
                            chips.Add(new KeyValuePair<Rectangle, int>(new Rectangle(x, y, S(38), h), -2));
                            break;
                        }
                        line++;
                        x = S(12);
                        y += h + gap;
                    }
                    chips.Add(new KeyValuePair<Rectangle, int>(new Rectangle(x, y, w, h), i));
                    x += w + gap;
                }
            }
            int height = y + h + S(8);
            if (Height != height)
                Height = height;
            Invalidate();
        }

        private int At(Point p)
        {
            foreach (KeyValuePair<Rectangle, int> c in chips)
            {
                if (c.Key.Contains(p))
                    return c.Value;
            }
            return -9;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int now = At(e.Location);
            if (now == over)
                return;
            over = now;
            Cursor = over > -9 ? Cursors.Hand : Cursors.Default;
            string text = over == -1 ? T.S(folded ? "alertsshow" : "alertsfold")
                : over == -2 ? string.Join("\n", list.GetRange(rest, list.Count - rest).ConvertAll(a => a.Label))
                : over >= 0 && over < list.Count ? Look.KeepWords(list[over].Label + "\n\n" + list[over].Text, Look.Small, S(340)) + "\n\n" + T.S("showingame") : "";
            tip.SetToolTip(this, text);
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            over = -9;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            int at = At(e.Location);
            if (at == -1)
            {
                folded = !folded;
                FoldedChanged?.Invoke(folded);
                Arrange();
            }
            else if (at == -2)
            {
                var menu = new ContextMenuStrip { Renderer = new DarkMenu(), Font = Look.Body, ShowImageMargin = false };
                foreach (GameAlert a in list.GetRange(rest, list.Count - rest))
                {
                    GameAlert b = a;
                    menu.Items.Add(a.Label.Replace("&", "&&"), null, (s, x) => Clicked?.Invoke(b));
                }
                menu.Closed += (s, x) => BeginInvoke((Action)menu.Dispose);
                menu.Show(this, e.Location);
            }
            else if (at >= 0 && at < list.Count)
            {
                Clicked?.Invoke(list[at]);
            }
        }

        private static Color Mix(Color a, Color b, float t) =>
            Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (KeyValuePair<Rectangle, int> c in chips)
            {
                bool first = c.Value == -1;
                if (c.Value >= list.Count)
                    continue;
                Color color = first ? list[0].Color : c.Value == -2 ? Look.Dim : list[c.Value].Color;
                string text = first ? T.S("alerts", list.Count) : c.Value == -2 ? "+" + (list.Count - rest) : list[c.Value].Label;
                Look.Fill(g, c.Key, S(10), first ? color : Mix(Look.Panel, color, c.Value == over ? 0.38f : 0.22f));
                TextRenderer.DrawText(g, text, Look.Small, c.Key, first ? Look.Dark : Mix(color, Color.White, 0.45f), Look.Line | TextFormatFlags.HorizontalCenter);
            }
        }
    }

    internal sealed class DarkMenu : ToolStripProfessionalRenderer
    {
        private sealed class Colors : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground => Look.Field;
            public override Color ImageMarginGradientBegin => Look.Field;
            public override Color ImageMarginGradientMiddle => Look.Field;
            public override Color ImageMarginGradientEnd => Look.Field;
            public override Color MenuItemSelected => Color.FromArgb(66, 69, 80);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(66, 69, 80);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(66, 69, 80);
            public override Color MenuItemBorder => Color.FromArgb(66, 69, 80);
            public override Color MenuBorder => Color.FromArgb(70, 73, 84);
            public override Color SeparatorDark => Color.FromArgb(70, 73, 84);
            public override Color SeparatorLight => Look.Field;
        }

        public DarkMenu() : base(new Colors())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Look.Light : Look.Dim;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e) =>
            TextRenderer.DrawText(e.Graphics, "\uE73E", Look.Icons, new Rectangle(0, 0, Look.S(26), e.Item.Height), e.Item.Enabled ? Look.Yellow : Look.Dim, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
