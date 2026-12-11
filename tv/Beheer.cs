// Beheer: alleen-editor-pc's, versiegeschiedenis van de dia's, een verhuisde map volgen,
// schermtijden (s nachts en in het weekend uit) en de wachthond die het programma herstart.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

static partial class IntermixTV
{
    // ---------- Alleen de editor (pc's van marketing) ----------
    // Rol=editor in de ini: geen diavoorstelling, geen vergrendelen, geen eigen tv-map. Alleen het icoon, de editor en bijwerken.
    static bool EditorOnly { get { return Get("Rol", "").Equals("editor", StringComparison.OrdinalIgnoreCase); } }

    static void EditorWorker()
    {
        DateTime nextUpdate = DateTime.Now.AddSeconds(20), nextWeather = DateTime.MinValue, nextMove = DateTime.MinValue;
        while (true)
        {
            try
            {
                if (ReloadRequested) { ReloadRequested = false; LoadConfig(); }
                if (DateTime.Now >= nextMove) { nextMove = DateTime.Now.AddMinutes(1); FollowMovedFolder(); }
                if (DateTime.Now >= nextWeather) { nextWeather = DateTime.Now.AddMinutes(FetchWeather() ? 30 : 5); if (GetBool("Nieuws", true)) FetchNews(); }
                if (DateTime.Now >= nextUpdate)
                {
                    nextUpdate = DateTime.Now.AddMinutes(GetInt("BijwerkenElkeMinuten", 10));
                    if (CheckForUpdate()) { RestartAfterUpdate = true; ExitApp(); return; }
                }
                Heartbeat();
            }
            catch (Exception ex) { Log("Fout: " + ex.Message); }
            Thread.Sleep(2000);
        }
    }

    // ---------- Versiegeschiedenis van dias.json ----------
    const string HistoryFolder = "~geschiedenis", InfoFile = "~dias-info.txt";

    static string SlidesVersion(string dias) { return File.Exists(dias) ? File.GetLastWriteTimeUtc(dias).Ticks.ToString() : "0"; }

    static string Who() { return Environment.UserName; }

    // {"versie":..,"wie":..,"pc":..,"tijd":..}: wie het laatst opsloeg
    static string VersionJson(string src, string dias)
    {
        string wie = "", pc = "", tijd = "";
        try
        {
            string info = Path.Combine(src, InfoFile);
            if (File.Exists(info)) { string[] l = File.ReadAllLines(info, Encoding.UTF8); if (l.Length >= 3) { wie = l[0]; pc = l[1]; tijd = l[2]; } }
        }
        catch { }
        return "{\"versie\":" + JsString(SlidesVersion(dias)) + ",\"wie\":" + JsString(wie) + ",\"pc\":" + JsString(pc) + ",\"tijd\":" + JsString(tijd) + "}";
    }

    // Na elke keer opslaan: wie en wanneer, en een kopie in ~geschiedenis (de nieuwste 200 blijven)
    static void RecordSave(string src, string dias)
    {
        try
        {
            DateTime now = DateTime.Now;
            File.WriteAllLines(Path.Combine(src, InfoFile), new[] { Who(), Environment.MachineName, now.ToString("yyyy-MM-ddTHH:mm:ss") }, new UTF8Encoding(false));
            string dir = Path.Combine(src, HistoryFolder);
            Directory.CreateDirectory(dir);
            try { File.SetAttributes(dir, File.GetAttributes(dir) | FileAttributes.Hidden); } catch { }
            string user = Regex.Replace(Who(), "[^A-Za-z0-9._-]", "-");
            File.Copy(dias, Path.Combine(dir, now.ToString("yyyyMMdd-HHmmss") + "_" + user + ".json"), true);
            foreach (string old in Directory.GetFiles(dir, "*.json").OrderByDescending(f => Path.GetFileName(f), StringComparer.Ordinal).Skip(200))
                try { File.Delete(old); } catch { }
        }
        catch (Exception ex) { Log("Geschiedenis bijwerken mislukt: " + ex.Message); }
    }

