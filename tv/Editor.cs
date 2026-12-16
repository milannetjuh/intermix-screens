// IntermixTV: weer ophalen en de kleine webserver voor de dia-editor.
// De server luistert alleen op deze pc (127.0.0.1) en vraagt een geheime sleutel bij elke opdracht,
// zodat websites in een browser er niets mee kunnen.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

static partial class IntermixTV
{
    // ---------- Weer (MET Norway, gratis met bronvermelding) ----------
    static bool FetchWeather()
    {
        string place = Get("WeerPlaats", "Sliedrecht");
        string lat = Get("WeerLat", "51.8217"), lon = Get("WeerLon", "4.7736");
        try
        {
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create("https://api.met.no/weatherapi/locationforecast/2.0/compact?lat=" + lat + "&lon=" + lon);
            req.UserAgent = "IntermixTV/1.0 github.com/milannetjuh/intermix-screens";
            req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            req.Timeout = 20000;
            string json;
            using (HttpWebResponse res = (HttpWebResponse)req.GetResponse())
            using (StreamReader r = new StreamReader(res.GetResponseStream(), Encoding.UTF8)) json = r.ReadToEnd().Trim();
            if (!json.StartsWith("{")) throw new Exception("onverwacht antwoord");
            File.WriteAllText(Path.Combine(Dir, "weer.json"), json, Encoding.UTF8);
            File.WriteAllText(Path.Combine(Dir, "weer.js"), "window.WEATHER = " + json + ";\nwindow.WEATHER_PLACE = " + JsString(place) + ";\n", Encoding.UTF8);
            return true;
        }
        catch (Exception ex) { Log("Weer ophalen mislukt (het laatst opgehaalde weer blijft staan): " + ex.Message); return false; }
    }

    // ---------- Editor-server ----------
    static readonly string Token = Guid.NewGuid().ToString("N");
    static int Port;

    static void StartServer()
    {
        try
        {
            TcpListener l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            Port = ((IPEndPoint)l.LocalEndpoint).Port;
            Thread t = new Thread(delegate ()
            {
                while (true)
                {
                    try { TcpClient c = l.AcceptTcpClient(); ThreadPool.QueueUserWorkItem(delegate { Handle(c); }); }
                    catch (Exception ex) { Log("Editor-server: " + ex.Message); Thread.Sleep(1000); }
                }
            });
            t.IsBackground = true; t.Start();
        }
        catch (Exception ex) { Log("Editor-server kon niet starten: " + ex.Message); }
    }

    static void OpenEditor()
    {
        string edge = FindEdge();
        string url = "http://127.0.0.1:" + Port + "/editor.html?t=" + Token;
        Log("Editor geopend: " + url);
        if (edge == null) { OpenPath(url); return; }
        string profile = Path.Combine(Dir, "edge-editor");
        Process.Start(new ProcessStartInfo(edge, "--app=\"" + url + "\" --window-size=1600,1000 --no-first-run --user-data-dir=\"" + profile + "\"") { UseShellExecute = false, WorkingDirectory = Dir });
    }

