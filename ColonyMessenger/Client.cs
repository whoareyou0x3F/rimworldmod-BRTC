using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ColonyMessenger
{
    /// <summary>A small JSON reader: objects as dictionaries, arrays as lists, numbers as double.</summary>
    internal static class Json
    {
        public static Dictionary<string, object> Object(string s)
        {
            int i = 0;
            return Value(s ?? "", ref i) as Dictionary<string, object> ?? new Dictionary<string, object>();
        }

        private static void Space(string s, ref int i)
        {
            while (i < s.Length && char.IsWhiteSpace(s[i]))
                i++;
        }

        private static object Value(string s, ref int i)
        {
            Space(s, ref i);
            if (i >= s.Length)
                throw new FormatException("JSON ends early");
            switch (s[i])
            {
                case '{':
                    var o = new Dictionary<string, object>();
                    i++;
                    while (true)
                    {
                        Space(s, ref i);
                        if (s[i] == '}') { i++; return o; }
                        if (s[i] == ',') { i++; continue; }
                        string key = Text(s, ref i);
                        Space(s, ref i);
                        i++; // :
                        o[key] = Value(s, ref i);
                    }
                case '[':
                    var a = new List<object>();
                    i++;
                    while (true)
                    {
                        Space(s, ref i);
                        if (s[i] == ']') { i++; return a; }
                        if (s[i] == ',') { i++; continue; }
                        a.Add(Value(s, ref i));
                    }
                case '"': return Text(s, ref i);
                case 't': i += 4; return true;
                case 'f': i += 5; return false;
                case 'n': i += 4; return null;
                default:
                    int from = i;
                    while (i < s.Length && "+-.eE0123456789".IndexOf(s[i]) >= 0)
                        i++;
                    return double.Parse(s.Substring(from, i - from), CultureInfo.InvariantCulture);
            }
        }

        private static string Text(string s, ref int i)
        {
            var b = new StringBuilder();
            for (i++; s[i] != '"'; i++)
            {
                if (s[i] != '\\') { b.Append(s[i]); continue; }
                i++;
                switch (s[i])
                {
                    case 'n': b.Append('\n'); break;
                    case 't': b.Append('\t'); break;
                    case 'r': break;
                    case 'u': b.Append((char)int.Parse(s.Substring(i + 1, 4), NumberStyles.HexNumber)); i += 4; break;
                    default: b.Append(s[i]); break;
                }
            }
            i++;
            return b.ToString();
        }

        public static string Str(this Dictionary<string, object> o, string key) => o.TryGetValue(key, out object v) ? v as string ?? "" : "";
        public static bool Bool(this Dictionary<string, object> o, string key) => o.TryGetValue(key, out object v) && v is bool b && b;
        public static long Num(this Dictionary<string, object> o, string key) => o.TryGetValue(key, out object v) && v is double d ? (long)d : 0;
        public static List<object> List(this Dictionary<string, object> o, string key) => o.TryGetValue(key, out object v) ? v as List<object> ?? new List<object>() : new List<object>();
    }

    internal sealed class Answer
    {
        public int Code;
        public byte[] Body = new byte[0];
        public string Text => Encoding.UTF8.GetString(Body);
    }

    internal enum Link
    {
        Searching,
        NotSetUp,   // no app.json: the connection was never switched on in the mod
        NoGame,     // nobody answers: RimWorld is closed or the connection is off
        Connected,
    }

    /// <summary>
    /// The connection to the game (AppServer in the mod): one background thread that waits for the next event, so an
    /// idle app asks once every 25 seconds. Everything else is a short request on a pool thread.
    /// </summary>
    internal sealed class Client
    {
        public static string DefaultInfo => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            @"AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Config\BetterRimTalkChat\app.json");

        public string InfoFile = DefaultInfo;
        public event Action<Link> LinkChanged;
        public event Action<bool, List<Dictionary<string, object>>> Events; // true: another game, start over

        public volatile bool Stopping;
        private int port;
        private string token = "";
        private Link link = Link.Searching;

        public Link Link => link;

        public void Start() => new Thread(Loop, 256 * 1024) { IsBackground = true, Name = "events" }.Start();

        private void Set(Link l)
        {
            if (l == link)
                return;
            link = l;
            LinkChanged?.Invoke(l);
        }

        private bool ReadInfo()
        {
            try
            {
                Dictionary<string, object> o = Json.Object(File.ReadAllText(InfoFile));
                port = (int)o.Num("port");
                token = o.Str("token");
                return port > 0 && token.Length > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void Loop()
        {
            string session = "";
            long last = 0;
            while (!Stopping)
            {
                if (!ReadInfo())
                {
                    Set(Link.NotSetUp);
                    Thread.Sleep(3000);
                    continue;
                }
                try
                {
                    Answer a = Ask("GET", "/v1/events?session=" + session + "&after=" + last + "&wait=" + (link == Link.Connected ? 25 : 0), null, 40000);
                    if (a.Code != 200)
                        throw new IOException("answer " + a.Code);
                    Dictionary<string, object> o = Json.Object(a.Text);
                    bool other = o.Str("session") != session;
                    session = o.Str("session");
                    last = o.Num("last");
                    var list = new List<Dictionary<string, object>>();
                    foreach (object e in o.List("events"))
                        list.Add((Dictionary<string, object>)e);
                    Set(Link.Connected);
                    if (other || list.Count > 0)
                        Events?.Invoke(other, list);
                }
                catch (Exception)
                {
                    if (Stopping)
                        return;
                    Set(Link.NoGame);
                    session = "";
                    last = 0;
                    Thread.Sleep(3000);
                }
            }
        }

        /// <summary>One request. The server closes the connection after its answer, so reading to the end is the answer.</summary>
        public Answer Ask(string method, string path, string body, int timeout = 6000)
        {
            using (var c = new TcpClient { SendTimeout = timeout, ReceiveTimeout = timeout, NoDelay = true })
            {
                c.Connect("127.0.0.1", port);
                byte[] b = Encoding.UTF8.GetBytes(body ?? "");
                byte[] h = Encoding.ASCII.GetBytes(method + " " + path + " HTTP/1.1\r\nHost: 127.0.0.1:" + port + "\r\nX-Token: " + token
                                                   + "\r\nContent-Length: " + b.Length + "\r\n\r\n");
                NetworkStream s = c.GetStream();
                s.Write(h, 0, h.Length);
                if (b.Length > 0)
                    s.Write(b, 0, b.Length);
                var all = new MemoryStream();
                s.CopyTo(all, 8192);
                byte[] raw = all.ToArray();
                int end = 0;
                while (end + 3 < raw.Length && !(raw[end] == 13 && raw[end + 1] == 10 && raw[end + 2] == 13 && raw[end + 3] == 10))
                    end++;
                if (raw.Length < 12 || end + 4 > raw.Length)
                    throw new IOException("no answer");
                var answer = new Answer { Code = int.Parse(Encoding.ASCII.GetString(raw, 9, 3)), Body = new byte[raw.Length - end - 4] };
                Array.Copy(raw, end + 4, answer.Body, 0, answer.Body.Length);
                return answer;
            }
        }

        /// <summary>A request on a pool thread; done gets null when nobody answered.</summary>
        public void AskLater(string method, string path, string body, Action<Answer> done) => ThreadPool.QueueUserWorkItem(_ =>
        {
            Answer a = null;
            try
            {
                if (port > 0)
                    a = Ask(method, path, body);
            }
            catch (Exception)
            {
            }
            done(a);
        });
    }
}
