// Webpagina's en vergrendelen.
// - Een dia "webpagina" zet de titel van de speler op "IXWEB|<adres>|". Dan opent dit programma die pagina
//   in een tweede Edge-venster (volledig scherm, eigen profiel dat cookies en inlogs bewaart) en zet dat
//   venster voor de speler zolang de dia duurt. Websites laten zich bijna nooit in een andere pagina tonen,
//   daarom een eigen venster. Het venster start achter de speler, zodat de melding "Esc om volledig scherm
//   te sluiten" niet in beeld komt; daarna wisselt het alleen van pagina via de debugpoort van Edge.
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
    static int WebPort;
    static string WebShown = "";
    static bool WebFront;
    static DateTime WebFrontAt = DateTime.MaxValue;
    static List<int> ShowPids = new List<int>(), WebPids = new List<int>();
    static volatile IntPtr WebMain = IntPtr.Zero;
    static DateTime WebReadyAt = DateTime.MaxValue;
    const int SW_HIDE = 0, SW_SHOW = 5;

    // Alle zichtbare vensters van het webprogramma verbergen (ook de melding over volledig scherm)
    static void HideWebWindows(List<int> pids)
    {
        EnumWindows(delegate (IntPtr h, IntPtr p)
        {
            uint pid; GetWindowThreadProcessId(h, out pid);
            if (pids.Contains((int)pid) && IsWindowVisible(h))
            {
                StringBuilder cls = new StringBuilder(64); GetClassName(h, cls, 64);
                if (GetWindowTextLength(h) > 0 && cls.ToString() == "Chrome_WidgetWin_1") WebMain = h;
                ShowWindow(h, SW_HIDE);
            }
            return true;
        }, IntPtr.Zero);
    }

    // Muisaanwijzer verbergen op elke pagina die het webvenster opent
    const string HideCursorJs = "document.addEventListener('DOMContentLoaded',function(){var s=document.createElement('style');s.textContent='*{cursor:none!important}';document.documentElement.appendChild(s);});";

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

    static void KillWeb() { foreach (int id in WebProcesses()) { try { Process.GetProcessById(id).Kill(); } catch { } } WebPids = new List<int>(); }

    // Start het webvenster (leeg) achter de speler
    static bool WebStart()
    {
        string edge = FindEdge(); if (edge == null) return false;
        KillWeb();   // bijv. een venster van "Webpagina's voorbereiden" dat nog open stond
        WebPort = FreePort(); WebShown = ""; WebFront = false; WebFrontAt = DateTime.MaxValue;
        string args = "--app=about:blank --start-fullscreen --no-first-run --no-default-browser-check --disable-features=Translate,CalculateNativeWinOcclusion" +
                      " --disable-backgrounding-occluded-windows --disable-renderer-backgrounding --autoplay-policy=no-user-gesture-required" +
                      (GetBool("Geluid", false) ? "" : " --mute-audio") +
                      EdgeQuietArgs + " --remote-debugging-port=" + WebPort + " --user-data-dir=\"" + WebProfile + "\"";
        MarkEdgeCleanExit(WebProfile);
        try { Process.Start(new ProcessStartInfo(edge, args) { UseShellExecute = false, WorkingDirectory = Dir }); }
        catch (Exception ex) { Log("Webvenster starten mislukt: " + ex.Message); WebPort = 0; return false; }
        // De eerste seconden alles verbergen: dan komt de melding "Esc om volledig scherm te sluiten" nooit in beeld
        WebMain = IntPtr.Zero; WebReadyAt = DateTime.Now.AddSeconds(7);
        int port = WebPort;
        Thread t = new Thread(() =>
        {
            DateTime end = WebReadyAt, nextPids = DateTime.MinValue; List<int> pids = new List<int>();
            while (DateTime.Now < end && WebPort == port)
            {
                if (DateTime.Now >= nextPids) { pids = WebProcesses(); nextPids = DateTime.Now.AddMilliseconds(400); }
                if (pids.Count > 0) HideWebWindows(pids);
                Thread.Sleep(50);
            }
            string ws = WebSocketUrl(port, false);
            if (ws != null) Cdp(ws, "Page.addScriptToEvaluateOnNewDocument", "{\"source\":" + JsString(HideCursorJs) + "}");
        }) { IsBackground = true };
        t.Start();
        return true;
    }

    static string HttpGet(string url, int timeout)
    {
        HttpWebRequest r = (HttpWebRequest)WebRequest.Create(url); r.Timeout = timeout; r.Proxy = null;
        using (WebResponse resp = r.GetResponse()) using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8)) return sr.ReadToEnd();
    }

    // Het websocket-adres van de pagina (of van de browser zelf)
    static string WebSocketUrl(int port, bool browser)
    {
        if (port == 0) return null;
        try
        {
            if (browser) { Match b = Regex.Match(HttpGet("http://127.0.0.1:" + port + "/json/version", 1500), "\"webSocketDebuggerUrl\"\\s*:\\s*\"([^\"]+)\""); return b.Success ? b.Groups[1].Value : null; }
            foreach (Match m in Regex.Matches(HttpGet("http://127.0.0.1:" + port + "/json/list", 1500), "\\{[^{}]*\\}"))
            {
                if (!Regex.IsMatch(m.Value, "\"type\"\\s*:\\s*\"page\"")) continue;
                Match w = Regex.Match(m.Value, "\"webSocketDebuggerUrl\"\\s*:\\s*\"([^\"]+)\"");
                if (w.Success) return w.Groups[1].Value;
            }
        }
        catch { }
        return null;
    }

    static bool Cdp(string ws, string method, string param)
    {
        if (ws == null) return false;
        try
        {
            using (ClientWebSocket c = new ClientWebSocket())
            {
                if (!c.ConnectAsync(new Uri(ws), CancellationToken.None).Wait(3000)) return false;
                byte[] msg = Encoding.UTF8.GetBytes("{\"id\":1,\"method\":\"" + method + "\",\"params\":" + (param ?? "{}") + "}");
                if (!c.SendAsync(new ArraySegment<byte>(msg), WebSocketMessageType.Text, true, CancellationToken.None).Wait(3000)) return false;
                byte[] buf = new byte[4096];
                c.ReceiveAsync(new ArraySegment<byte>(buf), CancellationToken.None).Wait(3000);
                try { c.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None).Wait(1000); } catch { }
                return true;
            }
        }
        catch (Exception ex) { Log("Webvenster aansturen mislukt: " + ex.GetBaseException().Message); return false; }
    }

    static void WebNavigate(string url)
    {
        string ws = null;
        for (int i = 0; i < 40 && ws == null; i++) { ws = WebSocketUrl(WebPort, false); if (ws == null) Thread.Sleep(250); }
        if (!Cdp(ws, "Page.navigate", "{\"url\":" + JsString(url) + "}")) Log("Webpagina openen mislukt: " + url);
    }

    static void WebShow(string url)
    {
        if (WebPort == 0 || WebProcesses().Count == 0) { if (!WebStart()) return; }
        WebShown = url; WebFront = false;
        WebNavigate(url);
        // Even laden achter de speler, en nooit voordat het venster klaar is met opstarten
        DateTime at = DateTime.Now.AddSeconds(1.5);
        WebFrontAt = WebReadyAt.AddSeconds(0.5) > at ? WebReadyAt.AddSeconds(0.5) : at;
        Log("Webpagina: " + url);
    }

    static void WebHide()
    {
        bool was = WebShown.Length > 0;
        WebShown = ""; WebFront = false; WebFrontAt = DateTime.MaxValue;
        if (WebMain != IntPtr.Zero) ShowWindow(WebMain, SW_HIDE);
        if (ShowPids.Count > 0) KeepInFront(ShowPids);
        if (was) WebNavigate("about:blank");   // video en geluid van de pagina stoppen
    }

    // Netjes afsluiten (zodat cookies en inlogs bewaard blijven), daarna wat overblijft beëindigen
    static void WebStop()
    {
        int port = WebPort; WebPort = 0; WebShown = ""; WebFront = false; WebFrontAt = DateTime.MaxValue;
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
        if (WebShown.Length > 0 && !WebFront && DateTime.Now >= WebFrontAt)
        {
            WebPids = WebProcesses(); WebFront = true;
            if (WebMain != IntPtr.Zero) ShowWindow(WebMain, SW_SHOW);
            if (WebPids.Count > 0) KeepInFront(WebPids);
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
        Process.Start(new ProcessStartInfo(edge, "--no-first-run --no-default-browser-check --new-window --user-data-dir=\"" + WebProfile + "\" \"" + first + "\"") { UseShellExecute = false, WorkingDirectory = Dir });
        return "";
    }
}
