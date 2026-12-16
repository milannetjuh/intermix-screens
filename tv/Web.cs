// Webpagina's en vergrendelen.
// - Webpagina's "live" staan als frame in de dia. Websites weigeren dat meestal (X-Frame-Options of
//   Content-Security-Policy frame-ancestors). Daarom start de speler met een debugpoort en haalt FrameGuard
//   die weigering uit het antwoord van de site, alleen voor pagina's binnen een frame van de speler. Ook zet
//   FrameGuard bovenin die pagina's een script dat cookiemeldingen verbergt (zonder iets te accepteren).
// - Webpagina's met weergave "beeld" draaien in een onzichtbare Edge (zonder venster, eigen profiel dat cookies en inlogs bewaart).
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

    // Elke zoveel seconden de pagina opnieuw laden (0 = niet), uit de titel van de speler
    static volatile int WebRefresh;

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
            DateTime reloaded = DateTime.Now;
            while (WebRun == run && WebShown == url)
            {
                DateTime next = DateTime.Now.AddMilliseconds(1000);
                int every = WebRefresh;
                if (every > 0 && (DateTime.Now - reloaded).TotalSeconds >= every)
                {
                    reloaded = DateTime.Now;
                    Cdp(ws, "Page.reload", "{\"ignoreCache\":true}");
                    Thread.Sleep(2500);   // tijdens het laden geen (leeg) beeld maken: het vorige blijft staan
                    continue;
                }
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
            Match m = Regex.Match(sb.ToString(), @"IXWEB\|(https?://[^|\s]+)\|(\d*)");
            if (m.Success) { want = m.Groups[1].Value; int r; WebRefresh = int.TryParse(m.Groups[2].Value, out r) && r >= 10 ? r : 0; }
        }
        if (want != WebShown)
        {
            if (want.Length > 0) WebShow(want); else WebHide();
        }
    }

    // ---------- Live webpagina's: weigering om in een frame te staan weghalen ----------
    static volatile int PlayerPort;

    // Komt bovenin elke pagina die in een dia laadt: verbergt cookiemeldingen (zonder iets te accepteren).
    // Bekende meldingen op naam, en verder elk vastgezet blok over cookies, met de donkere laag erachter.
    // Ook de schuifbalk en het reCAPTCHA-merkje, die horen niet op een tv.
    // Daarnaast: krijgt de pagina van de dia {ixScroll: snelheid}, dan scrolt hij langzaam naar beneden,
    // wacht onderaan, glijdt terug naar boven en begint opnieuw (per beeldje, dus even vloeiend als het scherm).
    const string HideCookiesJs = @"<script>(function(){try{