    // De versie van vóór de eerste keer opslaan met geschiedenis bewaren, zodat ook die terug te zetten is
    static void KeepFirstVersion(string src, string dias)
    {
        try
        {
            string dir = Path.Combine(src, HistoryFolder);
            if (!File.Exists(dias) || (Directory.Exists(dir) && Directory.GetFiles(dir, "*.json").Length > 0)) return;
            Directory.CreateDirectory(dir);
            try { File.SetAttributes(dir, File.GetAttributes(dir) | FileAttributes.Hidden); } catch { }
            File.Copy(dias, Path.Combine(dir, File.GetLastWriteTime(dias).ToString("yyyyMMdd-HHmmss") + "_eerder.json"), true);
        }
        catch { }
    }

    static string HistoryJson(string src)
    {
        string dir = Path.Combine(src, HistoryFolder);
        if (!Directory.Exists(dir)) return "[]";
        List<string> items = new List<string>();
        foreach (string f in Directory.GetFiles(dir, "*.json").OrderByDescending(f => Path.GetFileName(f), StringComparer.Ordinal).Take(200))
        {
            Match m = Regex.Match(Path.GetFileNameWithoutExtension(f), @"^(\d{8})-(\d{6})_(.*)$");
            if (!m.Success) continue;
            DateTime t;
            if (!DateTime.TryParseExact(m.Groups[1].Value + m.Groups[2].Value, "yyyyMMddHHmmss", null, System.Globalization.DateTimeStyles.None, out t)) continue;
            int n = 0;
            try { n = Regex.Matches(File.ReadAllText(f, Encoding.UTF8), "\"type\"\\s*:").Count; } catch { }
            items.Add("{\"bestand\":" + JsString(Path.GetFileName(f)) + ",\"tijd\":" + JsString(t.ToString("yyyy-MM-ddTHH:mm:ss")) + ",\"wie\":" + JsString(m.Groups[3].Value) + ",\"aantal\":" + n + "}");
        }
        return "[" + string.Join(",", items) + "]";
    }

    static string HistoryFile(string src, string name)
    {
        name = Path.GetFileName(name ?? "");
        if (!Regex.IsMatch(name, @"^\d{8}-\d{6}_[A-Za-z0-9._-]+\.json$")) return null;
        string f = Path.Combine(src, HistoryFolder, name);
        return File.Exists(f) ? f : null;
    }

    // ---------- Verhuisde map volgen ----------
    // Staat er in de bronmap een bestand VERHUISD.txt met de nieuwe map, dan gaat deze pc daar voortaan kijken.
    const string MovedFile = "VERHUISD.txt";

