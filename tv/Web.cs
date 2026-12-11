// Webpagina's en vergrendelen.
// - Webpagina's draaien in een onzichtbare Edge (zonder venster, eigen profiel dat cookies en inlogs bewaart).
//   Elke seconde maakt dit programma een beeld van de pagina (web-beeld.jpg naast player.html) en de dia
//   toont dat beeld. Zo kan er geen venster voor of achter de speler raken en blijven pijltjes en een
//   presenter gewoon de dia's bedienen. De speler meldt welke pagina hij wil via zijn titel "IXWEB|<adres>|".
// - Vergrendelen=ja: stopt de presentatie door muis of toetsenbord, dan vergrendelt de pc (Windows-wachtwoord).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;

static partial class IntermixTV
{
    // ---------- Vergrendelen ----------
    [DllImport("user32.dll")] static extern bool LockWorkStation();
    static volatile bool SessionLocked;
    static DateTime UnlockedAt = DateTime.MinValue;

    static void WatchSession()
    {
        SystemEvents.SessionSwitch += (s, e) =>
        {
            if (e.Reason == SessionSwitchReason.SessionLock || e.Reason == SessionSwitchReason.ConsoleDisconnect || e.Reason == SessionSwitchReason.RemoteDisconnect)
                SessionLocked = true;
            else if (e.Reason == SessionSwitchReason.SessionUnlock || e.Reason == SessionSwitchReason.ConsoleConnect || e.Reason == SessionSwitchReason.RemoteConnect)
            { SessionLocked = false; UnlockedAt = DateTime.Now; }
        };
    }

    // Tweede controle naast de meldingen van Windows: is het invoerbureaublad nog het gewone ("Default")?
    [DllImport("user32.dll", SetLastError = true)] static extern IntPtr OpenInputDesktop(uint flags, bool inherit, uint access);
    [DllImport("user32.dll")] static extern bool CloseDesktop(IntPtr h);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool GetUserObjectInformation(IntPtr h, int index, StringBuilder info, int len, out int needed);
    static bool DesktopLocked()
    {
        IntPtr d = OpenInputDesktop(0, false, 0);
        if (d == IntPtr.Zero) return true;   // vergrendelscherm of UAC: geen toegang tot het invoerbureaublad
        try { StringBuilder n = new StringBuilder(256); int need; return GetUserObjectInformation(d, 2, n, n.Capacity * 2, out need) && !n.ToString().Equals("Default", StringComparison.OrdinalIgnoreCase); }
        finally { CloseDesktop(d); }
    }
    static bool wasLocked;
    static bool CheckLocked()
    {
        bool l = SessionLocked || DesktopLocked();
        if (wasLocked && !l) UnlockedAt = DateTime.Now;
        wasLocked = l; return l;
    }

    // Na het ontgrendelen telt de wachttijd opnieuw vanaf dat moment
    static long IdleSinceUnlockMs() { return Math.Min(IdleMs(), (long)(DateTime.Now - UnlockedAt).TotalMilliseconds); }

    static bool LockPc()
    {
        if (!GetBool("Vergrendelen", true) || Presenting) return false;
        Log("Pc vergrendeld (presentatie gestopt door muis of toetsenbord)");
        if (LockWorkStation()) return true;
        Log("Vergrendelen mislukt"); return false;
    }