var css='#CybotCookiebotDialog,#CybotCookiebotDialogBodyUnderlay,#onetrust-consent-sdk,.cc-window,.cc-banner,#cookie-law-info-bar,.cky-consent-container,.cky-overlay,#cmplz-cookiebanner-container,.cmplz-cookiebanner,#cookie-notice,#BorlabsCookieBox,.qc-cmp2-container,#didomi-host,#usercentrics-root,#iubenda-cs-banner,#truste-consent-track,.osano-cm-window,.klaro,#moove_gdpr_cookie_info_bar,#cookiescript_injected,#cookie-banner,.cookie-banner,#cookieConsent,.cookie-consent,.cookie_notification,.grecaptcha-badge{display:none!important}html{scrollbar-width:none!important}html::-webkit-scrollbar,body::-webkit-scrollbar{display:none!important}';
var st=document.createElement('style');st.textContent=css;(document.head||document.documentElement).appendChild(st);
var re=/cookie/i,t0=Date.now();
function hide(e){e.style.setProperty('display','none','important');}
function sweep(){if(!document.body)return;var all=document.body.querySelectorAll('*'),vw=innerWidth,vh=innerHeight;
for(var i=0;i<all.length;i++){var e=all[i];if(e.offsetParent===null&&getComputedStyle(e).position!=='fixed')continue;var cs=getComputedStyle(e);if(cs.position!=='fixed'&&cs.position!=='sticky')continue;
var r=e.getBoundingClientRect();if(r.height<30||r.width<120)continue;var tx=(e.innerText||'').slice(0,3000);
if(re.test(tx)&&tx.length<3000){hide(e);continue;}
if(!tx.trim()&&r.width>=vw*0.9&&r.height>=vh*0.9&&cs.pointerEvents!=='none'){var bg=cs.backgroundColor;if(/rgba\(.+,\s*0?\.\d+\)/.test(bg))hide(e);}}
if(Date.now()-t0<20000)setTimeout(sweep,1000);}
document.addEventListener('DOMContentLoaded',function(){setTimeout(sweep,300);});
var sp=0,el=null,pos=0,last=0,phase='wait',until=0,from=0,t0=0;
function scroller(){var se=document.scrollingElement||document.documentElement;if(se.scrollHeight>innerHeight+50)return se;var best=null,bh=0,all=document.body?document.body.querySelectorAll('*'):[];
for(var i=0;i<all.length;i++){var e=all[i];if(e.scrollHeight>e.clientHeight+100&&e.clientHeight>innerHeight*0.5){var o=getComputedStyle(e).overflowY;if((o=='auto'||o=='scroll')&&e.scrollHeight>bh){bh=e.scrollHeight;best=e;}}}return best||se;}
function step(t){var dt=last?Math.min(0.1,(t-last)/1000):0;last=t;if(!el)el=scroller();var max=Math.max(0,el.scrollHeight-el.clientHeight);
if(phase=='wait'){if(t>=until)phase='down';}
else if(phase=='down'){pos+=sp*dt;if(pos>=max){pos=max;phase='bottom';until=t+3000;}}
else if(phase=='bottom'){if(t>=until){phase='up';from=pos;t0=t;}}
else if(phase=='up'){var k=Math.min(1,(t-t0)/1800),q=k<.5?2*k*k:1-Math.pow(-2*k+2,2)/2;pos=from*(1-q);if(k>=1){phase='wait';until=t+2500;el=null;}}
if(el)el.scrollTop=pos;requestAnimationFrame(step);}
addEventListener('message',function(ev){var d=ev.data;if(!d||typeof d.ixScroll!=='number'||sp||d.ixScroll<=0)return;sp=d.ixScroll;
var de=document.documentElement,b=document.body;de.style.setProperty('scroll-behavior','auto','important');if(b)b.style.setProperty('scroll-behavior','auto','important');
[de,b].forEach(function(x){if(x&&getComputedStyle(x).overflowY=='hidden')x.style.setProperty('overflow-y','auto','important');});
until=performance.now()+2000;requestAnimationFrame(step);});
}catch(e){}})();</script>";

    static byte[] InjectAfterHead(byte[] html, string add)
    {
        byte[] a = Encoding.ASCII.GetBytes(add);
        int at = 0;
        for (int i = 0; i + 5 < html.Length && i < 200000; i++)
        {
            if (html[i] == '<' && (html[i + 1] | 32) == 'h' && (html[i + 2] | 32) == 'e' && (html[i + 3] | 32) == 'a' && (html[i + 4] | 32) == 'd' && (html[i + 5] == '>' || html[i + 5] == ' '))
            { int j = Array.IndexOf(html, (byte)'>', i); if (j > 0) at = j + 1; break; }
        }
        byte[] r = new byte[html.Length + a.Length];
        Buffer.BlockCopy(html, 0, r, 0, at); Buffer.BlockCopy(a, 0, r, at, a.Length); Buffer.BlockCopy(html, at, r, at + a.Length, html.Length - at);
        return r;
    }

    static void FrameGuardStart(int port)
    {
        Thread t = new Thread(() => { while (PlayerPort == port) { try { FrameGuard(port); } catch (Exception ex) { if (PlayerPort == port) Log("Live webpagina's: " + ex.GetBaseException().Message); } Thread.Sleep(1000); } }) { IsBackground = true };
        t.Start();
    }

    // Leest hele berichten; een lezing die nog loopt blijft bewaard voor de volgende aanroep
    class WsReader
    {
        readonly ClientWebSocket c; readonly byte[] buf = new byte[65536]; readonly MemoryStream all = new MemoryStream();
        System.Threading.Tasks.Task<WebSocketReceiveResult> pending;
        public WsReader(ClientWebSocket c) { this.c = c; }
        public string Next(int timeoutMs)
        {
            DateTime end = DateTime.Now.AddMilliseconds(timeoutMs);
            while (true)
            {
                if (pending == null) pending = c.ReceiveAsync(new ArraySegment<byte>(buf), CancellationToken.None);
                int left = (int)(end - DateTime.Now).TotalMilliseconds;
                if (left <= 0 || !pending.Wait(left)) return "";   // niets binnen: later verder
                var r = pending.Result; pending = null;
                if (r.MessageType == WebSocketMessageType.Close) throw new Exception("verbinding met de speler gesloten");
                all.Write(buf, 0, r.Count);
                if (r.EndOfMessage) { string t = Encoding.UTF8.GetString(all.ToArray()); all.SetLength(0); return t; }
            }
        }
    }

    static void WsSend(ClientWebSocket c, string json)
    {
        byte[] b = Encoding.UTF8.GetBytes(json);
        if (!c.SendAsync(new ArraySegment<byte>(b), WebSocketMessageType.Text, true, CancellationToken.None).Wait(5000)) throw new Exception("versturen naar de speler mislukt");
    }

    static void FrameGuard(int port)
    {
        // Het tabblad van de speler (player.html)
        string ws = null;
        foreach (Match m in Regex.Matches(HttpGet("http://127.0.0.1:" + port + "/json/list", 1500), "\\{[^{}]*\\}"))
        {
            if (!Regex.IsMatch(m.Value, "\"type\"\\s*:\\s*\"page\"") || m.Value.IndexOf("player.html", StringComparison.OrdinalIgnoreCase) < 0) continue;
            Match w = Regex.Match(m.Value, "\"webSocketDebuggerUrl\"\\s*:\\s*\"([^\"]+)\"");
            if (w.Success) { ws = w.Groups[1].Value; break; }
        }
        if (ws == null) return;
        var json = new System.Web.Script.Serialization.JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        using (ClientWebSocket c = new ClientWebSocket())
        {
            if (!c.ConnectAsync(new Uri(ws), CancellationToken.None).Wait(3000)) return;
            int id = 0; WsReader rd = new WsReader(c);
            WsSend(c, "{\"id\":" + (++id) + ",\"method\":\"Fetch.enable\",\"params\":{\"patterns\":[{\"urlPattern\":\"http*\",\"resourceType\":\"Document\",\"requestStage\":\"Response\"}]}}");
            Queue<Dictionary<string, object>> paused = new Queue<Dictionary<string, object>>();
            while (PlayerPort == port)
            {
                if (paused.Count == 0)
                {
                    string text = rd.Next(2000);
                    if (text.Length == 0 || text.IndexOf("\"Fetch.requestPaused\"", StringComparison.Ordinal) < 0) continue;
                    paused.Enqueue((Dictionary<string, object>)((Dictionary<string, object>)json.DeserializeObject(text))["params"]);
                    continue;
                }
                var p = paused.Dequeue();
                string rid = (string)p["requestId"];
                object st; int status = p.TryGetValue("responseStatusCode", out st) && st != null ? Convert.ToInt32(st) : 0;
                object hs; var headers = p.TryGetValue("responseHeaders", out hs) && hs != null ? ((object[])hs).Cast<Dictionary<string, object>>().ToList() : new List<Dictionary<string, object>>();
                bool html = headers.Any(h => ((string)h["name"]).Equals("Content-Type", StringComparison.OrdinalIgnoreCase) && ((string)h["value"]).IndexOf("html", StringComparison.OrdinalIgnoreCase) >= 0);
                if (status < 200 || status >= 300 || !html)
                {
                    WsSend(c, "{\"id\":" + (++id) + ",\"method\":\"Fetch.continueRequest\",\"params\":{\"requestId\":" + JsString(rid) + "}}");
                    continue;
                }
                // Inhoud ophalen (andere meldingen die intussen binnenkomen wachten in de rij)
                int bodyId = ++id;
                WsSend(c, "{\"id\":" + bodyId + ",\"method\":\"Fetch.getResponseBody\",\"params\":{\"requestId\":" + JsString(rid) + "}}");
                Dictionary<string, object> body = null;
                DateTime until = DateTime.Now.AddSeconds(15);
                while (body == null && DateTime.Now < until)
                {
                    string text = rd.Next(2000);
                    if (text.Length == 0) continue;
                    var msg = (Dictionary<string, object>)json.DeserializeObject(text);
                    object mid; object method;
                    if (msg.TryGetValue("id", out mid) && Convert.ToInt32(mid) == bodyId) { object r; body = msg.TryGetValue("result", out r) && r != null ? (Dictionary<string, object>)r : new Dictionary<string, object>(); }
                    else if (msg.TryGetValue("method", out method) && (string)method == "Fetch.requestPaused") paused.Enqueue((Dictionary<string, object>)msg["params"]);
                }
                if (body == null || !body.ContainsKey("body"))
                {
                    WsSend(c, "{\"id\":" + (++id) + ",\"method\":\"Fetch.continueRequest\",\"params\":{\"requestId\":" + JsString(rid) + "}}");
                    continue;
                }
                byte[] raw = (bool)body["base64Encoded"] ? Convert.FromBase64String((string)body["body"]) : Encoding.UTF8.GetBytes((string)body["body"]);
                string data = Convert.ToBase64String(InjectAfterHead(raw, HideCookiesJs));
                var keep = new List<object>();
                foreach (var h in headers)
                {
                    string n = (string)h["name"], v = (string)h["value"];
                    // Weigering om in een frame te staan eruit, en de CSP helemaal (anders mag het script hierboven niet draaien)
                    if (Regex.IsMatch(n, "^(x-frame-options|content-encoding|content-length|content-security-policy)$", RegexOptions.IgnoreCase)) continue;
                    keep.Add(new Dictionary<string, object> { { "name", n }, { "value", v } });
                }
                WsSend(c, json.Serialize(new Dictionary<string, object> {
                    { "id", ++id }, { "method", "Fetch.fulfillRequest" },
                    { "params", new Dictionary<string, object> { { "requestId", rid }, { "responseCode", status }, { "responseHeaders", keep }, { "body", data } } } }));
            }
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