    static void FollowMovedFolder()
    {
        string bron = Get("Bron", "");
        if (bron.Length == 0) return;
        try
        {
            string note = Path.Combine(bron, MovedFile);
            if (!File.Exists(note)) return;
            string to = File.ReadAllLines(note, Encoding.UTF8).Select(l => l.Trim().Trim('"')).FirstOrDefault(l => l.Length > 0 && !l.StartsWith("#"));
            if (to == null) return;
            to = to.TrimEnd('\\');
            if (string.Equals(to, bron.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) return;
            if (!Directory.Exists(to)) { Log("Map is verhuisd naar " + to + ", maar die map is (nog) niet bereikbaar"); return; }
            string upd = Get("UpdateMap", "");
            if (upd.Length > 0 && upd.StartsWith(bron.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
                SetIni("UpdateMap", to + upd.Substring(bron.TrimEnd('\\').Length));
            SetIni("Bron", to);
            Log("Map verhuisd: de dia's komen voortaan uit " + to);
            LoadConfig(); SyncNow = true; ReloadRequested = true;
        }
        catch (Exception ex) { Log("Verhuisde map controleren mislukt: " + ex.Message); }
    }

    // ---------- Schermtijden ----------
    // SchermAltijd=ja: altijd aan. Anders alleen tussen SchermVan en SchermTot op de dagen in SchermDagen (1 = maandag ... 7 = zondag).
    static bool AlwaysOn { get { return GetBool("SchermAltijd", false); } }

    static TimeSpan ParseTime(string s, TimeSpan def)
    {
        TimeSpan t;
        return TimeSpan.TryParse((s ?? "").Replace('.', ':'), out t) && t >= TimeSpan.Zero && t < TimeSpan.FromDays(1) ? t : def;
    }
    static TimeSpan ScreenFrom { get { return ParseTime(Get("SchermVan", ""), new TimeSpan(7, 30, 0)); } }
    static TimeSpan ScreenTo { get { return ParseTime(Get("SchermTot", ""), new TimeSpan(18, 0, 0)); } }
    static List<int> ScreenDays
    {
        get
        {
            List<int> d = Get("SchermDagen", "1,2,3,4,5").Split(',').Select(x => { int i; return int.TryParse(x.Trim(), out i) ? i : 0; }).Where(i => i >= 1 && i <= 7).Distinct().ToList();
            return d;
        }
    }
    static int IsoDay(DateTime t) { return t.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)t.DayOfWeek; }

    static bool InScreenTime(DateTime t)
    {
        if (AlwaysOn) return true;
        TimeSpan from = ScreenFrom, to = ScreenTo, now = t.TimeOfDay;
        if (to > from) return ScreenDays.Contains(IsoDay(t)) && now >= from && now < to;
        // Over middernacht heen (bijv. 18:00-02:00): het stuk na middernacht hoort bij de dag ervoor
        if (now >= from) return ScreenDays.Contains(IsoDay(t));
        return now < to && ScreenDays.Contains(IsoDay(t.AddDays(-1)));
    }

    // Wanneer gaat het scherm weer aan? Voor de status ("Uit tot ma 07:30")
    static DateTime NextScreenOn(DateTime t)
    {
        DateTime x = new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0).AddMinutes(1);
        for (int i = 0; i < 8 * 24 * 4; i++, x = x.AddMinutes(15 - x.Minute % 15)) if (InScreenTime(x)) return x;
        return DateTime.MaxValue;
    }

    static string OffText()
    {
        DateTime n = NextScreenOn(DateTime.Now);
        if (n == DateTime.MaxValue) return "Scherm uit (geen schermtijden ingesteld)";
        string[] dag = { "zo", "ma", "di", "wo", "do", "vr", "za" };
        return "Scherm uit tot " + (n.Date == DateTime.Today ? "" : n.Date == DateTime.Today.AddDays(1) ? "morgen " : dag[(int)n.DayOfWeek] + " ") + n.ToString("HH:mm");
    }

    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] static extern void mouse_event(uint flags, int dx, int dy, uint data, UIntPtr extra);
    static volatile bool ScreenOffByUs;
    static uint ScreenOffInput;

    static void ScreenOff()
    {
        ShowCover(true, true);
        PostMessage(new IntPtr(0xFFFF), 0x0112, new IntPtr(0xF170), new IntPtr(2)); // WM_SYSCOMMAND, SC_MONITORPOWER, uit
        Thread.Sleep(1500);
        ScreenOffByUs = true; ScreenOffInput = LastInput(); CoverInput = ScreenOffInput;
    }

    // Het scherm weer aanzetten: een muisbeweging van 0 pixels (telt als invoer, dus alleen vlak vóór het starten)
    static void ScreenOn()
    {
        if (!ScreenOffByUs) return;
        ScreenOffByUs = false;
        mouse_event(0x0001, 0, 0, 0, UIntPtr.Zero);
        Thread.Sleep(800);
    }

    // ---------- Wachthond ----------
    // Elke 5 minuten start Windows "IntermixTV.exe /wachthond". Draait het programma niet (meer), dan start dit het opnieuw.
    // Is het vastgelopen (geen hartslag meer), dan wordt het beëindigd en opnieuw gestart.
    const string WatchdogTask = "IntermixTV wachthond";
    static DateTime lastBeat = DateTime.MinValue;

