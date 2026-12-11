// IntermixTV: het icoon in het systeemvak (naast de klok) en het instellingenvenster.
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

static partial class IntermixTV
{
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

    static Action<string> Notify = delegate (string msg) { };

    static readonly Color Petrol = Color.FromArgb(6, 39, 46), Blauw = Color.FromArgb(0, 174, 199), Navy = Color.FromArgb(38, 85, 102),
                          Licht = Color.FromArgb(246, 246, 246), Antraciet = Color.FromArgb(51, 51, 51), Grijs = Color.FromArgb(110, 110, 110);

    // ---------- Acties (vanuit menu en venster) ----------
    static void PlayNow() { if (Playing) return; PlayNowRequested = true; Log("Nu afspelen gekozen"); }

    static void PauseUntil(DateTime until)
    {
        SetIni("PauzeTot", until.ToString("yyyy-MM-dd HH:mm"));
        StopRequested = true;
        Log("Gepauzeerd tot " + until.ToString("dd-MM HH:mm"));
    }

    static void Resume() { SetIni("PauzeTot", ""); Log("Pauze opgeheven"); }

    static void SetVisitor(string name)
    {
        name = (name ?? "").Trim();
        SetIni("Bezoeker", name);
        SetIni("BezoekerDatum", name.Length > 0 ? DateTime.Today.ToString("yyyy-MM-dd") : "");
        ReloadRequested = true;
        Log(name.Length > 0 ? "Bezoeker ingesteld: " + name : "Bezoeker gewist");
    }

    static void SetPlayOnly(string file)
    {
        SetIni("Afspelen", file ?? "");
        ReloadRequested = true;
        Log(string.IsNullOrEmpty(file) ? "Afspelen: alles uit de map" : "Afspelen: alleen " + file);
    }

    static string[] MediaFiles()
    {
        try { return Directory.GetFiles(MediaDir).Where(IsMedia).Select(f => Path.GetFileName(f)).OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToArray(); }
        catch { return new string[0]; }
    }

    static string StatusText()
    {
        if (EditorOnly) return "Alleen de editor";
        if (Playing) return "Speelt nu af";
        if (!InScreenTime(DateTime.Now)) return OffText();
        DateTime p = PausedUntil();
        if (p > DateTime.Now)
            return p >= DateTime.Today.AddDays(1) ? "Gepauzeerd voor de rest van de dag" : "Gepauzeerd tot " + p.ToString("HH:mm");
        if (MediaFiles().Length == 0) return "Geen presentatie gevonden in de map";
        int min = GetInt("WachtMinuten", 5);
        return "Start na " + min + (min == 1 ? " minuut" : " minuten") + " zonder gebruik";
    }

    static Icon AppIcon()
    {
        string p = Path.Combine(Dir, "icoon.png");
        try { if (File.Exists(p)) using (Bitmap b = new Bitmap(p)) return Icon.FromHandle(b.GetHicon()); } catch { }
        return SystemIcons.Application;
    }