    static readonly Dictionary<string, string> Mime = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { ".html", "text/html; charset=utf-8" }, { ".js", "text/javascript; charset=utf-8" }, { ".json", "application/json; charset=utf-8" },
        { ".png", "image/png" }, { ".jpg", "image/jpeg" }, { ".jpeg", "image/jpeg" }, { ".webp", "image/webp" }, { ".svg", "image/svg+xml" },
        { ".mp4", "video/mp4" }, { ".webm", "video/webm" }, { ".otf", "font/otf" }, { ".ttf", "font/ttf" }, { ".woff2", "font/woff2" }
    };

    static void Handle(TcpClient c)
    {
        using (c)
        {
            try
            {
                NetworkStream s = c.GetStream();
                s.ReadTimeout = 30000;
                // Kop van het verzoek lezen
                List<byte> head = new List<byte>();
                while (true)
                {
                    int b = s.ReadByte(); if (b < 0) return;
                    head.Add((byte)b);
                    int n = head.Count;
                    if (n >= 4 && head[n - 4] == 13 && head[n - 3] == 10 && head[n - 2] == 13 && head[n - 1] == 10) break;
                    if (n > 32768) return;
                }
                string[] lines = Encoding.ASCII.GetString(head.ToArray()).Split(new[] { "\r\n" }, StringSplitOptions.None);
                string[] first = lines[0].Split(' ');
                if (first.Length < 2) return;
                string method = first[0], target = first[1];
                Dictionary<string, string> hdr = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (string ln in lines.Skip(1)) { int i = ln.IndexOf(':'); if (i > 0) hdr[ln.Substring(0, i).Trim()] = ln.Substring(i + 1).Trim(); }
                string path = target, query = "";
                int q = target.IndexOf('?'); if (q >= 0) { path = target.Substring(0, q); query = target.Substring(q + 1); }
                path = Uri.UnescapeDataString(path);
                Dictionary<string, string> qs = new Dictionary<string, string>();
                foreach (string kv in query.Split('&')) { int e = kv.IndexOf('='); if (e > 0) qs[kv.Substring(0, e)] = Uri.UnescapeDataString(kv.Substring(e + 1).Replace('+', ' ')); }
                long len = 0; string cl; if (hdr.TryGetValue("Content-Length", out cl)) long.TryParse(cl, out len);

                // Alleen verzoeken met de juiste sleutel (behalve losse bestanden zoals lettertypes en logo's)
                string tok; hdr.TryGetValue("X-Token", out tok);
                if (tok == null) qs.TryGetValue("t", out tok);
                bool authed = tok == Token;
                string host; hdr.TryGetValue("Host", out host);
                if (host == null || !(host.StartsWith("127.0.0.1:") || host.StartsWith("localhost:"))) { Send(s, 403, "text/plain", "Niet toegestaan"); return; }

                if (path.StartsWith("/api/"))
                {
                    if (!authed) { Send(s, 403, "text/plain", "Geen toegang"); return; }
                    try { Api(s, method, path, qs, len); }
                    catch (Exception ex)
                    {
                        // Nooit zomaar ophangen: dan ziet de editor alleen "Failed to fetch"
                        Log("Editor-server " + method + " " + path + ": " + ex.GetBaseException().Message);
                        try { Send(s, 500, "text/plain", "De map op de NAS gaf een fout (" + ex.GetBaseException().Message.TrimEnd('.') + "). Probeer het over een paar seconden nog eens."); } catch { }
                    }
                    return;
                }
                if ((path == "/editor.html" || path == "/editor-oud.html" || path == "/instellingen.html") && !authed) { Send(s, 403, "text/plain", "Open dit via het Intermix TV-icoon."); return; }

                string file = null;
                if (path.StartsWith("/fotofeed/"))
                {
                    string name = Path.GetFileName(path.Substring(10)), src = Get("Bron", "");
                    if (src.Length > 0 && name.StartsWith("foto-") && IsMedia(name)) file = Path.Combine(src, FeedFolder, name);
                }
                else if (path.StartsWith("/bron/"))
                {
                    // /bron/<bestand> = gedeelde map, /bron/<tv>/<bestand> = map van die tv
                    string[] parts = path.Substring(6).Split('/');
                    string name = Path.GetFileName(parts[parts.Length - 1]);
                    string src = Get("Bron", "");
                    if (parts.Length == 2 && ValidTvName(parts[0]) && src.Length > 0) src = TvDir(src, parts[0]);
                    else if (parts.Length != 1) src = "";
                    if (src.Length > 0 && IsMedia(name)) file = Path.Combine(src, name);
                }
                else
                {
                    string rel = path.TrimStart('/').Replace('/', '\\');
                    if (rel.Length == 0) rel = "editor.html";
                    if (!rel.Contains("..")) file = Path.Combine(Dir, rel);
                }
                string ext = file == null ? "" : Path.GetExtension(file);
                if (file == null || !File.Exists(file) || !Mime.ContainsKey(ext)) { Send(s, 404, "text/plain", "Niet gevonden"); return; }
                SendFile(s, file, Mime[ext], hdr);
            }
            catch (IOException) { }
            catch (Exception ex) { Log("Editor-server: " + ex.Message); }
        }
    }

    static void Api(NetworkStream s, string method, string path, Dictionary<string, string> qs, long len)
    {
        // Bediening van deze tv: werkt ook als de NAS even niet bereikbaar is
        if (path == "/api/status" && method == "GET") { Send(s, 200, "application/json", StatusJson()); return; }
        if (path == "/api/actie" && method == "POST") { string err = DoAction(qs); Send(s, err.Length == 0 ? 200 : 400, "text/plain", err.Length == 0 ? "ok" : err); return; }
        if (path == "/api/instellingen" && method == "POST") { Send(s, 200, "text/plain", SaveSettings(Encoding.UTF8.GetString(ReadBody(s, len, 64 * 1024)))); return; }

        string bron = Get("Bron", "");
        if (bron.Length == 0 || !Directory.Exists(bron)) { Send(s, 500, "text/plain", "De map met presentaties is niet bereikbaar: " + bron); return; }
        string tv; qs.TryGetValue("tv", out tv); tv = tv ?? "";
        if (tv.Length > 0 && !ValidTvName(tv)) { Send(s, 400, "text/plain", "Ongeldige tv-naam"); return; }
        string src = tv.Length > 0 ? TvDir(bron, tv) : bron;
        if (tv.Length > 0) Directory.CreateDirectory(src);
        string dias = Path.Combine(src, SlidesFile);

        if (path == "/api/info" && method == "GET")
        {
            Send(s, 200, "application/json", "{\"plaats\":" + JsString(Get("WeerPlaats", "Sliedrecht")) + ",\"map\":" + JsString(src) + ",\"deze\":" + JsString(Environment.MachineName) + "}");
        }
        else if (path == "/api/tvs" && method == "GET")
        {
            // Alle tv's met een eigen map, en of die map al eigen inhoud heeft
            string root = Path.Combine(bron, PerTvFolder);
            string[] dirs = Directory.Exists(root) ? Directory.GetDirectories(root) : new string[0];
            Send(s, 200, "application/json", "[" + string.Join(",", dirs.Select(d => Path.GetFileName(d)).Where(ValidTvName).OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                .Select(n => "{\"naam\":" + JsString(n) + ",\"eigen\":" + (HasOwnContent(TvDir(bron, n)) ? "true" : "false") + "}")) + "]");
        }
        else if (path == "/api/dias" && method == "GET")
        {
            Send(s, 200, "application/json", File.Exists(dias) ? File.ReadAllText(dias, Encoding.UTF8) : "{\"versie\":1,\"nieuw\":true,\"dias\":[]}");
        }
        else if (path == "/api/versie" && method == "GET")
        {
            Send(s, 200, "application/json", VersionJson(src, dias));
        }
        else if (path == "/api/geschiedenis" && method == "GET")
        {
            string naam; qs.TryGetValue("bestand", out naam);
            if (string.IsNullOrEmpty(naam)) { Send(s, 200, "application/json", HistoryJson(src)); return; }
            string f = HistoryFile(src, naam);
            if (f == null) Send(s, 404, "text/plain", "Deze versie bestaat niet (meer)");
            else Send(s, 200, "application/json", File.ReadAllText(f, Encoding.UTF8));
        }
        else if (path == "/api/dias" && method == "POST")
        {
            string body = Encoding.UTF8.GetString(ReadBody(s, len, 5 * 1024 * 1024));
            if (!body.Trim().StartsWith("{")) { Send(s, 400, "text/plain", "Ongeldige inhoud"); return; }
            // Heeft iemand anders opgeslagen sinds deze editor de dia's laadde? Dan eerst vragen (niet stilletjes overschrijven)
            string seen, force; qs.TryGetValue("versie", out seen); qs.TryGetValue("forceer", out force);
            if (!string.IsNullOrEmpty(seen) && force != "1" && seen != SlidesVersion(dias)) { Send(s, 409, "application/json", VersionJson(src, dias)); return; }
            KeepFirstVersion(src, dias);
            string tmp = dias + ".nieuw";
            Retry(() => File.WriteAllText(tmp, body, new UTF8Encoding(false)));
            // vorige versie bewaren; lukt dat even niet, dan toch opslaan (de geschiedenis heeft hem ook)
            if (File.Exists(dias)) { try { CopyBytes(dias, Path.Combine(src, "~dias-vorige.json")); } catch (Exception ex) { Log("Vorige versie bewaren mislukt: " + ex.Message); } }
            Retry(() => { if (File.Exists(dias)) File.Delete(dias); File.Move(tmp, dias); });
            RecordSave(src, dias);
            Log("Dia's opgeslagen via de editor door " + Who() + (tv.Length > 0 ? " voor " + tv : ""));
            SyncNow = true;
            Send(s, 200, "application/json", VersionJson(src, dias));
        }
        else if (path == "/api/powerpoints" && method == "GET")
        {
            // PowerPoints in deze map: welke als losse dia's klaarstaan en welke nog omgezet moeten worden
            SortedDictionary<string, int> pp = PowerPoints(src);
            string[] decks = Directory.GetFiles(src, "*.pptx").Select(f => Path.GetFileNameWithoutExtension(f)).Where(n => !n.StartsWith("~$")).ToArray();
            IEnumerable<string> names = pp.Keys.Union(decks, StringComparer.OrdinalIgnoreCase).OrderBy(n => n, StringComparer.OrdinalIgnoreCase);
            Send(s, 200, "application/json", "[" + string.Join(",", names.Select(n => { int c; pp.TryGetValue(n, out c); return "{\"naam\":" + JsString(n) + ",\"aantal\":" + c + ",\"pptx\":" + (decks.Contains(n, StringComparer.OrdinalIgnoreCase) ? "true" : "false") + "}"; })) + "]");
        }
        else if (path == "/api/fotofeed" && method == "GET")
        {
            string fd = Path.Combine(bron, FeedFolder);
            string[] ph = Directory.Exists(fd) ? Directory.GetFiles(fd, "foto-*.jpg").Select(f => Path.GetFileName(f)).ToArray() : new string[0];
            Send(s, 200, "application/json", "[" + string.Join(",", ph.Select(JsString)) + "]");
        }
        else if (path == "/api/bestanden" && method == "GET")
        {
            string[] names = Directory.GetFiles(src).Where(f => IsMedia(f) && !IsDiaPng(f)).Select(f => Path.GetFileName(f)).OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToArray();
            Send(s, 200, "application/json", "[" + string.Join(",", names.Select(JsString)) + "]");
        }
        else if (path == "/api/upload" && method == "POST")
        {
            string name; qs.TryGetValue("naam", out name);
            name = SafeName(name);
            bool deck = Path.GetExtension(name).Equals(".pptx", StringComparison.OrdinalIgnoreCase);
            if (!IsMedia(name) && !deck) { Send(s, 400, "text/plain", "Alleen .jpg, .png, .webp, .mp4, .webm en .pptx zijn toegestaan"); return; }
            string target = Path.Combine(src, name);
            string stem = Path.GetFileNameWithoutExtension(name), ext = Path.GetExtension(name);
            for (int i = 2; File.Exists(target); i++) target = Path.Combine(src, stem + "-" + i + ext);
            string tmp = Path.Combine(src, "~upload-" + Guid.NewGuid().ToString("N") + ext);
            using (FileStream fs = File.Create(tmp)) CopyBody(s, fs, len, 500L * 1024 * 1024);
            File.Move(tmp, target);
            Log("Bestand toegevoegd via de editor: " + Path.GetFileName(target));
            // Een PowerPoint meteen in losse dia's omzetten als deze pc PowerPoint heeft; anders doet de omzet-pc het
            if (deck && Type.GetTypeFromProgID("PowerPoint.Application") != null)
            { string t2 = target; Thread th = new Thread(delegate () { ExportSlides(t2); }); th.IsBackground = true; th.SetApartmentState(ApartmentState.STA); th.Start(); }
            Send(s, 200, "application/json", "{\"naam\":" + JsString(Path.GetFileName(target)) + "}");
        }
        else if (path == "/api/overzicht" && method == "GET")
        {
            Send(s, 200, "application/json", OverviewJson());
        }
        else if (path == "/api/tvbeeld" && method == "GET")
        {
            string naam; qs.TryGetValue("naam", out naam);
            string f = TvImage(naam ?? "");
            if (f == null) Send(s, 404, "text/plain", "Nog geen beeld van deze tv");
            else SendFile(s, f, "image/jpeg", new Dictionary<string, string>());
        }
        else if (path == "/api/vergaderingen" && method == "GET")
        {
            string u; qs.TryGetValue("url", out u); u = IcsUrl(u);
            if (u.Length == 0) { Send(s, 400, "text/plain", "Vul een agenda-link in die begint met https:// of webcal://"); return; }
            try { Send(s, 200, "application/json", MeetingsJson(u)); }
            catch (Exception ex) { Send(s, 400, "text/plain", "Deze agenda kon niet worden gelezen: " + ex.GetBaseException().Message); }
        }
        else if (path == "/api/weer" && method == "GET")
        {
            string w = Path.Combine(Dir, "weer.json");
            Send(s, 200, "application/json", File.Exists(w) ? File.ReadAllText(w, Encoding.UTF8) : "null");
        }
        else Send(s, 404, "text/plain", "Onbekende opdracht");
    }

    static string SafeName(string name)
    {
        name = Path.GetFileName(name ?? "");
        StringBuilder sb = new StringBuilder();
        foreach (char c in name) sb.Append(char.IsLetterOrDigit(c) || c == '.' || c == '-' || c == '_' || c == ' ' ? c : '-');
        string r = sb.ToString().Trim().TrimStart('.', '~');
        return r.Length == 0 ? "bestand" : r;
    }

    // Kopiëren door te lezen en te schrijven: File.Copy laat de NAS zelf kopiëren, en dat weigert hij soms
    // met "De parameter is onjuist". Lezen en schrijven werkt dan wel.
    static void CopyBytesOrStream(string from, string to)
    {
        Retry(() => { using (FileStream a = new FileStream(from, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) using (FileStream b = new FileStream(to, FileMode.Create, FileAccess.Write)) a.CopyTo(b, 1 << 20); });
    }

    static void CopyBytes(string from, string to) { Retry(() => File.WriteAllBytes(to, File.ReadAllBytes(from))); }

    // De NAS kan een bestand heel even vasthouden (bijv. als een tv het net kopieert): een paar keer opnieuw proberen
    static void Retry(Action a)
    {
        for (int i = 0; ; i++)
        {
            try { a(); return; }
            catch (IOException) { if (i >= 4) throw; Thread.Sleep(250 * (i + 1)); }
            catch (UnauthorizedAccessException) { if (i >= 4) throw; Thread.Sleep(250 * (i + 1)); }
        }
    }

    static byte[] ReadBody(Stream s, long len, long max)
    {
        if (len > max) throw new IOException("te groot");
        using (MemoryStream ms = new MemoryStream()) { CopyBody(s, ms, len, max); return ms.ToArray(); }
    }

    static void CopyBody(Stream s, Stream to, long len, long max)
    {
        if (len > max) throw new IOException("te groot");
        byte[] buf = new byte[81920]; long left = len;
        while (left > 0) { int n = s.Read(buf, 0, (int)Math.Min(buf.Length, left)); if (n <= 0) break; to.Write(buf, 0, n); left -= n; }
    }

    static void Send(Stream s, int code, string type, string body)
    {
        byte[] b = Encoding.UTF8.GetBytes(body);
        WriteHead(s, code, type + (type.Contains("charset") ? "" : "; charset=utf-8"), b.Length, null);
        s.Write(b, 0, b.Length);
    }

    static void WriteHead(Stream s, int code, string type, long len, string extra)
    {
        string status = code == 200 ? "OK" : code == 206 ? "Partial Content" : code == 404 ? "Not Found" : code == 403 ? "Forbidden" : code == 400 ? "Bad Request" : "Error";
        string h = "HTTP/1.1 " + code + " " + status + "\r\nContent-Type: " + type + "\r\nContent-Length: " + len +
                   "\r\nCache-Control: no-store\r\nAccept-Ranges: bytes\r\nConnection: close\r\n" + (extra ?? "") + "\r\n";
        byte[] hb = Encoding.ASCII.GetBytes(h);
        s.Write(hb, 0, hb.Length);
    }

    // Bestanden versturen, met ondersteuning voor delen (nodig om in video's te kunnen spoelen)
    static void SendFile(Stream s, string file, string type, Dictionary<string, string> hdr)
    {
        using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
        {
            long size = fs.Length, start = 0, end = size - 1;
            string range; int code = 200; string extra = null;
            if (hdr.TryGetValue("Range", out range) && range.StartsWith("bytes="))
            {
                string[] p = range.Substring(6).Split('-');
                long a, b;
                if (long.TryParse(p[0], out a)) start = a;
                if (p.Length > 1 && long.TryParse(p[1], out b)) end = Math.Min(b, size - 1);
                if (start <= end) { code = 206; extra = "Content-Range: bytes " + start + "-" + end + "/" + size + "\r\n"; }
                else { start = 0; end = size - 1; }
            }
            WriteHead(s, code, type, end - start + 1, extra);
            fs.Seek(start, SeekOrigin.Begin);
            byte[] buf = new byte[81920]; long left = end - start + 1;
            while (left > 0) { int n = fs.Read(buf, 0, (int)Math.Min(buf.Length, left)); if (n <= 0) break; s.Write(buf, 0, n); left -= n; }
        }
    }
}
