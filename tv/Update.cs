// IntermixTV: zichzelf bijwerken vanuit een gedeelde map.
// Zet een nieuwe versie in de updatemap (standaard <Bron>\IntermixTV-programma, zie publiceer.cmd)
// en elke tv-pc neemt hem binnen een paar minuten over, zolang er geen presentatie speelt.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;

static partial class IntermixTV
{
    static volatile bool RestartAfterUpdate, ResumeAfterUpdate, WebUpdated;
    static Action ExitApp = delegate { };

    // Alleen deze bestanden worden overgenomen. Instellingen (ini), logboek en gegenereerde bestanden blijven van de pc zelf.
    static readonly string[] UpdateFiles = { "IntermixTV.exe", "player.html", "editor.html", "editor-oud.html", "instellingen.html", "installeren.html", "slides.js" };
    static bool IsUpdateFile(string rel)
    {
        string name = Path.GetFileName(rel), ext = Path.GetExtension(rel).ToLowerInvariant();
        if (name.StartsWith("~") || name.StartsWith(".")) return false;
        if (rel.Contains("\\")) return rel.StartsWith("fonts\\", StringComparison.OrdinalIgnoreCase) && (ext == ".otf" || ext == ".ttf" || ext == ".woff2");
        return UpdateFiles.Any(f => f.Equals(name, StringComparison.OrdinalIgnoreCase)) || ext == ".png";
    }

    static string UpdateDir()
    {
        string d = Get("UpdateMap", "");
        if (d.Length > 0) return d;
        string src = Get("Bron", "");
        return src.Length > 0 ? Path.Combine(src, "IntermixTV-programma") : "";
    }

    static bool IsDevFolder() { return File.Exists(Path.Combine(Dir, "IntermixTV.cs")); }

    static string Hash(string file)
    {
        using (SHA256 sha = SHA256.Create())
        using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            return Convert.ToBase64String(sha.ComputeHash(fs));
    }

    static bool SameFile(string a, string b)
    {
        if (!File.Exists(b)) return false;
        if (new FileInfo(a).Length != new FileInfo(b).Length) return false;
        return Hash(a) == Hash(b);
    }

    // Kijkt of er iets nieuws in de updatemap staat en neemt het over.
    // Geeft true terug als het programma zelf vervangen is en opnieuw moet starten.
    static bool CheckForUpdate()
    {
        if (!GetBool("Bijwerken", true) || IsDevFolder()) return false;
        string upd = UpdateDir();
        if (upd.Length == 0 || !Directory.Exists(upd)) return false;
        try
        {
            List<string> changed = new List<string>();
            foreach (string f in Directory.GetFiles(upd, "*", SearchOption.AllDirectories))
            {
                string rel = f.Substring(upd.TrimEnd('\\').Length + 1);
                if (!IsUpdateFile(rel)) continue;
                if (!SameFile(f, Path.Combine(Dir, rel))) changed.Add(rel);
            }
            if (changed.Count == 0) return false;

            // Eerst de nieuwe exe controleren, zodat een half gekopieerd of kapot bestand niets stukmaakt
            bool exe = changed.Any(r => r.Equals("IntermixTV.exe", StringComparison.OrdinalIgnoreCase));
            if (exe && Get("OvergeslagenUpdate", "") == Hash(Path.Combine(upd, "IntermixTV.exe")))
            {
                exe = false; changed.RemoveAll(r => r.Equals("IntermixTV.exe", StringComparison.OrdinalIgnoreCase));
                if (changed.Count == 0) return false;
            }
            string newExe = Path.Combine(Dir, "IntermixTV.nieuw.exe");
            if (exe)
            {
                File.Copy(Path.Combine(upd, "IntermixTV.exe"), newExe, true);
                try { AssemblyName.GetAssemblyName(newExe); }
                catch { File.Delete(newExe); Log("Update overgeslagen: IntermixTV.exe in de updatemap is geen geldig programma"); return false; }
            }

            foreach (string rel in changed)
            {
                if (rel.Equals("IntermixTV.exe", StringComparison.OrdinalIgnoreCase)) continue;
                string to = Path.Combine(Dir, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(to));
                File.Copy(Path.Combine(upd, rel), to + ".nieuw", true);
                if (File.Exists(to)) File.Delete(to);
                File.Move(to + ".nieuw", to);
            }

            if (exe)
            {
                // Een draaiend programma mag hernoemd worden, maar niet overschreven
                string self = Path.Combine(Dir, "IntermixTV.exe"), old = Path.Combine(Dir, "IntermixTV.oud.exe");
                if (File.Exists(old)) File.Delete(old);
                File.Move(self, old);
                File.Move(newExe, self);
            }
            Log("Bijgewerkt vanuit " + upd + ": " + string.Join(", ", changed));
            if (!exe) WebUpdated = true; // sjablonen e.d. nieuw: een lopende presentatie moet opnieuw laden
            return exe;
        }
        catch (Exception ex) { Log("Bijwerken mislukt: " + ex.Message); return false; }
    }