    // ---------- Webpagina's ----------
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int max);
    static string WebProfile { get { return Path.Combine(Dir, "edge-web"); } }
    static string WebImage { get { return Path.Combine(Dir, "web-beeld.jpg"); } }
    static volatile int WebPort;
    static volatile string WebShown = "";
    static int WebRun;                 // telt op bij elke nieuwe pagina; de beeldenmaker van een oude pagina stopt dan
    static List<int> ShowPids = new List<int>();
    const int WebWidth = 1920, WebHeight = 1080;

    static List<int> WebProcesses() { return ProcessesWith(WebProfile); }

    static bool ShowHasWebPages()
    {
        try { return File.ReadAllText(Path.Combine(Dir, "dias.js"), Encoding.UTF8).Contains("\"webpagina\""); } catch { return false; }
    }

    static int FreePort()
    {
        TcpListener l = new TcpListener(IPAddress.Loopback, 0); l.Start();
        int p = ((IPEndPoint)l.LocalEndpoint).Port; l.Stop(); return p;
    }

    static void KillWeb() { foreach (int id in WebProcesses()) { try { Process.GetProcessById(id).Kill(); } catch { } } }

    static void DeleteWebImage() { try { File.Delete(WebImage); } catch { } }

    // Start de onzichtbare Edge (leeg)
    static bool WebStart()
    {
        string edge = FindEdge(); if (edge == null) return false;
        KillWeb();   // bijv. een venster van "Webpagina's voorbereiden" dat nog open stond
        WebPort = FreePort(); WebShown = ""; DeleteWebImage();
        string args = "--headless=new --window-size=" + WebWidth + "," + WebHeight + " --hide-scrollbars about:blank" +
                      " --no-first-run --no-default-browser-check --disable-extensions --disable-sync --disable-features=Translate" +
                      " --autoplay-policy=no-user-gesture-required" + (GetBool("Geluid", false) ? "" : " --mute-audio") +
                      EdgeQuietArgs + " --remote-debugging-port=" + WebPort + " --user-data-dir=\"" + WebProfile + "\"";
        MarkEdgeCleanExit(WebProfile); TurnOffEdgeTranslate(WebProfile);
        try { Process.Start(new ProcessStartInfo(edge, args) { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Dir }); }
        catch (Exception ex) { Log("Webpagina's starten mislukt: " + ex.Message); WebPort = 0; return false; }
        return true;
    }

    static string HttpGet(string url, int timeout)
    {
        HttpWebRequest r = (HttpWebRequest)WebRequest.Create(url); r.Timeout = timeout; r.Proxy = null;
        using (WebResponse resp = r.GetResponse()) using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8)) return sr.ReadToEnd();
    }

    // Het websocket-adres van het tabblad (of van de browser zelf). Andere tabbladen worden gesloten.
    static string WebSocketUrl(int port, bool browser)
    {
        if (port == 0) return null;
        try
        {
            if (browser) { Match b = Regex.Match(HttpGet("http://127.0.0.1:" + port + "/json/version", 1500), "\"webSocketDebuggerUrl\"\\s*:\\s*\"([^\"]+)\""); return b.Success ? b.Groups[1].Value : null; }
            List<string[]> pages = new List<string[]>();   // id, websocket
            foreach (Match m in Regex.Matches(HttpGet("http://127.0.0.1:" + port + "/json/list", 1500), "\\{[^{}]*\\}"))
            {
                if (!Regex.IsMatch(m.Value, "\"type\"\\s*:\\s*\"page\"")) continue;
                Match id = Regex.Match(m.Value, "\"id\"\\s*:\\s*\"([^\"]+)\""), w = Regex.Match(m.Value, "\"webSocketDebuggerUrl\"\\s*:\\s*\"([^\"]+)\"");
                if (id.Success && w.Success) pages.Add(new[] { id.Groups[1].Value, w.Groups[1].Value });
            }
            if (pages.Count == 0) return null;
            if (pages.Count > 1)
            {
                string bws = WebSocketUrl(port, true);
                foreach (string[] o in pages.Skip(1)) Cdp(bws, "Target.closeTarget", "{\"targetId\":" + JsString(o[0]) + "}");
            }
            return pages[0][1];
        }
        catch { }
        return null;
    }

    // Eén opdracht naar Edge; geeft het hele antwoord terug (of null)
    static string Cdp(string ws, string method, string param)
    {
        if (ws == null) return null;
        try
        {
            using (ClientWebSocket c = new ClientWebSocket())
            {
                if (!c.ConnectAsync(new Uri(ws), CancellationToken.None).Wait(3000)) return null;
                byte[] msg = Encoding.UTF8.GetBytes("{\"id\":1,\"method\":\"" + method + "\",\"params\":" + (param ?? "{}") + "}");
                if (!c.SendAsync(new ArraySegment<byte>(msg), WebSocketMessageType.Text, true, CancellationToken.None).Wait(3000)) return null;
                using (MemoryStream all = new MemoryStream())
                {
                    byte[] buf = new byte[65536];
                    DateTime end = DateTime.Now.AddSeconds(8);
                    while (DateTime.Now < end)
                    {
                        var t = c.ReceiveAsync(new ArraySegment<byte>(buf), CancellationToken.None);
                        if (!t.Wait(8000)) return null;
                        all.Write(buf, 0, t.Result.Count);
                        if (!t.Result.EndOfMessage) continue;
                        string text = Encoding.UTF8.GetString(all.ToArray()); all.SetLength(0);
                        if (Regex.IsMatch(text, "^\\{\"id\":1[,}]"))
                        {
                            try { c.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None).Wait(1000); } catch { }
                            return text;
                        }
                    }
                    return null;
                }
            }
        }
        catch (Exception ex) { Log("Webpagina aansturen mislukt: " + ex.GetBaseException().Message); return null; }
    }

    static string WebPage()
    {
        string ws = null;
        for (int i = 0; i < 40 && ws == null && WebPort != 0; i++) { ws = WebSocketUrl(WebPort, false); if (ws == null) Thread.Sleep(250); }
        return ws;
    }

    // Pagina openen en daarna elke seconde een beeld maken, zolang deze pagina gevraagd wordt
    static void WebShow(string url)
    {
        if (WebPort == 0 || WebProcesses().Count == 0) { if (!WebStart()) return; }
        WebShown = url; DeleteWebImage();
        int run = Interlocked.Increment(ref WebRun);
        Log("Webpagina: " + url);
        Thread t = new Thread(() =>
        {
            string ws = WebPage();
            if (ws == null || Cdp(ws, "Page.navigate", "{\"url\":" + JsString(url) + "}") == null) { Log("Webpagina openen mislukt: " + url); return; }
            Cdp(ws, "Emulation.setDefaultBackgroundColorOverride", "{\"color\":{\"r\":255,\"g\":255,\"b\":255,\"a\":1}}");
            Thread.Sleep(1500);   // eerst laden, anders is het eerste beeld leeg
            int fails = 0;
            while (WebRun == run && WebShown == url)
            {
                DateTime next = DateTime.Now.AddMilliseconds(1000);
                string r = Cdp(ws, "Page.captureScreenshot", "{\"format\":\"jpeg\",\"quality\":82}");
                Match m = r == null ? Match.Empty : Regex.Match(r, "\"data\"\\s*:\\s*\"([A-Za-z0-9+/=]+)\"");
                if (m.Success && WebRun == run && WebShown == url)
                {
                    fails = 0;
                    try
                    {
                        string tmp = WebImage + ".tmp";
                        File.WriteAllBytes(tmp, Convert.FromBase64String(m.Groups[1].Value));
                        if (File.Exists(WebImage)) File.Replace(tmp, WebImage, null); else File.Move(tmp, WebImage);
                    }
                    catch { }
                }
                else if (++fails == 10) { Log("Geen beeld van de webpagina: " + url); ws = WebPage(); }
                int wait = (int)(next - DateTime.Now).TotalMilliseconds;
                if (wait > 0) Thread.Sleep(wait);
            }
        }) { IsBackground = true };
        t.Start();
    }

    static void WebHide()
    {
        bool was = WebShown.Length > 0;
        WebShown = ""; Interlocked.Increment(ref WebRun);
        DeleteWebImage();
        if (was) ThreadPool.QueueUserWorkItem(_ => { string ws = WebSocketUrl(WebPort, false); if (ws != null) Cdp(ws, "Page.navigate", "{\"url\":\"about:blank\"}"); });   // video en geluid stoppen
    }

    // Netjes afsluiten (zodat cookies en inlogs bewaard blijven), daarna wat overblijft beëindigen
    static void WebStop()
    {
        int port = WebPort; WebPort = 0; WebShown = ""; Interlocked.Increment(ref WebRun); DeleteWebImage();
        if (port == 0 && WebProcesses().Count == 0) return;
        ThreadPool.QueueUserWorkItem(_ =>
        {
            if (port > 0)
            {
                string ws = WebSocketUrl(port, true);
                if (ws != null) Cdp(ws, "Browser.close", null);
                Thread.Sleep(2500);
            }
            if (WebPort == 0) KillWeb();
        });
    }

    // Elke halve seconde tijdens het afspelen: wil de speler een webpagina tonen?
    static void WebTick()
    {
        string want = "";
        IntPtr h = FindShowWindow(ShowPids);
        if (h != IntPtr.Zero)
        {
            StringBuilder sb = new StringBuilder(2048); GetWindowText(h, sb, sb.Capacity);
            Match m = Regex.Match(sb.ToString(), @"IXWEB\|(https?://[^|\s]+)\|");
            if (m.Success) want = m.Groups[1].Value;
        }
        if (want != WebShown)
        {
            if (want.Length > 0) WebShow(want); else WebHide();
        }
    }

    // Instellingen → Webpagina's voorbereiden: een gewoon venster met hetzelfde profiel, om in te loggen of cookies te accepteren
    static string PrepareWeb()
    {
        if (Playing) return "Stop eerst de presentatie.";
        string edge = FindEdge(); if (edge == null) return "Microsoft Edge niet gevonden.";
        KillWeb();
        string first = "about:blank";
        try { Match m = Regex.Match(File.ReadAllText(Path.Combine(Dir, "dias.js"), Encoding.UTF8), "\"type\"\\s*:\\s*\"webpagina\"[^{}]*?\"url\"\\s*:\\s*\"([^\"\\s]+)\"|\"url\"\\s*:\\s*\"([^\"\\s]+)\"[^{}]*?\"type\"\\s*:\\s*\"webpagina\"");
              if (m.Success) { first = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value; if (!Regex.IsMatch(first, "^https?://", RegexOptions.IgnoreCase)) first = "https://" + first; if (first.IndexOf('"') >= 0) first = "about:blank"; } } catch { }
        Process.Start(new ProcessStartInfo(edge, "--no-first-run --no-default-browser-check --disable-extensions --new-window --user-data-dir=\"" + WebProfile + "\" \"" + first + "\"") { UseShellExecute = false, WorkingDirectory = Dir });
        return "";
    }
}