    static void OpenPath(string path)
    {
        try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show("Kan niet openen: " + path + "\n\n" + ex.Message, "Intermix TV"); }
    }

    // ---------- Systeemvak ----------
    static void RunTray(bool openSettings)
    {
        InitUi();
        WatchSession();
        Application.Run(new TrayApp(openSettings));
    }

    class TrayApp : ApplicationContext
    {
        readonly NotifyIcon icon = new NotifyIcon();
        readonly Control invoker = new Control();
        SettingsForm form;

        public TrayApp(bool openSettings)
        {
            IntPtr force = invoker.Handle; // maak het venster op deze (UI-)thread aan
            if (CoverAtStart) ThreadPool.QueueUserWorkItem(_ => { StartCoverThread(); ShowCover(CoverStartIdle, false); });
            InstallKeyHook();
            StartRemoteListener();

            ContextMenuStrip menu = new ContextMenuStrip();
            if (EditorOnly)
            {
                // Pc van marketing: alleen de editor
                ToolStripItem ed = menu.Items.Add("Dia's bewerken", null, delegate { OpenEditor(); });
                ed.Font = new Font(menu.Font, FontStyle.Bold);
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add("Afsluiten", null, delegate { Quit(); });
                icon.Icon = AppIcon(); icon.Text = "Intermix TV: dia's bewerken"; icon.ContextMenuStrip = menu;
                icon.MouseClick += delegate (object s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) OpenEditor(); };
                icon.Visible = true;
                ExitApp = delegate { try { invoker.BeginInvoke((Action)delegate { icon.Visible = false; Application.Exit(); }); } catch { } };
                Notify = delegate (string msg) { try { invoker.BeginInvoke((Action)delegate { icon.ShowBalloonTip(4000, "Intermix TV", msg, ToolTipIcon.Info); }); } catch { } };
                Listen(@"Local\IntermixTV-open", delegate { OpenEditor(); });
                Listen(@"Local\IntermixTV-nu", delegate { });
                Listen(@"Local\IntermixTV-editor", delegate { OpenEditor(); });
                if (openSettings) OpenEditor();
                return;
            }
            ToolStripItem open = menu.Items.Add("Instellingen openen", null, delegate { ShowSettings(); });
            open.Font = new Font(menu.Font, FontStyle.Bold);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Nu afspelen", null, delegate { PlayNow(); });
            menu.Items.Add("Stoppen", null, delegate { if (Presenting) StopPresenting(); else StopRequested = true; });
            menu.Items.Add("Dia's bewerken", null, delegate { OpenEditor(); });
            ToolStripMenuItem pause = new ToolStripMenuItem("Pauzeren");
            pause.DropDownItems.Add("30 minuten", null, delegate { PauseUntil(DateTime.Now.AddMinutes(30)); });
            pause.DropDownItems.Add("1 uur", null, delegate { PauseUntil(DateTime.Now.AddHours(1)); });
            pause.DropDownItems.Add("2 uur", null, delegate { PauseUntil(DateTime.Now.AddHours(2)); });
            pause.DropDownItems.Add("Rest van de dag", null, delegate { PauseUntil(DateTime.Today.AddDays(1)); });
            menu.Items.Add(pause);
            ToolStripMenuItem resume = new ToolStripMenuItem("Hervatten", null, delegate { Resume(); });
            menu.Items.Add(resume);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Afsluiten", null, delegate { Quit(); });
            menu.Opening += delegate { resume.Enabled = PausedUntil() > DateTime.Now; };

            icon.Icon = AppIcon();
            icon.Text = "Intermix TV";
            icon.ContextMenuStrip = menu;
            icon.MouseClick += delegate (object s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) ShowSettings(); };
            icon.Visible = true;
            ExitApp = delegate { try { invoker.BeginInvoke((Action)delegate { icon.Visible = false; Application.Exit(); }); } catch { } };

            Notify = delegate (string msg)
            {
                try { invoker.BeginInvoke((Action)delegate { icon.ShowBalloonTip(4000, "Intermix TV", msg, ToolTipIcon.Info); }); } catch { }
            };

            // Tweede keer starten (bijv. dubbelklik op de exe) opent het venster van de draaiende versie
            Listen(@"Local\IntermixTV-open", delegate { ShowSettings(); });
            Listen(@"Local\IntermixTV-nu", delegate { PlayNow(); });
            Listen(@"Local\IntermixTV-editor", delegate { OpenEditor(); });

            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 2000;
            t.Tick += delegate { string s = "Intermix TV: " + StatusText(); icon.Text = s.Length > 63 ? s.Substring(0, 63) : s; };
            t.Start();

            if (openSettings) ShowSettings();
        }

        void Listen(string name, Action action)
        {
            EventWaitHandle ev = new EventWaitHandle(false, EventResetMode.AutoReset, name);
            Thread th = new Thread(delegate ()
            {
                while (true) { ev.WaitOne(); try { invoker.BeginInvoke(action); } catch { } }
            });
            th.IsBackground = true; th.Start();
        }

        void ShowSettings()
        {
            // De instellingen staan in een pagina in dezelfde stijl als de editor; zonder Edge het oude venster
            if (FindEdge() != null && Port > 0) { try { OpenSettingsPage(); return; } catch (Exception ex) { Log("Instellingenpagina openen mislukt: " + ex.Message); } }
            if (form == null || form.IsDisposed) form = new SettingsForm();
            form.Show();
            if (form.WindowState == FormWindowState.Minimized) form.WindowState = FormWindowState.Normal;
            form.Activate();
        }

        void Quit()
        {
            if (MessageBox.Show(EditorOnly ? "Intermix TV afsluiten? Na het opnieuw opstarten staat het icoon er weer." : "Intermix TV afsluiten? De presentatie start dan niet meer vanzelf, tot de pc opnieuw opstart.",
                "Intermix TV", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            SetIni("Afgesloten", "ja");
            icon.Visible = false;
            try { if (Playing) StopShow(); } catch { }
            Log("Afgesloten via het menu");
            Application.Exit();
        }
    }

    // ---------- Instellingenvenster ----------
    class SettingsForm : Form
    {
        readonly Label status = new Label();
        readonly ComboBox media = new ComboBox(), pauseLen = new ComboBox();
        readonly TextBox visitor = new TextBox();
        readonly Label preview = new Label();
        readonly NumericUpDown wait = new NumericUpDown();
        readonly Button resumeBtn;
        bool loading;
        string mediaKey = "";

        public SettingsForm()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Intermix TV";
            Icon = AppIcon();
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.White;
            ForeColor = Antraciet;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(560, 732);

            // Kop
            Panel head = new Panel { BackColor = Petrol, Location = new Point(0, 0), Size = new Size(560, 92) };
            Controls.Add(head);
            head.Controls.Add(new Label { Text = "Intermix TV", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 17F), AutoSize = true, Location = new Point(28, 14) });
            status.ForeColor = Blauw; status.Font = new Font("Segoe UI Semibold", 10.5F); status.AutoSize = true; status.Location = new Point(31, 56);
            head.Controls.Add(status);

            int y = 116;

            // Presentatie
            Section("Presentatie", ref y);
            Button play = Btn("Nu afspelen", true, 28, y, 150);
            play.Click += delegate { PlayNow(); status.Text = "Presentatie wordt gestart…"; };
            pauseLen.DropDownStyle = ComboBoxStyle.DropDownList;
            pauseLen.Items.AddRange(new object[] { "30 minuten", "1 uur", "2 uur", "Rest van de dag" });
            pauseLen.SelectedIndex = 1; pauseLen.Location = new Point(194, y + 4); pauseLen.Width = 140;
            Controls.Add(pauseLen);
            Button pause = Btn("Pauzeren", false, 342, y, 96);
            pause.Click += delegate
            {
                DateTime until = pauseLen.SelectedIndex == 0 ? DateTime.Now.AddMinutes(30)
                               : pauseLen.SelectedIndex == 1 ? DateTime.Now.AddHours(1)
                               : pauseLen.SelectedIndex == 2 ? DateTime.Now.AddHours(2) : DateTime.Today.AddDays(1);
                PauseUntil(until); Refresh2();
            };
            resumeBtn = Btn("Hervatten", false, 446, y, 86);
            resumeBtn.Click += delegate { Resume(); Refresh2(); };
            y += 48;
            Hint("De presentatie stopt zodra iemand de muis of het toetsenbord gebruikt.", ref y);

            // Wat wordt er afgespeeld
            Section("Wat wordt er afgespeeld", ref y);
            media.DropDownStyle = ComboBoxStyle.DropDownList;
            media.Location = new Point(28, y); media.Width = 504;
            media.SelectedIndexChanged += delegate
            {
                if (loading) return;
                SetPlayOnly(media.SelectedIndex <= 0 ? "" : (string)media.SelectedItem);
            };
            Controls.Add(media);
            y += 38;
            Hint("Of kies hier één bestand uit de map om alleen dat af te spelen.", ref y);
            Button edit = Btn("Dia's bewerken", true, 28, y + 4, 150);
            edit.Click += delegate { OpenEditor(); };
            LinkLabel folder = Link("Map met presentaties openen", 196, y + 12);
            folder.LinkClicked += delegate { string src = Get("Bron", ""); if (src.Length > 0) OpenPath(src); };
            y += 56;

            // Bezoeker
            Section("Welkom heten", ref y);
            Controls.Add(new Label { Text = "Naam van de bezoeker of het bedrijf", AutoSize = true, Location = new Point(28, y) });
            y += 26;
            visitor.Location = new Point(28, y + 2); visitor.Width = 300;
            visitor.KeyDown += delegate (object s, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ApplyVisitor(); } };
            visitor.TextChanged += delegate { UpdatePreview(); };
            Controls.Add(visitor);
            Button show = Btn("Tonen", true, 338, y, 90);
            show.Click += delegate { ApplyVisitor(); };
            Button clear = Btn("Wissen", false, 436, y, 96);
            clear.Click += delegate { visitor.Text = ""; ApplyVisitor(); };
            y += 46;
            preview.AutoSize = false; preview.Location = new Point(28, y); preview.Size = new Size(504, 24); preview.ForeColor = Navy;
            Controls.Add(preview);
            y += 26;
            Hint("Het welkomstscherm verschijnt tussen de presentatie door en wordt aan het eind van de dag vanzelf gewist.", ref y);

            // Instellingen
            Section("Wachttijd", ref y);
            Controls.Add(new Label { Text = "Presentatie starten na", AutoSize = true, Location = new Point(28, y + 4) });
            wait.Minimum = 1; wait.Maximum = 120; wait.Width = 64; wait.Location = new Point(196, y + 1);
            wait.ValueChanged += delegate { if (!loading) { SetIni("WachtMinuten", ((int)wait.Value).ToString()); } };
            Controls.Add(wait);
            Controls.Add(new Label { Text = "minuten zonder gebruik", AutoSize = true, Location = new Point(268, y + 4) });
            y += 50;

            LinkLabel log = Link("Logboek openen", 28, y);
            log.LinkClicked += delegate { OpenPath(LogPath); };

            ResumeLayout(false);

            LoadValues();
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer { Interval = 1000 };
            t.Tick += delegate { Refresh2(); };
            t.Start();
            FormClosed += delegate { t.Stop(); t.Dispose(); };
        }

        void LoadValues()
        {
            loading = true;
            visitor.Text = Get("Bezoeker", "");
            decimal w = GetInt("WachtMinuten", 5); wait.Value = Math.Max(wait.Minimum, Math.Min(wait.Maximum, w));
            loading = false;
            Refresh2();
            UpdatePreview();
        }

        void Refresh2()
        {
            status.Text = StatusText();
            resumeBtn.Enabled = PausedUntil() > DateTime.Now;
            string[] files = MediaFiles();
            string only = Get("Afspelen", "");
            string key = string.Join("|", files) + "#" + only;
            if (key == mediaKey) return;
            mediaKey = key;
            loading = true;
            media.Items.Clear();
            media.Items.Add("Alle dia's, op volgorde");
            foreach (string f in files) media.Items.Add(f);
            int idx = only.Length > 0 ? Array.FindIndex(files, f => f.Equals(only, StringComparison.OrdinalIgnoreCase)) : -1;
            media.SelectedIndex = idx >= 0 ? idx + 1 : 0;
            loading = false;
        }

        void ApplyVisitor()
        {
            SetVisitor(visitor.Text);
            UpdatePreview();
        }

        void UpdatePreview()
        {
            string current = Get("Bezoeker", "");
            string typed = visitor.Text.Trim();
            if (typed.Length == 0 && current.Length == 0) preview.Text = "Er wordt nu geen welkomstscherm getoond.";
            else if (typed == current) preview.Text = "Op de tv: Welkom, " + current + "!";
            else preview.Text = "Druk op Tonen om \"Welkom, " + (typed.Length > 0 ? typed : "…") + "!\" op de tv te zetten.";
        }

        void Section(string title, ref int y)
        {
            Controls.Add(new Label { Text = title, Font = new Font("Segoe UI Semibold", 11.5F), ForeColor = Petrol, AutoSize = true, Location = new Point(26, y) });
            Controls.Add(new Label { BackColor = Color.FromArgb(225, 230, 232), Location = new Point(28, y + 30), Size = new Size(504, 1) });
            y += 42;
        }

        void Hint(string text, ref int y)
        {
            Label l = new Label { Text = text, ForeColor = Grijs, Font = new Font("Segoe UI", 9F), Location = new Point(28, y), Size = new Size(504, 36) };
            Controls.Add(l);
            y += text.Length > 80 ? 46 : 30;
        }

        Button Btn(string text, bool primary, int x, int y, int w)
        {
            Button b = new Button { Text = text, Location = new Point(x, y), Size = new Size(w, 34), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.BackColor = primary ? Blauw : Color.White;
            b.ForeColor = primary ? Color.White : Petrol;
            b.FlatAppearance.BorderSize = primary ? 0 : 1;
            b.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 204);
            if (primary) b.Font = new Font("Segoe UI Semibold", 10F);
            Controls.Add(b);
            return b;
        }

        LinkLabel Link(string text, int x, int y)
        {
            LinkLabel l = new LinkLabel { Text = text, AutoSize = true, Location = new Point(x, y), LinkColor = Navy, ActiveLinkColor = Blauw };
            Controls.Add(l);
            return l;
        }
    }
}
