// IntermixTV: bediening via de instellingenpagina, PowerPoint per dia, toetsen van een presenter en live nieuws.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;

static partial class IntermixTV
{
    // ---------- PowerPoint per dia ----------
    // De pc die omzet (Converteren=ja) maakt van elke dia een afbeelding: "<naam>.dia-01.png", "<naam>.dia-02.png", ...
    // Die gaan als gewone afbeeldingen mee naar de tv's.
    static readonly Regex DiaPng = new Regex(@"^(.*)\.dia-(\d+)\.png$", RegexOptions.IgnoreCase);
    static bool IsDiaPng(string f) { return DiaPng.IsMatch(Path.GetFileName(f)); }

    // { naam -> aantal dia's } uit een map
    static SortedDictionary<string, int> PowerPoints(string dir)
    {
        SortedDictionary<string, int> r = new SortedDictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (string f in Directory.GetFiles(dir, "*.png"))
            {
                Match m = DiaPng.Match(Path.GetFileName(f)); if (!m.Success) continue;
                int n = int.Parse(m.Groups[2].Value), cur;
                r[m.Groups[1].Value] = r.TryGetValue(m.Groups[1].Value, out cur) ? Math.Max(cur, n) : n;
            }
        }
        catch { }
        return r;
    }

    static void ExportSlides(string deck)
    {
        string dir = Path.GetDirectoryName(deck), stem = Path.GetFileNameWithoutExtension(deck);
        string first = Path.Combine(dir, stem + ".dia-01.png");
        if (File.Exists(first) && File.GetLastWriteTimeUtc(first) >= File.GetLastWriteTimeUtc(deck)) return;
        dynamic app = null, pres = null;
        string copy = Path.Combine(Path.GetTempPath(), "IntermixTV-" + Guid.NewGuid().ToString("N") + ".pptx");
        Log("Dia's als afbeelding opslaan: " + Path.GetFileName(deck));
        try
        {
            Type t = Type.GetTypeFromProgID("PowerPoint.Application");
            if (t == null) { Log("PowerPoint is niet geinstalleerd op deze pc, overgeslagen"); return; }
            app = Activator.CreateInstance(t);
            File.Copy(deck, copy, true);
            pres = app.Presentations.Open(copy, -1, 0, 0);
            int n = (int)pres.Slides.Count, written = 0;
            for (int i = 1; i <= n; i++)
            {
                dynamic sl = pres.Slides.Item(i);
                bool hidden = false; try { hidden = (int)sl.SlideShowTransition.Hidden == -1; } catch { }
                if (hidden) continue; // verborgen dia's niet tonen
                written++;
                string to = Path.Combine(dir, stem + ".dia-" + written.ToString("00") + ".png"), tmp = Path.Combine(Path.GetTempPath(), "IntermixTV-dia-" + Guid.NewGuid().ToString("N") + ".png");
                sl.Export(tmp, "PNG", 1920, 1080);
                File.Copy(tmp, to + ".kopie", true); File.Delete(tmp);
                if (File.Exists(to)) File.Delete(to);
                File.Move(to + ".kopie", to);
            }
            // overgebleven dia's van een vorige, langere versie weghalen
            foreach (string f in Directory.GetFiles(dir, stem + ".dia-*.png"))
            {
                Match m = DiaPng.Match(Path.GetFileName(f));
                if (m.Success && m.Groups[1].Value.Equals(stem, StringComparison.OrdinalIgnoreCase) && int.Parse(m.Groups[2].Value) > written) File.Delete(f);
            }
            Log(written + " dia's opgeslagen van " + Path.GetFileName(deck));
        }
        catch (Exception ex) { Log("Dia's opslaan mislukt voor " + Path.GetFileName(deck) + ": " + ex.Message); }
        finally
        {
            try { if (pres != null) pres.Close(); } catch { }
            try { if (app != null && (int)app.Presentations.Count == 0) app.Quit(); } catch { }
            if (pres != null) Marshal.FinalReleaseComObject(pres);
            if (app != null) Marshal.FinalReleaseComObject(app);
            try { File.Delete(copy); } catch { }
        }
    }

    // Alle mappen waar presentaties in kunnen staan: de gedeelde map en elke tv-map
    static IEnumerable<string> AllContentDirs()
    {
        string bron = Get("Bron", "");
        if (bron.Length == 0) yield break;
        yield return bron;
        string per = Path.Combine(bron, PerTvFolder);
        string[] dirs = new string[0];
        try { if (Directory.Exists(per)) dirs = Directory.GetDirectories(per); } catch { }
        foreach (string d in dirs) yield return d;
    }

    // ---------- Wat speelt er als niemand de pc gebruikt ----------
    // Schermbeveiliging = alles | mappen | powerpoint | bestand
    static string ScreenMode()
    {
        string m = Get("Schermbeveiliging", "").ToLowerInvariant();
        if (m == "mappen" || m == "powerpoint" || m == "bestand" || m == "alles") return m;
        return Get("Afspelen", "").Length > 0 ? "bestand" : "alles";
    }

    static bool Presenting { get { return Get("Presenteren", "").Length > 0; } }

    static void StartPresenting(string deck)
    {
        SetIni("Presenteren", deck);
        Log("Presenteren: " + deck);
        if (Playing) ReloadRequested = true; else PlayNow();
    }

    static void StopPresenting()
    {
        if (!Presenting) return;
        SetIni("Presenteren", "");
        Log("Presenteren gestopt");
        StopRequested = true;
    }

    // ---------- Toetsen van een presenter ----------
    // Pijltjes, PageUp/PageDown en spatie bladeren door de dia's en stoppen de presentatie niet.
    // Esc stopt altijd. Tijdens Presenteren stopt alleen Esc de presentatie.
    const int WH_KEYBOARD_LL = 13, WM_KEYDOWN = 0x100, WM_SYSKEYDOWN = 0x104;
    [StructLayout(LayoutKind.Sequential)] struct KBDLLHOOKSTRUCT { public uint vkCode, scanCode, flags, time; public IntPtr extra; }
    delegate IntPtr HookProc(int code, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll", SetLastError = true)] static extern IntPtr SetWindowsHookEx(int id, HookProc fn, IntPtr mod, uint thread);
    [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr h, int code, IntPtr wParam, IntPtr lParam);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr GetModuleHandle(string name);
    static HookProc keyHook; // vasthouden, anders ruimt .NET hem op
    static volatile uint lastNavKey;

    static readonly HashSet<uint> NavKeys = new HashSet<uint> { 0x21, 0x22, 0x25, 0x26, 0x27, 0x28, 0x20, 0x0D, 0x08, 0x24, 0x23, 0xBE, 0x42, 0x74 };
    // PageUp, PageDown, links, omhoog, rechts, omlaag, spatie, Enter, Backspace, Home, End, punt, B, F5 (knoppen op presenters)

    static void InstallKeyHook()
    {
        keyHook = delegate (int code, IntPtr wParam, IntPtr lParam)
        {
            if (code >= 0 && Playing)
            {
                KBDLLHOOKSTRUCT k = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));
                if (NavKeys.Contains(k.vkCode)) lastNavKey = k.time;
                else if (k.vkCode == 0x1B && ((int)wParam == WM_KEYDOWN || (int)wParam == WM_SYSKEYDOWN))
                {
                    if (Presenting) StopPresenting(); else StopRequested = true;
                }
            }
            return CallNextHookEx(IntPtr.Zero, code, wParam, lParam);
        };
        if (SetWindowsHookEx(WH_KEYBOARD_LL, keyHook, GetModuleHandle(null), 0) == IntPtr.Zero)
            Log("Toetsen van een presenter worden niet herkend (hook mislukt: " + Marshal.GetLastWin32Error() + ")");
    }

    // Was de laatste invoer alleen een bladertoets?
    static bool LastInputWasNavKey()
    {
        uint li = LastInput(), nk = lastNavKey;
        return nk != 0 && unchecked(li - nk) < 200;
    }

    // ---------- Live nieuws (NOS) ----------
    static bool FetchNews()
    {
        try
        {
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(Get("NieuwsFeed", "https://feeds.nos.nl/nosnieuwsalgemeen"));
            req.UserAgent = "IntermixTV/1.0 github.com/milannetjuh/intermix-screens";
            req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            req.Timeout = 20000;
            XmlDocument x = new XmlDocument { XmlResolver = null };
            using (HttpWebResponse res = (HttpWebResponse)req.GetResponse())
            using (Stream st = res.GetResponseStream())
            using (XmlReader xr = XmlReader.Create(st, new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore, XmlResolver = null })) x.Load(xr);
            StringBuilder sb = new StringBuilder("[");
            int n = 0;
            foreach (XmlNode it in x.SelectNodes("//item"))
            {
                if (n >= 8) break;
                string title = Text(it, "title"), desc = StripTags(Text(it, "description")), date = Text(it, "pubDate"), img = "";
                XmlNode enc = it.SelectSingleNode("enclosure");
                if (enc != null && enc.Attributes["url"] != null && (enc.Attributes["type"] == null || enc.Attributes["type"].Value.StartsWith("image"))) img = enc.Attributes["url"].Value;
                if (title.Length == 0) continue;
                if (desc.Length > 220) desc = desc.Substring(0, 217).TrimEnd() + "…";
                sb.Append((n++ > 0 ? "," : "") + "{\"titel\":" + JsString(title) + ",\"tekst\":" + JsString(desc) + ",\"datum\":" + JsString(date) + ",\"foto\":" + JsString(img) + "}");
            }
            sb.Append("]");
            if (n == 0) throw new Exception("geen berichten in de feed");
            File.WriteAllText(Path.Combine(Dir, "nieuws.js"), "window.NEWS = " + sb + ";\nwindow.NEWS_SOURCE = " + JsString(Get("NieuwsBron", "NOS")) + ";\n", Encoding.UTF8);
            return true;
        }
        catch (Exception ex) { Log("Nieuws ophalen mislukt (het laatste nieuws blijft staan): " + ex.Message); return false; }
    }
    static string Text(XmlNode n, string child) { XmlNode c = n.SelectSingleNode(child); return c == null ? "" : WebUtility.HtmlDecode(c.InnerText ?? "").Trim(); }
    static string StripTags(string s) { return Regex.Replace(Regex.Replace(s ?? "", "<[^>]+>", " "), @"\s+", " ").Trim(); }

    // ---------- Instellingenpagina: status en acties ----------
    static readonly string[] SettingKeys = { "WachtMinuten", "Geluid", "NietTijdensVolledigScherm", "SecondenPerAfbeelding", "SecondenPerDia", "Converteren",
                                             "Bijwerken", "Schermbeveiliging", "SchermMappen", "SchermPowerPoint", "Afspelen", "WelkomSeconden", "Nieuws" };

    static string StatusJson()
    {
        StringBuilder sb = new StringBuilder("{");
        Action<string, string> add = (k, v) => sb.Append((sb.Length > 1 ? "," : "") + JsString(k) + ":" + v);
        add("tv", JsString(Environment.MachineName));
        add("status", JsString(Presenting ? "Presenteert " + Get("Presenteren", "") : StatusText()));
        add("speelt", Playing ? "true" : "false");
        add("presenteert", JsString(Get("Presenteren", "")));
        DateTime p = PausedUntil();
        add("pauze", JsString(p > DateTime.Now ? (p >= DateTime.Today.AddDays(1) ? "rest van de dag" : p.ToString("HH:mm")) : ""));
        add("bezoeker", JsString(Get("Bezoeker", "")));
        add("bron", JsString(Get("Bron", "")));
        add("inhoud", JsString(ContentDir()));
        add("versie", JsString(File.GetLastWriteTime(Path.Combine(Dir, "IntermixTV.exe")).ToString("d MMMM yyyy, HH:mm", new System.Globalization.CultureInfo("nl-NL"))));
        add("map", JsString(Dir));
        add("powerpointPc", Type.GetTypeFromProgID("PowerPoint.Application") != null ? "true" : "false");
        sb.Append(",\"instellingen\":{");
        sb.Append(string.Join(",", SettingKeys.Select(k => JsString(k) + ":" + JsString(Get(k, "")))));
        sb.Append(",\"Schermbeveiliging\":" + JsString(ScreenMode()) + "}");
        // Mappen uit de dia's die deze tv heeft
        string mappen = "[]";
        try
        {
            string dj = Path.Combine(MediaDir, SlidesFile);
            if (File.Exists(dj))
            {
                string t = File.ReadAllText(dj, Encoding.UTF8);
                Match m = Regex.Match(t, "\"mappen\"\\s*:\\s*\\[");
                if (m.Success) mappen = BalancedArray(t, m.Index + m.Length - 1) ?? "[]";
            }
        }
        catch { }
        sb.Append(",\"mappen\":" + mappen);
        sb.Append(",\"powerpoints\":[" + string.Join(",", PowerPoints(MediaDir).Select(kv => "{\"naam\":" + JsString(kv.Key) + ",\"aantal\":" + kv.Value + "}")) + "]");
        sb.Append(",\"bestanden\":[" + string.Join(",", MediaFiles().Where(f => !IsDiaPng(f)).Select(JsString)) + "]");
        sb.Append("}");
        return sb.ToString();
    }

    static string DoAction(Dictionary<string, string> qs)
    {
        string doe, arg; qs.TryGetValue("doe", out doe); qs.TryGetValue("naam", out arg); doe = doe ?? ""; arg = arg ?? "";
        switch (doe)
        {
            case "nu": if (Presenting) SetIni("Presenteren", ""); if (Playing) ReloadRequested = true; else PlayNow(); return "";
            case "stop": if (Presenting) SetIni("Presenteren", ""); StopRequested = true; return "";
            case "pauze":
                string min; qs.TryGetValue("minuten", out min);
                int mm; PauseUntil(min == "dag" || !int.TryParse(min, out mm) ? DateTime.Today.AddDays(1) : DateTime.Now.AddMinutes(Math.Max(5, Math.Min(600, mm)))); return "";
            case "hervat": Resume(); return "";
            case "bezoeker": SetVisitor(arg); return "";
            case "presenteer":
                if (!PowerPoints(MediaDir).ContainsKey(arg)) return "Deze PowerPoint staat (nog) niet op deze tv.";
                StartPresenting(arg); return "";
            case "presenteerstop": StopPresenting(); return "";
            case "logboek": OpenPath(LogPath); return "";
            case "map": { string b = Get("Bron", ""); if (b.Length > 0) OpenPath(b); return ""; }
            case "editor": OpenEditor(); return "";
            case "omzetten": ConvertNow = true; return "";
        }
        return "Onbekende actie";
    }

    static volatile bool ConvertNow;

    // Het JSON-array dat op positie start begint ("[ ... ]"), met geneste haken en tekst tussen aanhalingstekens
    static string BalancedArray(string t, int start)
    {
        int depth = 0; bool str = false;
        for (int i = start; i < t.Length; i++)
        {
            char c = t[i];
            if (str) { if (c == '\\') i++; else if (c == '"') str = false; continue; }
            if (c == '"') str = true;
            else if (c == '[' || c == '{') depth++;
            else if ((c == ']' || c == '}') && --depth == 0) return t.Substring(start, i - start + 1);
        }
        return null;
    }

    // Eenvoudige JSON-objecten met tekstwaarden: {"Sleutel":"waarde",...}
    static string SaveSettings(string body)
    {
        int n = 0;
        foreach (Match m in Regex.Matches(body ?? "", "\"([A-Za-z]+)\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\""))
        {
            string k = m.Groups[1].Value, v = Regex.Unescape(m.Groups[2].Value).Replace("\r", " ").Replace("\n", " ").Trim();
            if (!SettingKeys.Contains(k)) continue;
            if (k == "WachtMinuten") { int i; if (!int.TryParse(v, out i)) continue; v = Math.Max(1, Math.Min(240, i)).ToString(); }
            if ((k == "SecondenPerAfbeelding" || k == "SecondenPerDia" || k == "WelkomSeconden")) { int i; if (!int.TryParse(v, out i)) continue; v = Math.Max(3, Math.Min(600, i)).ToString(); }
            if (Get(k, "") == v) continue;
            SetIni(k, v); n++;
        }
        if (n > 0) { Log(n + " instelling(en) gewijzigd via de instellingenpagina"); ReloadRequested = true; }
        return n.ToString();
    }

    static void OpenSettingsPage()
    {
        string edge = FindEdge();
        string url = "http://127.0.0.1:" + Port + "/instellingen.html?t=" + Token;
        Log("Instellingen geopend: " + url);
        if (edge == null) { OpenPath(url); return; }
        string profile = Path.Combine(Dir, "edge-editor");
        Process.Start(new ProcessStartInfo(edge, "--app=\"" + url + "\" --window-size=1180,860 --no-first-run --user-data-dir=\"" + profile + "\"") { UseShellExecute = false, WorkingDirectory = Dir });
    }
}
