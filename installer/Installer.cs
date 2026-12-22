using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

static class Program {
    const string BASE_URL = "https://github.com/Sals96/discord-phoenix/releases/latest/download";
    const string VERSION_URL = BASE_URL + "/version.json";
    const string DOWNLOAD_URL = BASE_URL + "/discord-phoenix.zip";

#if INSTANCE2
    const bool IS_SECOND = true;
    const string APP_NAME = "Discord Phoenix 2";
    const string SETUP_TITLE = "Discord Phoenix 2";
#else
    const bool IS_SECOND = false;
    const string APP_NAME = "Discord Phoenix";
    const string SETUP_TITLE = "Discord Phoenix";
#endif

    static string InstallDir {
        get {
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(local, IS_SECOND ? "DiscordPhoenixApp2" : "DiscordPhoenixApp");
        }
    }

    static string DataDirLocal {
        get {
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(local, "DiscordPhoenixApp2_Data", "Local");
        }
    }

    static string DataDirRoaming {
        get {
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(local, "DiscordPhoenixApp2_Data", "Roaming");
        }
    }

    static string ExePath {
        get { return Path.Combine(InstallDir, IS_SECOND ? "DiscordDevelopment2.exe" : "DiscordDevelopment.exe"); }
    }

    static string VersionFile {
        get { return Path.Combine(InstallDir, "phoenix_version.txt"); }
    }

    [STAThread]
    static void Main(string[] args) {
        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls12;
        bool isLaunchMode = args.Length > 0 && string.Equals(args[0], "--launch", StringComparison.OrdinalIgnoreCase);

        if (isLaunchMode && File.Exists(ExePath)) {
            string localVer = File.Exists(VersionFile) ? File.ReadAllText(VersionFile).Trim() : "";
            string remoteVer = FetchRemoteVersion(3500);
            if (string.IsNullOrEmpty(remoteVer) || string.Equals(localVer, remoteVer, StringComparison.OrdinalIgnoreCase)) {
                LaunchApp();
                return;
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new InstallerForm(true, remoteVer));
            return;
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new InstallerForm(false, null));
    }