    // Kopie van het logboek op de NAS (IntermixTV-programma\logboeken\<pc-naam>.txt), zodat je het daar kunt lezen
    static void CopyLogToShare()
    {
        try
        {
            string upd = UpdateDir();
            if (upd.Length == 0 || !Directory.Exists(upd) || !File.Exists(LogPath)) return;
            string dir = Path.Combine(upd, "logboeken");
            Directory.CreateDirectory(dir);
            string[] lines;
            using (FileStream fs = new FileStream(LogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (StreamReader r = new StreamReader(fs)) lines = r.ReadToEnd().Split('\n');
            string text = string.Join("\n", lines.Skip(Math.Max(0, lines.Length - 500)));
            File.WriteAllText(Path.Combine(dir, Environment.MachineName + ".txt"), text);
        }
        catch { }
    }

    static void CleanupAfterUpdate()
    {
        string old = Path.Combine(Dir, "IntermixTV.oud.exe");
        for (int i = 0; i < 20 && File.Exists(old); i++)
        {
            try { File.Delete(old); } catch { System.Threading.Thread.Sleep(500); }
        }
    }

    // Start de nieuwe versie. Meldt die zich niet binnen 30 seconden, dan gaat de oude versie terug
    // en wordt deze update voortaan overgeslagen.
    static void StartNewVersion()
    {
        string self = Path.Combine(Dir, "IntermixTV.exe"), old = Path.Combine(Dir, "IntermixTV.oud.exe");
        using (System.Threading.EventWaitHandle ok = new System.Threading.EventWaitHandle(false, System.Threading.EventResetMode.ManualReset, @"Local\IntermixTV-bijgewerkt"))
        {
            ok.Reset(); // kan nog aan staan van een eerdere update
            Process p = null;
            try { p = Process.Start(new ProcessStartInfo(self, ResumeAfterUpdate ? "/na-update /nu" : "/na-update") { UseShellExecute = false, WorkingDirectory = Dir }); }
            catch (Exception ex) { Log("Nieuwe versie starten mislukt: " + ex.Message); }
            if (p != null && ok.WaitOne(30000)) return;

            Log("De nieuwe versie start niet goed; de vorige versie wordt teruggezet");
            try { if (p != null && !p.HasExited) p.Kill(); } catch { }
            try
            {
                System.Threading.Thread.Sleep(1000);
                SetIni("OvergeslagenUpdate", Hash(self));
                string bad = Path.Combine(Dir, "IntermixTV.kapot.exe");
                if (File.Exists(bad)) File.Delete(bad);
                File.Move(self, bad);
                File.Move(old, self);
                Process.Start(new ProcessStartInfo(self) { UseShellExecute = false, WorkingDirectory = Dir });
            }
            catch (Exception ex) { Log("Terugzetten mislukt: " + ex.Message); }
        }
    }

    static void SignalUpdated()
    {
        try { using (System.Threading.EventWaitHandle ev = System.Threading.EventWaitHandle.OpenExisting(@"Local\IntermixTV-bijgewerkt")) ev.Set(); } catch { }
    }
}
