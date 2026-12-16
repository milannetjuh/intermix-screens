// IntermixTV: speelt de TV-presentatie af als een soort screensaver.
// - Kopieert de video's/afbeeldingen uit de bronmap (lokaal of netwerk) naar een lokale cache.
// - Start na X minuten zonder muis/toetsenbord Edge in kioskmodus met player.html.
// - Sluit de presentatie zodra iemand de muis of het toetsenbord gebruikt.
// - Optioneel (Converteren=ja): zet .pptx-bestanden in de bronmap om naar .mp4 met PowerPoint.
// Bouwen: bouw.cmd (gebruikt de C#-compiler die in elke Windows zit).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

static partial class IntermixTV
{
    // ---------- Windows API ----------
    [StructLayout(LayoutKind.Sequential)]
    struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }
    [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);
    [DllImport("kernel32.dll")] static extern uint SetThreadExecutionState(uint esFlags);
    [DllImport("powrprof.dll")] static extern uint CallNtPowerInformation(int level, IntPtr inBuf, int inLen, out uint outBuf, int outLen);
    const uint ES_CONTINUOUS = 0x80000000, ES_SYSTEM_REQUIRED = 0x1, ES_DISPLAY_REQUIRED = 0x2;
    const int SystemExecutionState = 16;

    static string Dir, LogPath, MediaDir, EdgeProfile;
    static bool startedManually;
    static volatile Dictionary<string, string> Cfg = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    // Gedeelde toestand tussen het instellingenvenster en de achtergrondtaak
    static volatile bool PlayNowRequested, ReloadRequested, StopRequested, Playing, SyncNow;

    static string Get(string key, string def) { string v; return Cfg.TryGetValue(key, out v) && v.Length > 0 ? v : def; }
    static int GetInt(string key, int def) { int v; return int.TryParse(Get(key, ""), out v) ? v : def; }
    static bool GetBool(string key, bool def) { string v = Get(key, def ? "ja" : "nee").ToLowerInvariant(); return v == "ja" || v == "yes" || v == "true" || v == "1"; }

    static void Log(string msg)
    {
        try
        {
            if (File.Exists(LogPath) && new FileInfo(LogPath).Length > 1000000) File.Delete(LogPath);
            File.AppendAllText(LogPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + msg + Environment.NewLine, Encoding.UTF8);
        }
        catch { }
    }

    // Leest IntermixTV.ini in een nieuwe tabel en wisselt die in één keer om,
    // zodat het instellingenvenster en de achtergrondtaak elkaar niet in de weg zitten.
    static void LoadConfig()
    {
        Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        string p = Path.Combine(Dir, "IntermixTV.ini");
        lock (IniLock)
        {
            if (File.Exists(p))
                foreach (string line in File.ReadAllLines(p, Encoding.UTF8))
                {
                    string l = line.Trim().TrimStart((char)0xFEFF);
                    if (l.Length == 0 || l.StartsWith("#") || l.StartsWith(";")) continue;
                    int i = l.IndexOf('=');
                    if (i > 0) d[l.Substring(0, i).Trim()] = l.Substring(i + 1).Trim();
                }
        }
        Cfg = d;
    }

    static readonly object IniLock = new object();

    // Zet één waarde in IntermixTV.ini; opmerkingen en andere regels blijven staan.
    static void SetIni(string key, string value)
    {
        string p = Path.Combine(Dir, "IntermixTV.ini");
        lock (IniLock)
        {
            List<string> lines = File.Exists(p) ? File.ReadAllLines(p, Encoding.UTF8).ToList() : new List<string>();
            bool done = false;
            for (int i = 0; i < lines.Count; i++)
            {
                string l = lines[i].Trim().TrimStart((char)0xFEFF);
                if (l.StartsWith("#") || l.StartsWith(";")) continue;
                int eq = l.IndexOf('=');
                if (eq > 0 && l.Substring(0, eq).Trim().Equals(key, StringComparison.OrdinalIgnoreCase)) { lines[i] = key + "=" + value; done = true; break; }
            }
            if (!done) lines.Add(key + "=" + value);
            File.WriteAllLines(p, lines, new UTF8Encoding(false));
        }
        LoadConfig();
    }

    static int CountOccurrences(string s, string what)
    {
        int n = 0, i = 0;
        while ((i = s.IndexOf(what, i, StringComparison.Ordinal)) >= 0) { n++; i += what.Length; }
        return n;
    }

    static string JsString(string s)
    {
        StringBuilder sb = new StringBuilder("\"");
        foreach (char c in s)
        {
            if (c == '"' || c == '\\') sb.Append('\\').Append(c);
            else if (c < 32 || c == '<' || c == '>' || c == (char)0x2028 || c == (char)0x2029) sb.Append("\\u" + ((int)c).ToString("x4"));
            else sb.Append(c);
        }
        return sb.Append('"').ToString();
    }

    static uint LastInput()
    {
        LASTINPUTINFO li = new LASTINPUTINFO(); li.cbSize = (uint)Marshal.SizeOf(li);
        GetLastInputInfo(ref li); return li.dwTime;
    }
    static long IdleMs() { return (long)(uint)((uint)Environment.TickCount - LastInput()); }

    static bool DisplayRequestedByOthers()
    {
        uint state;
        if (CallNtPowerInformation(SystemExecutionState, IntPtr.Zero, 0, out state, 4) != 0) return false;
        return (state & ES_DISPLAY_REQUIRED) != 0;
    }

    // ---------- Staat er een programma op volledig scherm? ----------
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)] struct MONITORINFO { public int cbSize; public RECT rcMonitor, rcWork; public uint dwFlags; }
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr h, uint flags);
    [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr m, ref MONITORINFO mi);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);

    static string FullscreenApp()
    {
        IntPtr h = GetForegroundWindow();
        if (h == IntPtr.Zero) return null;
        StringBuilder cls = new StringBuilder(256); GetClassName(h, cls, 256);
        string c = cls.ToString();
        if (c == "Progman" || c == "WorkerW" || c == "Shell_TrayWnd") return null; // bureaublad of taakbalk
        RECT r; if (!GetWindowRect(h, out r)) return null;
        MONITORINFO mi = new MONITORINFO(); mi.cbSize = Marshal.SizeOf(mi);
        if (!GetMonitorInfo(MonitorFromWindow(h, 2), ref mi)) return null;
        if (r.Left <= mi.rcMonitor.Left && r.Top <= mi.rcMonitor.Top && r.Right >= mi.rcMonitor.Right && r.Bottom >= mi.rcMonitor.Bottom)
        {
            uint pid; GetWindowThreadProcessId(h, out pid);
            try { return Process.GetProcessById((int)pid).ProcessName; } catch { return "onbekend programma"; }
        }
        return null;
    }

    static readonly string[] VideoExt = { ".mp4", ".webm" };
    static readonly string[] ImageExt = { ".jpg", ".jpeg", ".png", ".webp" };
    static bool IsMedia(string f)
    {
        string e = Path.GetExtension(f).ToLowerInvariant();
        string n = Path.GetFileName(f);
        return !n.StartsWith("~") && !n.StartsWith(".") && (VideoExt.Contains(e) || ImageExt.Contains(e));
    }

    const string SlidesFile = "dias.json";
    static bool IsSyncFile(string f) { return IsMedia(f) || Path.GetFileName(f).Equals(SlidesFile, StringComparison.OrdinalIgnoreCase); }

    // ---------- PowerPoint -> MP4 ----------
    static void ConvertPresentations(string src)
    {
        string[] decks;
        try { decks = Directory.GetFiles(src, "*.pptx"); } catch (Exception ex) { Log("Bronmap niet bereikbaar: " + ex.Message); return; }
        foreach (string deck in decks)
        {
            Heartbeat();
            string name = Path.GetFileName(deck);
            if (name.StartsWith("~$")) continue; // tijdelijk bestand van een geopende presentatie
            string mp4 = Path.ChangeExtension(deck, ".mp4");
            if (File.Exists(mp4) && File.GetLastWriteTimeUtc(mp4) >= File.GetLastWriteTimeUtc(deck)) continue;
            if (Get("PowerPointAlsVideo", "ja") == "nee") continue;
            if (File.Exists(Path.Combine(src, "~$" + name))) { Log("Wacht: " + name + " is nog geopend in PowerPoint"); continue; }
            ConvertOne(deck, mp4);
        }
        foreach (string deck in decks) if (!Path.GetFileName(deck).StartsWith("~$") && !File.Exists(Path.Combine(src, "~$" + Path.GetFileName(deck)))) ExportSlides(deck);
    }

    static void ConvertOne(string deck, string mp4)
    {
        string tmp = Path.Combine(Path.GetDirectoryName(mp4), "~" + Path.GetFileName(mp4));
        dynamic app = null, pres = null;
        Log("Omzetten naar video: " + Path.GetFileName(deck));
        try
        {
            Type t = Type.GetTypeFromProgID("PowerPoint.Application");
            if (t == null) { Log("PowerPoint is niet geinstalleerd op deze pc, omzetten overgeslagen"); return; }
            app = Activator.CreateInstance(t);
            string copy = Path.Combine(Path.GetTempPath(), "IntermixTV-" + Guid.NewGuid().ToString("N") + ".pptx");
            File.Copy(deck, copy, true); // werk op een kopie, zodat marketing het bestand open kan hebben
            pres = app.Presentations.Open(copy, -1 /*ReadOnly*/, 0 /*Untitled*/, 0 /*WithWindow*/);
            if (File.Exists(tmp)) File.Delete(tmp);
            int secs = GetInt("SecondenPerDia", 8);
            pres.CreateVideo(tmp, true, secs, 1080, 30, 85);
            DateTime until = DateTime.Now.AddMinutes(30);
            while (DateTime.Now < until)
            {
                Thread.Sleep(2000);
                int st = (int)pres.CreateVideoStatus; // 1 bezig, 2 in wachtrij, 3 klaar, 4 mislukt
                if (st == 3) break;
                if (st == 4) throw new Exception("PowerPoint meldt dat het maken van de video is mislukt");
            }
            pres.Close(); pres = null;
            try { File.Delete(copy); } catch { }
            if (!File.Exists(tmp)) throw new Exception("geen video gemaakt (time-out)");
            if (File.Exists(mp4)) File.Delete(mp4);
            File.Move(tmp, mp4);
            Log("Video klaar: " + Path.GetFileName(mp4));
        }
        catch (Exception ex) { Log("Omzetten mislukt voor " + Path.GetFileName(deck) + ": " + ex.Message); }
        finally
        {
            try { if (pres != null) pres.Close(); } catch { }
            try { if (app != null && (int)app.Presentations.Count == 0) app.Quit(); } catch { }
            if (pres != null) Marshal.FinalReleaseComObject(pres);
            if (app != null) Marshal.FinalReleaseComObject(app);
        }
    }

    // ---------- Eigen map per tv ----------
    // Elke tv heeft een eigen map <Bron>\Per tv\<pc-naam>. Staat daar inhoud in, dan speelt de tv die af;
    // is die leeg, dan speelt hij de gedeelde map (Bron zelf).
    const string PerTvFolder = "Per tv";
    static string TvDir(string bron, string tv) { return Path.Combine(Path.Combine(bron, PerTvFolder), tv); }
    static bool ValidTvName(string tv) { return tv.Length > 0 && tv.Length <= 64 && tv.All(c => char.IsLetterOrDigit(c) || c == '-' || c == '_'); }

    static string ContentDir()
    {
        string bron = Get("Bron", "");
        if (bron.Length == 0) return bron;
        string own = TvDir(bron, Environment.MachineName);
        return HasOwnContent(own) ? own : bron;
    }

    // Eigen inhoud: een dias.json met minstens één dia, of (zonder dias.json) een afbeelding of video.
    // Zo valt een tv terug op de gedeelde dia's zodra je in de editor al zijn dia's weghaalt.
    static bool HasOwnContent(string dir)
    {
        try
        {
            if (!Directory.Exists(dir)) return false;
            string d = Path.Combine(dir, SlidesFile);
            if (File.Exists(d)) return File.ReadAllText(d, Encoding.UTF8).Contains("\"type\"");
            return Directory.GetFiles(dir).Any(IsMedia);
        }
        catch { return false; }
    }

    static void EnsureOwnFolder()
    {
        string bron = Get("Bron", "");
        if (bron.Length == 0) return;
        string own = TvDir(bron, Environment.MachineName);
        try { if (!Directory.Exists(own)) { Directory.CreateDirectory(own); Log("Eigen map aangemaakt: " + own); } }
        catch (Exception ex) { Log("Eigen map kon niet worden aangemaakt: " + ex.Message); }
    }

    // ---------- Spiegelen naar een tweede map ----------
    // Met SpiegelNaar= in de ini kopieert deze pc de dia's en bestanden uit Bron (ook Per tv\...) elke minuut
    // naar die map, zodat die precies gelijk blijft. Eén richting: wijzigingen in de spiegelmap worden overschreven.
    static int mirrorBusy = 0;

    static void MirrorAsync()
    {
        string src = Get("Bron", ""), dst = Get("SpiegelNaar", "");
        if (src.Length == 0 || dst.Length == 0) return;
        if (string.Equals(Path.GetFullPath(src).TrimEnd('\\'), Path.GetFullPath(dst).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) return;
        if (Interlocked.Exchange(ref mirrorBusy, 1) == 1) return;
        Thread t = new Thread(delegate ()
        {
            try
            {
                if (!Directory.Exists(src) || !Directory.Exists(dst)) { Log("Spiegelen overgeslagen: map niet bereikbaar"); return; }
                MirrorFolder(src, dst, false);
                string feed = Path.Combine(src, FeedFolder);
                if (Directory.Exists(feed)) MirrorFolder(feed, Path.Combine(dst, FeedFolder), true);
                string per = Path.Combine(src, PerTvFolder);
                if (Directory.Exists(per))
                    foreach (string d in Directory.GetDirectories(per))
                        if (ValidTvName(Path.GetFileName(d))) MirrorFolder(d, TvDir(dst, Path.GetFileName(d)), true);
            }
            catch (Exception ex) { Log("Spiegelen mislukt: " + ex.Message); }
            finally { mirrorBusy = 0; }
        });
        t.IsBackground = true; t.Start();
    }

    static bool IsMirrorFile(string f)
    {
        string n = Path.GetFileName(f);
        if (n.StartsWith("~$") || n.StartsWith("~upload-") || n.EndsWith(".kopie") || n.EndsWith(".nieuw")) return false;
        return IsSyncFile(f) || n.EndsWith(".pptx", StringComparison.OrdinalIgnoreCase) || n.Equals("~dias-vorige.json", StringComparison.OrdinalIgnoreCase);
    }

    static void MirrorFolder(string src, string dst, bool allowEmpty)
    {
        string[] files = Directory.GetFiles(src).Where(IsMirrorFile).ToArray();
        Directory.CreateDirectory(dst);
        HashSet<string> keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string f in files)
        {
            string name = Path.GetFileName(f); keep.Add(name);
            string to = Path.Combine(dst, name);
            try
            {
                FileInfo a = new FileInfo(f), b = new FileInfo(to);
                if (b.Exists && a.Length == b.Length && a.LastWriteTimeUtc == b.LastWriteTimeUtc) continue;
                string tmp = to + ".kopie";
                File.Copy(f, tmp, true);
                if (File.Exists(to)) File.Delete(to);
                File.Move(tmp, to);
                File.SetLastWriteTimeUtc(to, a.LastWriteTimeUtc);
                Log("Gespiegeld: " + to);
            }
            catch (Exception ex) { Log("Spiegelen mislukt voor " + name + ": " + ex.Message); }
        }
        // De hoofdmap leeg? Dan liever niets weghalen (zou een storing kunnen zijn). Een tv-map mag wel leeg worden.
        if (files.Length == 0 && !allowEmpty) return;
        foreach (string f in Directory.GetFiles(dst).Where(IsMirrorFile))
            if (!keep.Contains(Path.GetFileName(f))) { try { File.Delete(f); Log("Uit spiegel verwijderd: " + f); } catch { } }
    }

    // ---------- Sync naar lokale cache ----------
    static void Sync(string src)
    {
        Directory.CreateDirectory(MediaDir);
        string[] files;
        try { files = Directory.GetFiles(src).Where(IsSyncFile).ToArray(); }
        catch (Exception ex) { Log("Bronmap niet bereikbaar, de laatst gekopieerde presentatie blijft staan: " + ex.Message); return; }
        HashSet<string> keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string f in files)
        {
            string name = Path.GetFileName(f); keep.Add(name);
            string dst = Path.Combine(MediaDir, name);
            try
            {
                FileInfo a = new FileInfo(f), b = new FileInfo(dst);
                if (b.Exists && a.Length == b.Length && a.LastWriteTimeUtc == b.LastWriteTimeUtc) continue;
                string tmp = dst + ".kopie";
                try { File.Copy(f, tmp, true); }
                catch (IOException) { CopyBytesOrStream(f, tmp); }   // NAS weigert soms ("De parameter is onjuist")
                if (File.Exists(dst)) File.Delete(dst);
                File.Move(tmp, dst);
                File.SetLastWriteTimeUtc(dst, a.LastWriteTimeUtc);
                Log("Gekopieerd: " + name);
            }
            catch (Exception ex) { Log("Kopieren mislukt voor " + name + ": " + ex.Message); }
        }
        if (files.Length > 0) // alleen opruimen als de bron bereikbaar en niet leeg is
            foreach (string f in Directory.GetFiles(MediaDir))
                if (!keep.Contains(Path.GetFileName(f))) { try { File.Delete(f); Log("Verwijderd: " + Path.GetFileName(f)); } catch { } }
        WritePlaylist();
    }

    // Is er in de bron iets nieuws of gewijzigd ten opzichte van de lokale kopie?
    static bool SourceChanged(string src)
    {
        try
        {
            string[] files = Directory.GetFiles(src).Where(IsSyncFile).ToArray();
            if (files.Length == 0) return false;
            string[] cached = Directory.Exists(MediaDir) ? Directory.GetFiles(MediaDir).Where(IsSyncFile).ToArray() : new string[0];
            if (cached.Length != files.Length) return true;
            foreach (string f in files)
            {
                FileInfo a = new FileInfo(f), b = new FileInfo(Path.Combine(MediaDir, Path.GetFileName(f)));
                if (!b.Exists || a.Length != b.Length || a.LastWriteTimeUtc != b.LastWriteTimeUtc) return true;
            }
        }
        catch { }
        return false;
    }

    static int WritePlaylist()
    {
        Directory.CreateDirectory(MediaDir);
        string[] files = Directory.GetFiles(MediaDir).Where(f => IsMedia(f) && !IsDiaPng(f)).OrderBy(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase).ToArray();
        // Gekozen in de instellingen: alleen dit ene bestand afspelen
        string mode = ScreenMode();
        string only = mode == "bestand" ? Get("Afspelen", "") : "";
        bool onlyFile = false;
        if (only.Length > 0)
        {
            string[] pick = files.Where(f => Path.GetFileName(f).Equals(only, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (pick.Length > 0) { files = pick; onlyFile = true; }
        }
        StringBuilder sb = new StringBuilder("window.PLAYLIST = [");
        foreach (string f in files)
        {
            bool video = VideoExt.Contains(Path.GetExtension(f).ToLowerInvariant());
            string stamp = File.GetLastWriteTimeUtc(f).Ticks.ToString();
            sb.Append("{\"src\":\"media/" + Uri.EscapeDataString(Path.GetFileName(f)) + "?v=" + stamp + "\",\"type\":\"" + (video ? "video" : "image") + "\"},");
        }
        sb.Append("];\nwindow.IMAGE_SECONDS = " + GetInt("SecondenPerAfbeelding", 10) + ";\n");
        sb.Append("window.SOUND = " + (GetBool("Geluid", false) ? "true" : "false") + ";\n");
        sb.Append("window.VISITOR = " + JsString(Get("Bezoeker", "")) + ";\n");
        sb.Append("window.WELCOME_SECONDS = " + GetInt("WelkomSeconden", 12) + ";\n");
        sb.Append("window.ONLY_FILE = " + (onlyFile ? "true" : "false") + ";\n");
        sb.Append("window.TV_NAME = " + JsString(Environment.MachineName) + ";\n");
        // Schermbeveiliging en presenteren
        SortedDictionary<string, int> decks = PowerPoints(MediaDir);
        string present = Get("Presenteren", ""), deck = mode == "powerpoint" ? Get("SchermPowerPoint", "") : "";
        int presentCount = 0, deckCount = 0;
        bool presentFolder = present.StartsWith("map:");
        if (presentFolder) presentCount = 1;
        else if (present.Length > 0) decks.TryGetValue(present, out presentCount);
        if (deck.Length > 0) decks.TryGetValue(deck, out deckCount);
        List<string> folderIds = Get("SchermMappen", "").Split(',').Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
        sb.Append("window.SCREEN = {\"mode\":" + JsString(mode) + ",\"mappen\":[" + string.Join(",", folderIds.Select(JsString)) + "],\"powerpoint\":" + JsString(deckCount > 0 ? deck : "") + ",\"aantal\":" + deckCount + "};\n");
        sb.Append("window.PRESENT = " + (presentFolder ? "{\"map\":" + JsString(present.Substring(4)) + "}"
            : presentCount > 0 ? "{\"naam\":" + JsString(present) + ",\"aantal\":" + presentCount + "}" : "null") + ";\n");
        sb.Append("window.SLIDE_SECONDS = " + GetInt("SecondenPerDia", 8) + ";\n");
        sb.Append("window.PHOTOS = [" + string.Join(",", FeedPhotos().Select(JsString)) + "];\n");
        sb.Append("window.DECKS = {" + string.Join(",", decks.Select(kv => JsString(kv.Key) + ":" + kv.Value)) + "};\n");
        File.WriteAllText(Path.Combine(Dir, "playlist.js"), sb.ToString(), Encoding.UTF8);

        // Dia's uit de editor
        int slides = 0;
        string dj = Path.Combine(MediaDir, SlidesFile), json = "null";
        try
        {
            if (File.Exists(dj))
            {
                string t = File.ReadAllText(dj, Encoding.UTF8).Trim();
                if (t.StartsWith("{") && t.EndsWith("}")) { json = t; slides = CountOccurrences(t, "\"type\""); }
            }
        }
        catch (Exception ex) { Log("dias.json lezen mislukt: " + ex.Message); }
        File.WriteAllText(Path.Combine(Dir, "dias.js"), "window.DIAS = " + json + ";\n", Encoding.UTF8);
        if (!File.Exists(Path.Combine(Dir, "weer.js"))) File.WriteAllText(Path.Combine(Dir, "weer.js"), "window.WEATHER = null;\n", Encoding.UTF8);
        if (!File.Exists(Path.Combine(Dir, "vergaderingen.js"))) File.WriteAllText(Path.Combine(Dir, "vergaderingen.js"), "window.MEETINGS = {};\n", Encoding.UTF8);
        if (presentCount > 0) return presentCount;
        if (deckCount > 0) return deckCount;
        return onlyFile ? files.Length : Math.Max(files.Length, slides);
    }

    // ---------- Edge kiosk ----------
    static string FindEdge()
    {
        string[] c = {
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86) + @"\Microsoft\Edge\Application\msedge.exe",
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + @"\Microsoft\Edge\Application\msedge.exe" };
        foreach (string p in c) if (File.Exists(p)) return p;
        return null;
    }

    static bool StartShow()
    {
        string edge = FindEdge();
        if (edge == null) { Log("Microsoft Edge niet gevonden"); return false; }
        // Het bureaublad afdekken tot de speler echt in beeld is
        ShowCover(false, false);
        // Een speler die nog draait (bijvoorbeeld van de vorige versie na een update) eerst weg
        List<int> old = ShowProcesses();
        if (old.Count > 0) { foreach (int id in old) { try { System.Diagnostics.Process.GetProcessById(id).Kill(); } catch { } } Thread.Sleep(500); }
        MarkEdgeCleanExit(EdgeProfile);
        // Live webpagina's: via de debugpoort laat FrameGuard de pagina's in een frame zien
        // De speler krijgt altijd een debugpoort (alleen op deze pc bereikbaar): voor het overzicht van de tv's in de editor
        PlayerPort = FreePort();
        // ?intro: de speler begint met hetzelfde beeld als het afdekscherm en gaat pas daarna naar de eerste dia
        string url = new Uri(Path.Combine(Dir, "player.html")).AbsoluteUri + "?intro";
        string args = "--kiosk \"" + url + "\" --edge-kiosk-type=fullscreen --no-first-run --disable-features=Translate,CalculateNativeWinOcclusion" +
                      " --disable-backgrounding-occluded-windows --disable-renderer-backgrounding" +
                      " --autoplay-policy=no-user-gesture-required" + (PlayerPort > 0 ? " --remote-debugging-port=" + PlayerPort : "") +
                      (GetBool("Geluid", false) ? "" : " --mute-audio") +   // ook websites in een dia stil
                      EdgeQuietArgs + " --user-data-dir=\"" + EdgeProfile + "\"";
        try { Process.Start(new ProcessStartInfo(edge, args) { UseShellExecute = false, WorkingDirectory = Dir }); }
        catch (Exception ex) { Log("Edge starten mislukt: " + ex.Message); HideCover(); return false; }
        Log("Presentatie gestart");
        if (ShowHasWebPages()) FrameGuardStart(PlayerPort);
        // Wachten tot het spelervenster er is en de eerste dia getekend is, dan pas het afdekscherm weg
        DateTime until = DateTime.Now.AddSeconds(15);
        IntPtr w = IntPtr.Zero;
        while (DateTime.Now < until && (w = FindShowWindow(ShowProcesses())) == IntPtr.Zero) Thread.Sleep(200);
        Thread.Sleep(1500);
        if (w != IntPtr.Zero) KeepInFront(ShowProcesses());
        HideCover();
        return true;
    }

    static List<int> ShowProcesses() { return ProcessesWith(EdgeProfile); }

    static List<int> ProcessesWith(string profile)
    {
        List<int> ids = new List<int>();
        try
        {
            using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT ProcessId, CommandLine FROM Win32_Process WHERE Name = 'msedge.exe'"))
                foreach (ManagementObject o in s.Get())
                {
                    string cl = o["CommandLine"] as string;
                    if (cl != null && cl.IndexOf(profile, StringComparison.OrdinalIgnoreCase) >= 0) ids.Add(Convert.ToInt32(o["ProcessId"]));
                }
        }
        catch (Exception ex) { Log("Processen opvragen mislukt: " + ex.Message); }
        return ids;
    }

    // ---------- Presentatievenster vooraan houden ----------
    delegate bool EnumProc(IntPtr h, IntPtr p);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc cb, IntPtr p);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int cmd);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool BringWindowToTop(IntPtr h);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll")] static extern bool AttachThreadInput(uint a, uint b, bool attach);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowTextLength(IntPtr h);
    [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
    static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    const uint SWP_NOMOVE = 0x2, SWP_NOSIZE = 0x1, SWP_SHOWWINDOW = 0x40;
    const int SW_RESTORE = 9;

    static IntPtr FindShowWindow(List<int> pids)
    {
        IntPtr found = IntPtr.Zero;
        EnumWindows(delegate (IntPtr h, IntPtr p)
        {
            uint pid; GetWindowThreadProcessId(h, out pid);
            if (!pids.Contains((int)pid) || GetWindowTextLength(h) == 0) return true;
            StringBuilder cls = new StringBuilder(64); GetClassName(h, cls, 64);
            if (cls.ToString() != "Chrome_WidgetWin_1") return true;
            if (!IsWindowVisible(h) && !IsIconic(h)) return true;
            found = h; return false;
        }, IntPtr.Zero);
        return found;
    }

    static void KeepInFront(List<int> pids) { KeepWindowInFront(FindShowWindow(pids)); }

    static void KeepWindowInFront(IntPtr h)
    {
        if (h == IntPtr.Zero) return;
        if (IsIconic(h)) { ShowWindow(h, SW_RESTORE); Log("Presentatievenster was geminimaliseerd, hersteld"); }
        if (GetForegroundWindow() == h) return;
        // Windows laat een achtergrondprogramma niet zomaar een venster naar voren halen;
        // koppel daarom kort aan de thread van het huidige voorgrondvenster.
        uint dummy;
        uint fg = GetWindowThreadProcessId(GetForegroundWindow(), out dummy), me = GetCurrentThreadId();
        if (fg != 0 && fg != me) AttachThreadInput(me, fg, true);
        SetWindowPos(h, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW);
        BringWindowToTop(h);
        SetForegroundWindow(h);
        if (fg != 0 && fg != me) AttachThreadInput(me, fg, false);
    }

    static void StopShow()
    {
        PlayerPort = 0;
        foreach (int id in ShowProcesses()) { try { Process.GetProcessById(id).Kill(); } catch { } }
        WebStop(); ShowPids = new List<int>();
        Log("Presentatie gestopt");
    }

    // ---------- Opstarten ----------
    [STAThread]
    static int Main(string[] args)
    {
        Dir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
        LogPath = Path.Combine(Dir, "log.txt");
        MediaDir = Path.Combine(Dir, "media");
        EdgeProfile = Path.Combine(Dir, "edge-profiel");
        // Werkmap vastzetten: bij installeren vanaf de NAS kan de map waaruit we gestart zijn later verdwijnen
        try { Environment.CurrentDirectory = Dir; } catch { }
        LoadConfig();
        // Niet vanuit de updatemap op de NAS draaien: dan komen cache en logboek op de NAS en kan er niet meer bijgewerkt worden
        string upd = UpdateDir();
        if (upd.Length > 0 && string.Equals(Path.GetFullPath(upd).TrimEnd('\\'), Dir.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
        {
            System.Windows.Forms.MessageBox.Show("Start Intermix TV hier niet rechtstreeks.\n\nDubbelklik in deze map op installeer.cmd. Dat zet het programma op deze pc en start het vanaf daar.",
                "Intermix TV", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
            return 0;
        }
        if (args.Any(a => a.Equals("/wachthond", StringComparison.OrdinalIgnoreCase)) && !Watchdog()) return 0;
        bool startNow = args.Any(a => a.Equals("/nu", StringComparison.OrdinalIgnoreCase));
        bool openSettings = args.Any(a => a.Equals("/instellingen", StringComparison.OrdinalIgnoreCase));

        if (args.Any(a => a.Equals("/sync", StringComparison.OrdinalIgnoreCase)))
        {
            string s = ContentDir();
            if (GetBool("Converteren", false)) ConvertPresentations(s);
            Sync(s); return 0;
        }

        bool created;
        Mutex m = new Mutex(true, @"Local\IntermixTV", out created);
        if (!created)
        {
            // Draait al: open daar het instellingenvenster (of start de presentatie)
            bool editor = args.Any(x => x.Equals("/editor", StringComparison.OrdinalIgnoreCase));
            try { EventWaitHandle.OpenExisting(startNow ? @"Local\IntermixTV-nu" : editor ? @"Local\IntermixTV-editor" : @"Local\IntermixTV-open").Set(); } catch { }
            return 0;
        }
        bool afterUpdate = args.Any(x => x.Equals("/na-update", StringComparison.OrdinalIgnoreCase));
        InitUi();
        // Na een update tijdens het afspelen: zo snel mogelijk afdekken, de vorige speler staat nog in beeld
        if (afterUpdate && startNow && !EditorOnly) { StartCoverThread(); ShowCover(false, false, 150); }
        Log((afterUpdate ? "Nieuwe versie gestart" : "IntermixTV gestart") + " vanuit " + Dir + " (versie " + File.GetLastWriteTime(Path.Combine(Dir, "IntermixTV.exe")).ToString("yyyy-MM-dd HH:mm") + ")");
        if (Get("Presenteren", "").Length > 0) SetIni("Presenteren", "");
        if (GetBool("Afgesloten", false)) SetIni("Afgesloten", "");
        if (EditorOnly) Log("Alleen de editor op deze pc (Rol=editor): geen diavoorstelling");
        FollowMovedFolder();
        if (Get("Bron", "").Length == 0) Log("Let op: geen Bron ingesteld in IntermixTV.ini");
        else if (!EditorOnly) EnsureOwnFolder();

        StartServer();
        bool editorArg = args.Any(x => x.Equals("/editor", StringComparison.OrdinalIgnoreCase));
        // Bij opstarten zonder iemand achter de pc (automatisch aanmelden) of na een update tijdens het afspelen: meteen het Intermix-scherm
        if (!EditorOnly && !IsDevFolder() && !openSettings && !editorArg && ((afterUpdate && startNow) || IdleMs() > 15000))
        { CoverAtStart = true; CoverStartIdle = !(afterUpdate && startNow); }
        if (editorArg) OpenEditor();
        Thread worker = new Thread(delegate () { if (EditorOnly) EditorWorker(); else Worker(startNow); });
        RegisterWatchdog();
        worker.IsBackground = true; worker.Start();
        if (afterUpdate) { SignalUpdated(); ThreadPool.QueueUserWorkItem(delegate { CleanupAfterUpdate(); }); }
        RunTray(openSettings);
        if (RestartAfterUpdate)
        {
            m.ReleaseMutex(); m.Close();
            StartNewVersion();
        }
        GC.KeepAlive(m);
        return 0;
    }

    static void SetPlaying(bool on)
    {
        Playing = on;
        SetThreadExecutionState(on ? (ES_CONTINUOUS | ES_DISPLAY_REQUIRED | ES_SYSTEM_REQUIRED) : ES_CONTINUOUS);
    }

    static DateTime PausedUntil()
    {
        DateTime d;
        return DateTime.TryParseExact(Get("PauzeTot", ""), "yyyy-MM-dd HH:mm", null, System.Globalization.DateTimeStyles.None, out d) ? d : DateTime.MinValue;
    }

    // Start de presentatie opnieuw (na nieuwe inhoud of gewijzigde instellingen).
    static uint RestartShow()
    {
        ShowCover(false, false);
        StopShow(); Thread.Sleep(1500);
        string src = ContentDir();
        if (src.Length > 0) Sync(src);
        if (WritePlaylist() > 0 && StartShow()) { Thread.Sleep(1500); return LastInput(); }
        HideCover(); SetPlaying(false); return 0;
    }

    // ---------- Achtergrondtaak ----------
    static void Worker(bool startNow)
    {
        DateTime nextSync = DateTime.MinValue, retryAfter = DateTime.MinValue, nextWindowCheck = DateTime.MinValue, nextWeather = DateTime.MinValue, nextUpdate = DateTime.Now.AddSeconds(20), nextLogCopy = DateTime.Now.AddSeconds(10); DateTime nextMeetings = DateTime.MinValue, nextLinkCheck = DateTime.MinValue; string meetingLinks = null;
        uint inputAtStart = 0; string lastSrc = null; DateTime nextWebCheck = DateTime.MinValue, nextScreenOff = DateTime.MinValue;
        ApplyWindowsQuiet();
        bool leftoverCheck = true;
        while (true)
        {
            try
            {
                string src = ContentDir();
                if (src != lastSrc && src.Length > 0)
                {
                    if (lastSrc != null) nextSync = DateTime.MinValue;
                    Log("Inhoud komt uit: " + src); lastSrc = src;
                }

                // Bezoekersnaam geldt alleen voor de dag waarop hij is ingesteld
                if (Get("Bezoeker", "").Length > 0 && Get("BezoekerDatum", "") != DateTime.Today.ToString("yyyy-MM-dd"))
                {
                    SetIni("Bezoeker", ""); SetIni("BezoekerDatum", "");
                    Log("Bezoekersnaam gewist (nieuwe dag)"); ReloadRequested = true;
                }

                // Vergrendeld (ook door Windows zelf): niet achter het vergrendelscherm doorspelen
                Heartbeat();
                bool locked = CheckLocked();
                if (locked && Playing) { Log("Pc is vergrendeld"); StopShow(); SetPlaying(false); }

                if (StopRequested)
                {
                    StopRequested = false;
                    if (Playing) { StopShow(); SetPlaying(false); }
                }

                if (ReloadRequested)
                {
                    ReloadRequested = false; LoadConfig(); ApplyWindowsQuiet();
                    if (Playing) inputAtStart = RestartShow();
                    else WritePlaylist();
                }

                // Ook tijdens het afspelen: een tv waar niemand aankomt speelt de hele dag.
                // Dan kort stoppen, bijwerken en de nieuwe versie meteen weer laten afspelen.
                if (DateTime.Now >= nextUpdate)
                {
                    nextUpdate = DateTime.Now.AddMinutes(GetInt("BijwerkenElkeMinuten", 10));
                    bool was = Playing;
                    if (CheckForUpdate())
                    {
                        ResumeAfterUpdate = was;
                        // De speler blijft in beeld staan; de nieuwe versie dekt af en start hem opnieuw
                        if (was) { WebStop(); SetPlaying(false); }
                        RestartAfterUpdate = true; ExitApp(); return;
                    }
                    if (WebUpdated) { WebUpdated = false; if (Playing) { Log("Presentatie opnieuw geladen na update"); inputAtStart = RestartShow(); } }
                }

                if (DateTime.Now >= nextLogCopy) { nextLogCopy = DateTime.Now.AddMinutes(1); CopyLogToShare(); MirrorAsync(); WriteStatusAsync(); }
                // Agenda's: elke 5 minuten, en meteen als er een nieuwe agenda-link in de dia's staat
                if (!EditorOnly && DateTime.Now >= nextLinkCheck)
                {
                    nextLinkCheck = DateTime.Now.AddSeconds(15);
                    string links = string.Join("\n", MeetingLinks());
                    if (links != meetingLinks) { meetingLinks = links; nextMeetings = DateTime.MinValue; }
                }
                if (DateTime.Now >= nextMeetings) { nextMeetings = DateTime.Now.AddMinutes(5); if (!EditorOnly && meetingLinks.Length > 0) FetchMeetingsAsync(); }
                if (SyncNow) { SyncNow = false; nextSync = DateTime.MinValue; }
                if (DateTime.Now >= nextWeather)
                {
                    nextWeather = DateTime.Now.AddMinutes(FetchWeather() ? 30 : 5);
                    if (GetBool("Nieuws", true)) FetchNews();
                }

                if (DateTime.Now >= nextSync && src.Length > 0)
                {
                    LoadConfig();
                    if (GetBool("Converteren", false) || ConvertNow) { ConvertNow = false; foreach (string cd in AllContentDirs().ToArray()) ConvertPresentations(cd); }
                    if (GetBool("Converteren", false) && GetBool("FotoFeed", true)) PhotoFeedAsync(false);
                    bool feedChanged = SyncPhotoFeed();
                    if (!Playing) Sync(src);
                    else if (SourceChanged(src) || feedChanged)
                    {
                        // Nieuwe inhoud terwijl de presentatie loopt: kort stoppen, bijwerken en opnieuw starten.
                        Log("Nieuwe inhoud gevonden, presentatie wordt bijgewerkt");
                        inputAtStart = RestartShow();
                    }
                    nextSync = DateTime.Now.AddSeconds(GetInt("ControleerElkeSeconden", 60));
                    FollowMovedFolder();
                }

                // Na de eerste startpoging: een achtergebleven speler (van een vorige versie) zonder eigenaar opruimen
                if (leftoverCheck && !startNow)
                {
                    leftoverCheck = false;
                    if (!Playing) { List<int> rest = ShowProcesses(); if (rest.Count > 0) { Log("Achtergebleven speler gesloten"); StopShow(); } if (CoverShown && !CoverIdle) HideCover(); }
                }
                if (!Playing)
                {
                    bool manual = PlayNowRequested || startNow;
                    bool paused = PausedUntil() > DateTime.Now;
                    bool screenTime = InScreenTime(DateTime.Now);
                    long waitMs = GetInt("WachtMinuten", 5) * 60000L;
                    // Iemand raakt de pc aan terwijl wij het scherm uit hadden gezet: net als bij een gestopte presentatie
                    CheckCoverInput();
                    if (ScreenOffByUs && LastInput() != ScreenOffInput) { ScreenOffByUs = false; LockFirst(); }
                    // Buiten de schermtijden: scherm uit zodra de pc de wachttijd niet gebruikt is (elk half uur opnieuw)
                    if (!manual && !screenTime && !locked && IdleSinceUnlockMs() >= waitMs && (!ScreenOffByUs || DateTime.Now >= nextScreenOff))
                    {
                        if (!ScreenOffByUs) Log("Buiten de schermtijden: scherm uit");
                        ScreenOff(); nextScreenOff = DateTime.Now.AddMinutes(30);
                    }
                    bool due = manual || (screenTime && !paused && !locked && IdleSinceUnlockMs() >= waitMs);
                    if (due && (manual || DateTime.Now >= retryAfter))
                    {
                        PlayNowRequested = false; startNow = false; startedManually = manual;
                        ScreenOn();
                        string fs = (!manual && GetBool("NietTijdensVolledigScherm", true)) ? FullscreenApp() : null;
                        if (fs != null)
                        { retryAfter = DateTime.Now.AddMinutes(1); Log("Niet gestart: " + fs + " staat op volledig scherm"); }
                        else if (!manual && GetBool("NietBijSchermVerzoek", false) && DisplayRequestedByOthers())
                        { retryAfter = DateTime.Now.AddMinutes(1); Log("Niet gestart: een ander programma houdt het scherm bewust aan"); }
                        else if (WritePlaylist() == 0)
                        {
                            retryAfter = DateTime.Now.AddMinutes(1);
                            if (manual) Notify("Er staat nog geen presentatie in de map.");
                        }
                        else if (StartShow())
                        {
                            SetPlaying(true);
                            // De klik op "Nu afspelen" en een muisbeweging direct daarna tellen niet mee
                            Thread.Sleep(3000);
                            inputAtStart = LastInput();
                        }
                        else
                        {
                            retryAfter = DateTime.Now.AddMinutes(1);
                            if (manual) Notify("De presentatie kon niet starten. Kijk in het logboek.");
                        }
                    }
                }
                else
                {
                    if (!Presenting && !startedManually && !InScreenTime(DateTime.Now))
                    {
                        Log("Einde van de schermtijd"); ShowCover(true, true); StopShow(); SetPlaying(false);
                        Thread.Sleep(1000); continue;
                    }
                    if (DateTime.Now >= nextWebCheck) { nextWebCheck = DateTime.Now.AddMilliseconds(500); if (ShowPids.Count == 0) ShowPids = ShowProcesses(); WebTick(); }
                    if (LastInput() != inputAtStart)
                    {
                        // Bladeren met pijltjes of een presenter, of presenteren (dan stopt alleen Esc): doorgaan
                        if (!Presenting && !LastInputWasNavKey()) Thread.Sleep(300);   // een cameraknop kan nog onderweg zijn
                        if (Presenting || LastInputWasNavKey()) inputAtStart = LastInput();
                        else { LockFirst(); StopShow(); SetPlaying(false); }
                    }
                    else if (DateTime.Now >= nextWindowCheck)
                    {
                        nextWindowCheck = DateTime.Now.AddSeconds(2);
                        List<int> pids = ShowProcesses(); ShowPids = pids;
                        if (PlayerHung(pids)) { hungChecks = 0; Log("De speler reageert niet meer, opnieuw starten"); inputAtStart = RestartShow(); continue; }
                        if (pids.Count > 0) KeepInFront(pids);
                        else
                        {
                            Log("Edge is afgesloten, opnieuw proberen over 30 seconden");
                            SetPlaying(false); retryAfter = DateTime.Now.AddSeconds(30);
                        }
                    }
                }
            }
            catch (Exception ex) { Log("Fout: " + ex.Message); }
            Thread.Sleep(Playing ? 250 : 1000);
        }
    }
}