    static void Heartbeat()
    {
        if ((DateTime.Now - lastBeat).TotalSeconds < 30) return;
        lastBeat = DateTime.Now;
        try { File.WriteAllText(Path.Combine(Dir, "hartslag.txt"), DateTime.Now.ToString("o")); } catch { }
    }

    static List<Process> OtherInstances()
    {
        string me = Path.Combine(Dir, "IntermixTV.exe");
        int self = Process.GetCurrentProcess().Id;
        List<Process> r = new List<Process>();
        foreach (Process p in Process.GetProcessesByName("IntermixTV"))
        {
            if (p.Id == self) continue;
            try { if (string.Equals(p.MainModule.FileName, me, StringComparison.OrdinalIgnoreCase)) r.Add(p); } catch { }
        }
        return r;
    }

    // Geeft true terug als deze aanroep het programma zelf moet starten
    static bool Watchdog()
    {
        if (File.Exists(Path.Combine(Dir, "IntermixTV.nieuw.exe"))) return false;   // midden in een update
        List<Process> others = OtherInstances();
        if (others.Count == 0)
        {
            if (GetBool("Afgesloten", false)) return false;   // bewust afgesloten via het menu
            Log("Wachthond: Intermix TV draaide niet, opnieuw gestart");
            return true;
        }
        DateTime beat = DateTime.MinValue;
        try { beat = DateTime.Parse(File.ReadAllText(Path.Combine(Dir, "hartslag.txt")), null, System.Globalization.DateTimeStyles.RoundtripKind); } catch { }
        bool young = others.All(p => { try { return (DateTime.Now - p.StartTime).TotalMinutes < 15; } catch { return true; } });
        if (young || (DateTime.Now - beat).TotalMinutes < 15) return false;
        Log("Wachthond: Intermix TV reageert al " + (int)(DateTime.Now - beat).TotalMinutes + " minuten niet, wordt opnieuw gestart");
        foreach (Process p in others) { try { p.Kill(); p.WaitForExit(5000); } catch { } }
        foreach (int id in ShowProcesses()) { try { Process.GetProcessById(id).Kill(); } catch { } }
        KillWeb();
        return true;
    }

    static void RegisterWatchdog()
    {
        if (EditorOnly || IsDevFolder()) return;
        ThreadPool.QueueUserWorkItem(_ =>
        {
            try
            {
                string exe = Path.Combine(Dir, "IntermixTV.exe");
                ProcessStartInfo q = new ProcessStartInfo("schtasks.exe", "/query /tn \"" + WatchdogTask + "\" /xml") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
                string xml;
                using (Process p = Process.Start(q)) { xml = p.StandardOutput.ReadToEnd(); p.WaitForExit(10000); }
                if (xml.IndexOf(exe, StringComparison.OrdinalIgnoreCase) >= 0) return;
                ProcessStartInfo c = new ProcessStartInfo("schtasks.exe", "/create /f /sc minute /mo 5 /tn \"" + WatchdogTask + "\" /tr \"\\\"" + exe + "\\\" /wachthond\"")
                { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
                using (Process p = Process.Start(c)) { string err = p.StandardError.ReadToEnd(); p.WaitForExit(10000); Log(p.ExitCode == 0 ? "Wachthond ingesteld (elke 5 minuten)" : "Wachthond instellen mislukt: " + err.Trim()); }
            }
            catch (Exception ex) { Log("Wachthond instellen mislukt: " + ex.Message); }
        });
    }

    // Een vastgelopen speler (Edge reageert niet meer): na 30 seconden opnieuw starten
    [DllImport("user32.dll")] static extern bool IsHungAppWindow(IntPtr h);
    static int hungChecks;
    static bool PlayerHung(List<int> pids)
    {
        IntPtr h = FindShowWindow(pids);
        if (h != IntPtr.Zero && IsHungAppWindow(h)) hungChecks++; else hungChecks = 0;
        return hungChecks >= 15;
    }
}