    static string FetchRemoteVersion(int timeoutMs) {
        try {
            var req = (HttpWebRequest)WebRequest.Create(VERSION_URL);
            req.UserAgent = "DiscordPhoenixUpdater/3.0";
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.AllowAutoRedirect = true;
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var reader = new StreamReader(resp.GetResponseStream())) {
                string json = reader.ReadToEnd();
                var m = Regex.Match(json, "\"version\"\\s*:\\s*\"([^\"]+)\"");
                if (m.Success) return m.Groups[1].Value.Trim();
            }
        } catch { }
        return null;
    }

    static void LaunchApp() {
        var psi = new ProcessStartInfo {
            FileName = ExePath,
            WorkingDirectory = InstallDir,
            UseShellExecute = false
        };
        if (IS_SECOND) {
            Directory.CreateDirectory(DataDirLocal);
            Directory.CreateDirectory(DataDirRoaming);
            psi.Arguments = "--multi-instance --secrets file";
            psi.EnvironmentVariables["LIBDISCORD_DATA_DIR"] = DataDirLocal;
            psi.EnvironmentVariables["LIBDISCORD_ROAMING_DIR"] = DataDirRoaming;
        }
        Process.Start(psi);
    }

    class InstallerForm : Form {
        Label titleLabel;
        Label statusLabel;
        Label detailLabel;
        ProgressBar progressBar;
        bool isUpdate;
        string targetVersion;

        public InstallerForm(bool isUpdate, string targetVersion) {
            this.isUpdate = isUpdate;
            this.targetVersion = targetVersion;

            Text = isUpdate ? (SETUP_TITLE + " - Auto Update") : (SETUP_TITLE + " Setup");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(440, 185);
            BackColor = Color.FromArgb(43, 45, 49);
            ForeColor = Color.FromArgb(242, 243, 245);
            Font = new Font("Segoe UI", 10F);

            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            titleLabel = new Label {
                Text = APP_NAME,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 20, 400, 36)
            };

            statusLabel = new Label {
                Text = isUpdate ? ("พบเวอร์ชันใหม่ (" + targetVersion + ") กำลังอัปเดต...") : "กำลังเตรียมการติดตั้ง...",
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.FromArgb(219, 222, 225),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 66, 400, 26)
            };

            progressBar = new ProgressBar {
                Bounds = new Rectangle(30, 102, 380, 22),
                Minimum = 0,
                Maximum = 100,
                Style = ProgressBarStyle.Continuous
            };

            detailLabel = new Label {
                Text = "",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(148, 155, 164),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 134, 400, 24)
            };

            Controls.AddRange(new Control[] { titleLabel, statusLabel, progressBar, detailLabel });
            Shown += async (s, e) => await RunInstall();
        }

        void SetUI(string status, string detail, int? pct = null, ProgressBarStyle? style = null) {
            if (InvokeRequired) {
                BeginInvoke((Action)(() => SetUI(status, detail, pct, style)));
                return;
            }
            if (status != null) statusLabel.Text = status;
            if (detail != null) detailLabel.Text = detail;
            if (style.HasValue) progressBar.Style = style.Value;
            if (pct.HasValue) {
                int v = Math.Max(0, Math.Min(100, pct.Value));
                progressBar.Value = v;
            }
        }

        static void KillInDir(string processName, string dir) {
            foreach (var proc in Process.GetProcessesByName(processName)) {
                try {
                    if (proc.MainModule != null && proc.MainModule.FileName.StartsWith(dir, StringComparison.OrdinalIgnoreCase)) {
                        proc.Kill();
                        proc.WaitForExit(3000);
                    }
                } catch { }
            }
        }

        static void PatchTrayGuidDynamic(string exePath) {
            byte[] data = File.ReadAllBytes(exePath);
            byte[] d1 = new byte[] { 0x80, 0x07, 0xAB, 0x38 };
            byte[] d4 = new byte[] { 0x17, 0x14, 0x31, 0xF0, 0xD2, 0x32, 0xCE, 0xBF };
            for (int i = 0; i <= data.Length - 24; i++) {
                if (data[i] == d1[0] && data[i + 1] == d1[1] && data[i + 2] == d1[2] && data[i + 3] == d1[3]) {
                    for (int k = 4; k <= 24 && i + k + 8 <= data.Length; k++) {
                        bool ok = true;
                        for (int j = 0; j < 8; j++) {
                            if (data[i + k + j] != d4[j]) { ok = false; break; }
                        }
                        if (ok) {
                            data[i] = 0x81;
                            File.WriteAllBytes(exePath, data);
                            return;
                        }
                    }
                }
            }
        }

        async Task RunInstall() {
            string tempZip = Path.Combine(Path.GetTempPath(), "discord-phoenix-setup-" + Guid.NewGuid().ToString("N") + ".zip");
            string installDir = InstallDir;
            string launcherPath = Path.Combine(installDir, "Launcher.exe");

            try {
                string ver = targetVersion ?? await Task.Run(() => FetchRemoteVersion(6000)) ?? "latest";

                SetUI((isUpdate ? "กำลังอัปเดต " : "กำลังดาวน์โหลด ") + APP_NAME + "...", "เชื่อมต่อเซิร์ฟเวอร์...", 0, ProgressBarStyle.Continuous);
                await Task.Run(() => DownloadFile(DOWNLOAD_URL, tempZip));

                SetUI("กำลังเตรียมโฟลเดอร์ติดตั้ง...", installDir, 0, ProgressBarStyle.Marquee);
                await Task.Run(() => {
                    KillInDir(IS_SECOND ? "DiscordDevelopment2" : "DiscordDevelopment", installDir);
                    Directory.CreateDirectory(installDir);
                    if (IS_SECOND) {
                        Directory.CreateDirectory(DataDirLocal);
                        Directory.CreateDirectory(DataDirRoaming);
                    }
                    foreach (var dir in Directory.GetDirectories(installDir)) {
                        try { Directory.Delete(dir, true); } catch { }
                    }
                    foreach (var file in Directory.GetFiles(installDir)) {
                        if (string.Equals(Path.GetFileName(file), "Launcher.exe", StringComparison.OrdinalIgnoreCase)) continue;
                        try { File.Delete(file); } catch { }
                    }
                });

                SetUI((isUpdate ? "กำลังอัปเดต " : "กำลังติดตั้ง ") + APP_NAME + "...", "แตกไฟล์โปรแกรม...", 0, ProgressBarStyle.Continuous);
                await Task.Run(() => {
                    ExtractZipWithProgress(tempZip, installDir);
                    if (IS_SECOND) {
                        string exeOld = Path.Combine(installDir, "DiscordDevelopment.exe");
                        string exeNew = ExePath;
                        if (File.Exists(exeNew)) File.Delete(exeNew);
                        File.Move(exeOld, exeNew);
                        PatchTrayGuidDynamic(exeNew);
                    }
                    File.WriteAllText(VersionFile, ver);

                    string selfPath = Application.ExecutablePath;
                    if (!string.Equals(Path.GetFullPath(selfPath), Path.GetFullPath(launcherPath), StringComparison.OrdinalIgnoreCase)) {
                        File.Copy(selfPath, launcherPath, true);
                    }
                });

                SetUI("กำลังสร้างไอคอนทางลัด...", "Desktop & Start Menu", 100, ProgressBarStyle.Continuous);
                string icoPath = Path.Combine(installDir, "app.ico");
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string programs = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                await Task.Run(() => {
                    CreateShortcut(Path.Combine(desktop, APP_NAME + ".lnk"), launcherPath, "--launch", installDir, icoPath);
                    CreateShortcut(Path.Combine(programs, APP_NAME + ".lnk"), launcherPath, "--launch", installDir, icoPath);
                });

                SetUI(isUpdate ? "อัปเดตเสร็จสมบูรณ์!" : "ติดตั้งเสร็จสมบูรณ์!", "กำลังเปิด " + APP_NAME + "...", 100, ProgressBarStyle.Continuous);
                LaunchApp();
                await Task.Delay(1000);
                Close();
            } catch (Exception ex) {
                if (isUpdate && File.Exists(ExePath)) {
                    LaunchApp();
                } else {
                    MessageBox.Show("ติดตั้งไม่สำเร็จ:\n" + ex.Message, SETUP_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                Close();
            } finally {
                try { if (File.Exists(tempZip)) File.Delete(tempZip); } catch { }
            }
        }

        void DownloadFile(string url, string dest) {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.UserAgent = "DiscordPhoenixSetup/3.0";
            req.Timeout = 30000;
            req.ReadWriteTimeout = 60000;
            req.AllowAutoRedirect = true;
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var stream = resp.GetResponseStream())
            using (var fs = new FileStream(dest, FileMode.Create, FileAccess.Write, FileShare.None, 262144)) {
                long total = resp.ContentLength;
                byte[] buf = new byte[262144];
                long readTotal = 0;
                int n;
                var sw = Stopwatch.StartNew();
                while ((n = stream.Read(buf, 0, buf.Length)) > 0) {
                    fs.Write(buf, 0, n);
                    readTotal += n;
                    if (sw.ElapsedMilliseconds >= 150 || readTotal == total) {
                        sw.Restart();
                        double mb = readTotal / (1024.0 * 1024.0);
                        if (total > 0) {
                            double totalMb = total / (1024.0 * 1024.0);
                            int pct = (int)((readTotal * 100L) / total);
                            SetUI(null, string.Format("{0:F1} MB / {1:F1} MB ({2}%)", mb, totalMb, pct), pct);
                        } else {
                            SetUI(null, string.Format("ดาวน์โหลดแล้ว {0:F1} MB", mb), null, ProgressBarStyle.Marquee);
                        }
                    }
                }
            }
        }

        void ExtractZipWithProgress(string zipPath, string destDir) {
            using (var archive = ZipFile.OpenRead(zipPath)) {
                int total = archive.Entries.Count;
                int done = 0;
                foreach (var entry in archive.Entries) {
                    string target = Path.Combine(destDir, entry.FullName);
                    string dir = Path.GetDirectoryName(target);
                    if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                    if (!string.IsNullOrEmpty(entry.Name)) {
                        entry.ExtractToFile(target, true);
                    }
                    done++;
                    int pct = total > 0 ? (done * 100) / total : 100;
                    SetUI(null, string.Format("แตกไฟล์ {0}/{1} ({2}%)", done, total, pct), pct);
                }
            }
        }

        static void CreateShortcut(string lnkPath, string targetPath, string args, string workDir, string iconPath) {
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            dynamic shell = Activator.CreateInstance(t);
            dynamic sc = shell.CreateShortcut(lnkPath);
            sc.TargetPath = targetPath;
            if (!string.IsNullOrEmpty(args)) sc.Arguments = args;
            sc.WorkingDirectory = workDir;
            if (File.Exists(iconPath)) sc.IconLocation = iconPath + ",0";
            sc.Save();
        }
    }
}
