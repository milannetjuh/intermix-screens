// Installatie: het programma installeert zichzelf. Dubbelklik "Intermix TV installeren.exe" op de NAS (of IntermixTV.exe in
// de programmamap): er opent een pagina (installeren.html) waarop je kiest tussen tv-scherm en dia's maken.
// Nog een keer starten toont dat het er al staat, met openen, wijzigen en verwijderen.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;

static partial class IntermixTV
{
    static string installTarget, shortcutRoot;
    static string InstallTarget
    {
        get { return installTarget ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "IntermixTV"); }
    }

    // Installeren in plaats van gewoon starten: vanaf de NAS, onder een andere naam (zoals "Intermix TV installeren.exe") of met /installeer
    static bool IsInstallerStart(string[] args)
    {
        if (args.Any(a => a.Equals("/installeer", StringComparison.OrdinalIgnoreCase))) return true;
        if (IsDevFolder()) return false;
        string exe = Path.GetFileName(Process.GetCurrentProcess().MainModule.FileName);
        if (!exe.Equals("IntermixTV.exe", StringComparison.OrdinalIgnoreCase)) return true;
        if (Dir.StartsWith(@"\\")) return true;
        try { if (new DriveInfo(Path.GetPathRoot(Dir)).DriveType == DriveType.Network) return true; } catch { }
        string upd = UpdateDir();
        return upd.Length > 0 && string.Equals(Path.GetFullPath(upd).TrimEnd('\\'), Dir.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);
    }

    static bool InstallerMode;
    static string PageDir;          // waar de server pagina's vandaan haalt (anders Dir)
    static DateTime lastPing = DateTime.Now, installerStarted = DateTime.Now;
    static volatile bool installerDone;

    static int RunInstaller(string[] args)
    {
        foreach (string a in args)
        {
            if (a.StartsWith("/doel=", StringComparison.OrdinalIgnoreCase)) installTarget = a.Substring(6).Trim('"');
            if (a.StartsWith("/snelkoppelingen=", StringComparison.OrdinalIgnoreCase)) shortcutRoot = a.Substring(17).Trim('"');
        }
        InstallerMode = true;
        PageDir = InstallSource();
        string tmp = Path.Combine(Path.GetTempPath(), "IntermixTV-installatie");
        Directory.CreateDirectory(tmp);
        LogPath = Path.Combine(tmp, "log.txt");     // geen logboek op de NAS
        StartServer();
        string url = "http://127.0.0.1:" + Port + "/installeren.html?t=" + Token;
        Log("Installatiepagina: " + url);
        string edge = FindEdge();
        try
        {
            if (edge == null) OpenPath(url);
            else Process.Start(new ProcessStartInfo(edge, "--app=\"" + url + "\" --window-size=760,680 --no-first-run --no-default-browser-check --user-data-dir=\"" + Path.Combine(tmp, "edge") + "\"") { UseShellExecute = false });
        }
        catch (Exception ex) { Log("Installatiepagina openen mislukt: " + ex.Message); return 1; }
        // Klaar als de pagina dicht is: die meldt zich elke 2 seconden
        while (!installerDone)
        {
            Thread.Sleep(500);
            double quiet = (DateTime.Now - lastPing).TotalSeconds;
            if (lastPing > installerStarted ? quiet > 12 : quiet > 120) break;
        }
        Thread.Sleep(300);
        return 0;
    }

    static string InstalledJson()
    {
        string exe = Path.Combine(InstallTarget, "IntermixTV.exe"), ini = Path.Combine(InstallTarget, "IntermixTV.ini");
        bool there = File.Exists(exe);
        string date = there ? File.GetLastWriteTime(exe).ToString("d MMMM yyyy", new System.Globalization.CultureInfo("nl-NL")) : "";
        return "{\"geinstalleerd\":" + (there ? "true" : "false") + ",\"rol\":" + JsString(there && IniValue(ini, "Rol") == "editor" ? "editor" : "tv") +
               ",\"datum\":" + JsString(date) + ",\"pc\":" + JsString(Environment.MachineName) +
               ",\"aanmelden\":" + JsString(Path.Combine(InstallSource(), "automatisch-aanmelden.cmd")) + "}";
    }

    // /api/installeer/...: alleen in installatiemodus
    static void InstallApi(NetworkStream s, string method, string path, Dictionary<string, string> qs)
    {
        lastPing = DateTime.Now;
        string rol; qs.TryGetValue("rol", out rol);
        if (path == "/api/installeer/status") Send(s, 200, "application/json", InstalledJson());
        else if (path == "/api/installeer/ping") Send(s, 200, "text/plain", "ok");
        else if (path == "/api/installeer/start" && method == "POST")
        {
            string err = DoInstall(rol == "editor");
            Send(s, err == null ? 200 : 500, "text/plain", err ?? "ok");
        }
        else if (path == "/api/installeer/verwijder" && method == "POST")
        {
            string err = DoUninstall();
            Send(s, err == null ? 200 : 500, "text/plain", err ?? "ok");
        }
        else if (path == "/api/installeer/open" && method == "POST")
        {
            string exe = Path.Combine(InstallTarget, "IntermixTV.exe");
            if (!File.Exists(exe)) { Send(s, 404, "text/plain", "Intermix TV staat niet op deze pc"); return; }
            bool editor = IniValue(Path.Combine(InstallTarget, "IntermixTV.ini"), "Rol") == "editor";
            Process.Start(new ProcessStartInfo(exe, editor ? "/editor" : "/instellingen") { UseShellExecute = false, WorkingDirectory = InstallTarget });
            Send(s, 200, "text/plain", "ok");
        }
        else if (path == "/api/installeer/sluit" && method == "POST")
        {
            Send(s, 200, "text/plain", "ok");
            installerDone = true;
            foreach (int id in ProcessesWith(Path.Combine(Path.GetTempPath(), "IntermixTV-installatie"))) { try { Process.GetProcessById(id).Kill(); } catch { } }
        }
        else Send(s, 404, "text/plain", "Niet gevonden");
    }

    // De map met de programmabestanden: naast het installatieprogramma, of de submap IntermixTV-programma
    static string InstallSource()
    {
        string sub = Path.Combine(Dir, "IntermixTV-programma");
        return File.Exists(Path.Combine(sub, "IntermixTV.exe")) ? sub : Dir;
    }

    static string IniValue(string ini, string key)
    {
        if (!File.Exists(ini)) return "";
        foreach (string l in File.ReadAllLines(ini, Encoding.UTF8))
            if (l.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase)) return l.Substring(key.Length + 1).Trim();
        return "";
    }

    static void IniWrite(string ini, string key, string value)
    {
        List<string> lines = File.Exists(ini) ? File.ReadAllLines(ini, Encoding.UTF8).ToList() : new List<string>();
        int i = lines.FindIndex(l => l.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase));
        if (i >= 0) lines[i] = key + "=" + value; else lines.Add(key + "=" + value);
        File.WriteAllLines(ini, lines, new UTF8Encoding(false));
    }

    static string ShortcutDir(Environment.SpecialFolder f)
    {
        if (shortcutRoot == null) return Environment.GetFolderPath(f);
        string d = Path.Combine(shortcutRoot, f.ToString()); Directory.CreateDirectory(d); return d;
    }

    // Snelkoppeling via de Windows-shell zelf (geen PowerShell)
    static void MakeShortcut(string lnk, string target, string arguments)
    {
        object shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        try
        {
            dynamic sc = ((dynamic)shell).CreateShortcut(lnk);
            sc.TargetPath = target; sc.Arguments = arguments; sc.WorkingDirectory = Path.GetDirectoryName(target);
            sc.IconLocation = target + ",0"; sc.Save();
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(sc);
        }
        finally { System.Runtime.InteropServices.Marshal.FinalReleaseComObject(shell); }
    }

    static int RunHidden(string exe, string arguments)
    {
        using (Process p = Process.Start(new ProcessStartInfo(exe, arguments) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true }))
        { p.StandardOutput.ReadToEnd(); p.WaitForExit(30000); return p.ExitCode; }
    }

    const string EditorLnk = "Intermix TV dia's bewerken.lnk", TvLnk = "Intermix TV instellingen.lnk";

    // Draaiende Intermix TV in de doelmap stoppen, met zijn Edge-vensters
    static void StopInstalled(string target)
    {
        string exe = Path.Combine(target, "IntermixTV.exe");
        foreach (Process p in Process.GetProcessesByName("IntermixTV"))
        {
            try { if (string.Equals(p.MainModule.FileName, exe, StringComparison.OrdinalIgnoreCase)) { p.Kill(); p.WaitForExit(5000); } } catch { }
        }
        foreach (int id in ProcessesWith(Path.Combine(target, "edge-"))) { try { Process.GetProcessById(id).Kill(); } catch { } }
        Thread.Sleep(500);
    }

    static void CopyWithRetry(string from, string to)
    {
        for (int i = 0; ; i++)
        {
            try { File.Copy(from, to, true); return; }
            catch (IOException) { if (i >= 10) throw; Thread.Sleep(500); }
        }
    }

    // Geeft een foutmelding terug, of null als het gelukt is
    static string DoInstall(bool editor)
    {
        string src = InstallSource(), target = InstallTarget;
        string srcExe = File.Exists(Path.Combine(src, "IntermixTV.exe")) ? Path.Combine(src, "IntermixTV.exe") : Process.GetCurrentProcess().MainModule.FileName;
        try
        {
            StopInstalled(target);
            Directory.CreateDirectory(target);
            CopyWithRetry(srcExe, Path.Combine(target, "IntermixTV.exe"));
            foreach (string f in new[] { "player.html", "editor.html", "editor-oud.html", "instellingen.html", "slides.js" })
                if (File.Exists(Path.Combine(src, f))) CopyWithRetry(Path.Combine(src, f), Path.Combine(target, f));
            foreach (string f in Directory.GetFiles(src, "*.png")) CopyWithRetry(f, Path.Combine(target, Path.GetFileName(f)));
            string fonts = Path.Combine(src, "fonts");
            if (Directory.Exists(fonts))
            {
                Directory.CreateDirectory(Path.Combine(target, "fonts"));
                foreach (string f in Directory.GetFiles(fonts)) CopyWithRetry(f, Path.Combine(target, "fonts", Path.GetFileName(f)));
            }
            string ini = Path.Combine(target, "IntermixTV.ini"), srcIni = Path.Combine(src, "IntermixTV.ini");
            if (!File.Exists(ini) && File.Exists(srcIni)) File.Copy(srcIni, ini);
            string bron = IniValue(srcIni, "Bron");
            if (bron.Length == 0 && Path.GetFileName(src).Equals("IntermixTV-programma", StringComparison.OrdinalIgnoreCase)) bron = Path.GetDirectoryName(src);
            if (bron.Length > 0) IniWrite(ini, "Bron", bron);
            IniWrite(ini, "Rol", editor ? "editor" : "");
            IniWrite(ini, "Afgesloten", "");
            string exe = Path.Combine(target, "IntermixTV.exe");
            MakeShortcut(Path.Combine(ShortcutDir(Environment.SpecialFolder.Startup), "IntermixTV.lnk"), exe, "");
            string desk = ShortcutDir(Environment.SpecialFolder.DesktopDirectory), progs = ShortcutDir(Environment.SpecialFolder.Programs);
            foreach (string d in new[] { desk, progs }) { TryDelete(Path.Combine(d, EditorLnk)); TryDelete(Path.Combine(d, TvLnk)); }
            if (editor) { MakeShortcut(Path.Combine(desk, EditorLnk), exe, "/editor"); MakeShortcut(Path.Combine(progs, EditorLnk), exe, "/editor"); }
            else MakeShortcut(Path.Combine(progs, TvLnk), exe, "/instellingen");
            if (editor && shortcutRoot == null) RunHidden("schtasks.exe", "/delete /f /tn \"" + WatchdogTask + "\"");
            Process.Start(new ProcessStartInfo(exe, editor ? "/editor" : "/instellingen") { UseShellExecute = false, WorkingDirectory = target });
            return null;
        }
        catch (Exception ex) { return ex.Message; }
    }

    static string DoUninstall()
    {
        string target = InstallTarget;
        try
        {
            StopInstalled(target);
            if (shortcutRoot == null) RunHidden("schtasks.exe", "/delete /f /tn \"" + WatchdogTask + "\"");
            TryDelete(Path.Combine(ShortcutDir(Environment.SpecialFolder.Startup), "IntermixTV.lnk"));
            foreach (string d in new[] { ShortcutDir(Environment.SpecialFolder.DesktopDirectory), ShortcutDir(Environment.SpecialFolder.Programs) })
            { TryDelete(Path.Combine(d, EditorLnk)); TryDelete(Path.Combine(d, TvLnk)); }
            for (int i = 0; Directory.Exists(target); i++)
            {
                try { Directory.Delete(target, true); }
                catch { if (i >= 10) throw; Thread.Sleep(500); }
            }
            return null;
        }
        catch (Exception ex) { return ex.Message; }
    }

    static void TryDelete(string f) { try { if (File.Exists(f)) File.Delete(f); } catch { } }
}
