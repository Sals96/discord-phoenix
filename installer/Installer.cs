using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

static class Program {
    const string BASE_URL = "https://github.com/Sals96/discord-phoenix/releases/latest/download";
    const string VERSION_URL = BASE_URL + "/version.json";
    const string DOWNLOAD_URL = BASE_URL + "/discord-phoenix.zip";
    const string LAUNCHER_VERSION = "5.7";

#if INSTANCE2
    const bool IS_SECOND = true;
    const string APP_NAME = "Discord Phoenix 2";
    const string SETUP_TITLE = "Discord Phoenix 2";
    const string UNINSTALL_KEY = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\DiscordPhoenix2";
    const string LAUNCHER_URL = BASE_URL + "/DiscordPhoenix2Setup.exe";
#else
    const bool IS_SECOND = false;
    const string APP_NAME = "Discord Phoenix";
    const string SETUP_TITLE = "Discord Phoenix";
    const string UNINSTALL_KEY = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\DiscordPhoenix";
    const string LAUNCHER_URL = BASE_URL + "/DiscordPhoenixSetup.exe";
#endif

    // Exact ASAPs logo vector paths (viewBox 0 0 512 338)
    const string ASAPS_P1 = "M 201.2 30.4 L 188.2 22.4 L 186.2 21.9 L 181.2 19.2 L 171.0 15.1 L 165.5 13.9 L 164.2 13.1 L 161.0 12.3 L 157.2 12.0 L 154.5 11.0 L 151.5 11.0 L 148.8 10.0 L 142.5 10.0 L 140.8 9.3 L 127.2 9.3 L 125.0 10.0 L 117.0 10.3 L 115.5 11.0 L 111.5 11.3 L 110.2 11.9 L 107.0 12.0 L 105.2 12.9 L 103.0 13.1 L 101.5 13.9 L 95.8 15.3 L 87.5 18.9 L 83.5 20.1 L 73.5 25.1 L 59.2 34.4 L 56.8 36.7 L 54.2 38.3 L 43.1 49.3 L 36.3 57.2 L 28.4 68.2 L 26.9 71.5 L 24.2 75.5 L 19.1 85.8 L 17.1 91.0 L 15.9 95.5 L 15.1 96.8 L 14.9 98.5 L 14.3 99.8 L 14.0 102.2 L 13.1 104.0 L 13.0 106.2 L 12.3 107.8 L 12.0 111.2 L 11.0 114.5 L 11.0 118.2 L 10.0 121.0 L 10.0 128.0 L 9.3 130.2 L 9.3 144.5 L 10.0 146.5 L 10.0 151.8 L 11.0 154.5 L 11.0 157.5 L 12.0 160.5 L 12.0 162.8 L 13.0 165.5 L 13.1 167.5 L 16.2 177.8 L 17.9 181.2 L 18.1 183.0 L 19.9 186.2 L 20.2 188.0 L 25.2 198.0 L 30.3 206.5 L 34.5 212.5 L 39.8 218.8 L 45.2 224.2 L 52.5 229.4 L 56.5 231.4 L 65.2 233.7 L 77.0 233.7 L 78.5 232.8 L 80.0 232.7 L 81.5 231.8 L 83.0 231.6 L 87.0 229.5 L 93.0 224.7 L 94.0 223.0 L 98.4 218.2 L 103.6 208.0 L 104.9 204.2 L 107.5 199.2 L 108.9 195.2 L 110.6 192.2 L 112.9 186.2 L 116.6 178.8 L 116.9 177.2 L 120.5 170.0 L 123.9 161.2 L 125.6 158.0 L 125.9 156.2 L 130.5 147.0 L 130.9 145.2 L 132.7 141.8 L 132.9 140.2 L 136.5 133.2 L 136.9 131.2 L 141.6 121.8 L 144.9 113.2 L 147.1 108.8 L 148.3 107.6 L 149.9 109.3 L 151.1 113.2 L 152.9 116.2 L 153.3 118.0 L 160.9 134.2 L 162.1 138.0 L 164.9 143.2 L 165.2 145.0 L 172.9 161.2 L 173.1 163.0 L 181.9 181.2 L 182.3 183.0 L 185.1 189.2 L 187.3 192.6 L 187.9 192.2 L 197.4 178.5 L 200.4 173.5 L 203.6 167.2 L 203.7 164.8 L 201.9 161.5 L 201.5 159.8 L 198.6 153.5 L 195.9 148.5 L 195.5 146.8 L 191.9 139.5 L 189.5 133.5 L 186.9 128.5 L 185.6 124.5 L 182.9 119.5 L 182.6 118.0 L 178.9 110.5 L 177.6 106.5 L 174.9 101.5 L 174.6 100.0 L 170.9 92.5 L 166.5 81.5 L 164.7 78.5 L 160.5 74.1 L 158.2 72.4 L 154.2 70.4 L 150.0 69.4 L 146.8 69.5 L 143.0 70.0 L 139.8 71.3 L 135.2 74.3 L 132.3 77.2 L 130.1 80.5 L 124.2 93.8 L 123.9 95.5 L 122.1 98.5 L 120.9 102.5 L 114.1 116.8 L 113.9 118.5 L 111.2 123.5 L 109.9 127.5 L 107.2 132.8 L 106.9 134.5 L 104.1 139.8 L 103.9 141.5 L 102.1 144.5 L 99.9 150.5 L 94.1 162.8 L 92.9 166.5 L 86.1 180.8 L 85.9 182.5 L 83.2 187.5 L 81.9 191.5 L 76.0 203.2 L 73.5 205.9 L 71.2 206.2 L 66.2 205.9 L 64.0 204.7 L 60.5 201.5 L 58.0 198.8 L 52.9 191.5 L 49.9 186.5 L 44.9 176.5 L 44.5 174.8 L 42.9 171.5 L 41.6 166.8 L 40.8 165.2 L 39.7 159.5 L 38.8 157.2 L 38.7 154.8 L 37.8 152.5 L 37.5 146.0 L 36.8 144.0 L 36.8 127.5 L 37.5 125.8 L 37.8 119.2 L 38.5 117.8 L 39.8 110.2 L 40.8 106.5 L 41.6 105.0 L 41.8 103.5 L 42.6 102.0 L 42.8 100.5 L 44.6 96.8 L 44.9 95.2 L 49.6 87.2 L 50.9 84.3 L 54.4 79.5 L 55.1 78.0 L 58.0 74.0 L 62.5 69.2 L 74.0 58.0 L 87.2 48.9 L 100.2 42.9 L 109.2 39.9 L 111.8 39.7 L 113.5 38.8 L 117.0 38.5 L 118.5 37.8 L 124.8 37.5 L 126.8 36.8 L 139.2 36.8 L 141.2 37.5 L 148.2 37.8 L 150.8 38.7 L 153.2 38.8 L 155.0 39.7 L 157.5 39.9 L 161.8 41.6 L 166.5 42.9 L 180.8 50.0 L 190.5 56.9 L 196.2 62.2 L 198.0 63.3 L 202.7 68.0 L 213.7 83.0 L 220.9 96.2 L 221.3 98.0 L 223.9 103.2 L 224.1 105.0 L 224.9 106.2 L 227.1 113.2 L 227.5 113.6 L 228.6 112.2 L 231.6 105.8 L 231.9 104.3 L 233.4 102.2 L 233.9 100.2 L 238.5 91.0 L 238.9 89.2 L 240.6 86.2 L 243.1 80.8 L 243.1 80.0 L 240.6 74.8 L 238.9 72.5 L 236.2 67.2 L 232.5 61.5 L 225.5 52.2 L 217.8 43.8 L 216.0 42.7 L 210.5 37.3 Z";
    const string ASAPS_P2 = "M 478.4 60.2 L 472.7 53.3 L 469.0 49.7 L 468.2 48.0 L 460.8 40.5 L 458.0 38.7 L 452.5 33.5 L 449.3 31.9 L 446.5 29.5 L 441.2 26.1 L 430.2 20.2 L 428.2 19.9 L 423.2 17.4 L 418.2 15.9 L 417.0 15.1 L 411.5 13.9 L 410.2 13.1 L 408.5 12.9 L 407.2 12.3 L 402.5 12.0 L 400.5 11.0 L 397.5 10.9 L 395.8 10.0 L 389.8 10.0 L 387.5 9.3 L 371.0 9.3 L 369.2 10.0 L 363.5 10.0 L 361.5 11.0 L 358.2 11.0 L 356.2 12.0 L 351.8 12.3 L 350.5 12.9 L 348.8 13.1 L 347.2 13.9 L 341.8 15.1 L 333.5 18.1 L 330.5 19.9 L 328.8 20.1 L 318.5 25.4 L 313.5 28.9 L 312.2 29.3 L 300.0 38.5 L 291.7 46.7 L 290.4 47.5 L 283.5 55.2 L 275.4 66.5 L 271.9 73.5 L 269.1 77.5 L 260.1 95.5 L 258.9 99.5 L 255.1 106.5 L 252.3 112.8 L 251.9 114.5 L 248.1 121.8 L 247.9 123.5 L 245.1 128.5 L 243.9 132.5 L 240.1 139.5 L 237.3 145.8 L 236.9 147.5 L 234.2 152.5 L 233.9 154.5 L 230.1 161.5 L 227.9 167.5 L 226.7 169.0 L 222.9 177.5 L 219.1 183.5 L 217.9 186.5 L 216.2 188.5 L 214.9 191.5 L 206.7 203.7 L 204.3 206.2 L 202.7 208.7 L 191.7 219.7 L 189.2 221.3 L 179.7 229.7 L 173.2 234.3 L 170.8 236.7 L 158.2 246.3 L 155.8 248.7 L 145.2 256.5 L 135.7 264.7 L 134.3 265.3 L 128.3 270.1 L 125.7 272.7 L 124.2 273.3 L 121.8 275.7 L 119.2 277.3 L 115.7 280.7 L 107.0 287.1 L 106.0 286.9 L 105.6 286.0 L 105.6 245.6 L 105.0 245.6 L 98.5 249.9 L 93.3 252.1 L 92.5 252.9 L 87.8 254.1 L 86.2 254.9 L 79.3 256.3 L 79.0 257.5 L 79.0 317.2 L 81.3 322.5 L 85.3 326.5 L 89.0 328.5 L 95.8 328.7 L 99.8 327.6 L 101.2 326.8 L 107.0 322.0 L 108.4 321.4 L 117.0 314.0 L 118.5 313.4 L 132.0 302.1 L 133.5 301.4 L 137.5 298.2 L 142.0 294.0 L 143.5 293.4 L 156.0 283.0 L 157.8 282.2 L 166.0 275.0 L 172.5 270.5 L 175.0 268.0 L 182.5 262.5 L 190.0 256.0 L 196.5 251.5 L 206.0 243.0 L 208.5 241.5 L 218.0 232.0 L 219.9 229.3 L 227.7 220.2 L 230.4 216.5 L 231.0 215.0 L 235.4 209.5 L 238.9 203.2 L 240.6 201.2 L 242.9 196.2 L 244.5 194.0 L 258.6 165.2 L 259.9 161.2 L 262.6 156.2 L 264.9 150.2 L 266.4 148.2 L 266.9 146.2 L 269.5 141.2 L 270.9 137.2 L 273.5 132.2 L 274.9 128.2 L 277.6 123.2 L 280.5 117.0 L 280.9 115.2 L 284.6 108.0 L 284.9 106.2 L 292.9 90.2 L 296.4 85.2 L 297.9 82.3 L 302.4 76.5 L 303.0 75.0 L 308.0 69.8 L 309.0 68.0 L 314.0 63.0 L 315.8 62.0 L 322.0 56.0 L 323.5 55.4 L 331.2 49.9 L 338.2 45.9 L 342.2 44.6 L 345.2 42.9 L 347.8 42.5 L 351.5 40.8 L 357.2 39.7 L 359.2 38.8 L 361.8 38.6 L 363.5 37.8 L 372.8 37.5 L 375.2 36.8 L 385.0 36.8 L 387.0 37.5 L 395.0 37.8 L 397.0 38.7 L 399.5 38.8 L 401.5 39.7 L 407.2 40.8 L 411.8 42.7 L 413.5 42.9 L 427.5 49.9 L 433.5 53.9 L 438.8 58.0 L 450.5 69.8 L 457.7 79.0 L 465.9 93.2 L 469.0 101.2 L 471.1 108.8 L 471.9 110.0 L 471.7 111.5 L 472.1 114.0 L 472.9 115.5 L 473.0 118.5 L 474.0 120.5 L 474.3 129.5 L 475.0 131.5 L 475.0 141.0 L 474.3 143.0 L 473.9 153.2 L 473.1 154.8 L 472.9 157.2 L 472.3 158.5 L 470.9 165.2 L 470.1 166.8 L 468.9 172.2 L 467.1 175.5 L 466.9 177.5 L 462.9 185.5 L 459.4 190.5 L 457.9 193.5 L 456.3 195.3 L 455.7 196.7 L 451.5 201.2 L 450.5 203.0 L 441.7 211.7 L 432.5 218.9 L 426.5 222.1 L 424.5 223.9 L 422.2 224.6 L 418.5 226.9 L 416.5 227.1 L 413.5 228.9 L 408.8 230.3 L 405.2 231.9 L 401.8 232.3 L 400.5 232.9 L 398.8 233.1 L 397.2 233.9 L 395.0 234.0 L 392.2 235.0 L 386.5 235.2 L 366.5 235.0 L 364.8 234.3 L 360.5 233.9 L 359.2 233.1 L 356.0 232.3 L 352.5 231.9 L 349.0 230.3 L 344.2 228.9 L 332.2 222.9 L 323.0 216.7 L 319.0 213.7 L 307.0 201.7 L 297.1 187.8 L 292.0 177.8 L 289.6 171.5 L 287.9 168.5 L 286.7 163.8 L 285.8 162.2 L 285.5 159.4 L 284.2 160.8 L 283.9 162.5 L 281.1 167.5 L 278.3 173.8 L 277.9 175.5 L 273.1 184.5 L 269.1 194.2 L 274.3 204.2 L 282.0 215.2 L 284.7 218.0 L 286.5 220.8 L 300.2 234.2 L 311.2 242.4 L 321.5 248.6 L 333.5 254.4 L 338.5 255.9 L 341.8 257.4 L 345.2 257.8 L 349.8 259.7 L 358.2 260.8 L 360.2 261.7 L 364.0 261.8 L 365.8 262.5 L 388.2 262.7 L 393.8 262.5 L 395.5 261.8 L 399.0 261.7 L 400.5 260.8 L 408.5 259.7 L 423.8 254.6 L 438.2 247.6 L 445.5 243.2 L 452.4 238.4 L 459.2 232.7 L 469.7 222.5 L 472.0 219.0 L 475.7 215.2 L 483.4 204.5 L 491.4 189.2 L 491.9 187.2 L 494.7 181.0 L 494.9 179.2 L 496.6 175.8 L 497.9 170.2 L 498.7 168.5 L 498.8 166.5 L 499.5 165.2 L 499.8 160.5 L 500.6 159.0 L 500.8 155.2 L 501.7 153.2 L 501.8 148.8 L 502.5 146.5 L 502.5 128.0 L 501.8 126.2 L 501.7 120.0 L 500.8 118.2 L 500.7 114.2 L 499.8 112.2 L 499.4 107.5 L 498.8 106.2 L 498.6 104.5 L 497.8 103.2 L 497.7 101.2 L 496.9 99.5 L 496.7 97.8 L 495.8 96.2 L 494.6 91.8 L 493.8 90.2 L 493.7 88.8 L 486.4 73.5 Z";
    const string ASAPS_P3 = "M 350.0 88.0 L 348.0 88.7 L 344.1 92.5 L 343.3 96.0 L 343.3 175.2 L 344.1 179.2 L 347.3 182.7 L 350.5 184.4 L 354.0 184.4 L 358.2 182.4 L 363.2 178.9 L 368.5 176.2 L 386.2 164.9 L 394.2 160.4 L 399.2 156.9 L 402.5 155.2 L 407.2 151.9 L 421.5 143.4 L 423.6 141.2 L 424.7 139.0 L 425.4 135.8 L 424.8 134.2 L 424.6 132.0 L 423.8 130.5 L 419.2 126.4 L 406.2 118.9 L 404.2 117.1 L 396.2 112.9 L 391.5 109.4 L 388.2 107.9 L 378.2 101.9 L 373.2 98.4 L 368.2 95.9 L 360.2 90.4 L 358.3 89.9 L 356.0 88.3 Z";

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
        ServicePointManager.DefaultConnectionLimit = 16;
        ServicePointManager.Expect100Continue = false;
        if (args.Length >= 2 && string.Equals(args[0], "--screenshot", StringComparison.OrdinalIgnoreCase)) {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var f = new InstallerForm(false, null, true)) {
                f.SavePreviewPng(args[1]);
            }
            return;
        }
        if (args.Length >= 1 && string.Equals(args[0], "--preview", StringComparison.OrdinalIgnoreCase)) {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new InstallerForm(false, null, false, true));
            return;
        }
        if (args.Length >= 1 && string.Equals(args[0], "--uninstall", StringComparison.OrdinalIgnoreCase)) {
            RunUninstall();
            return;
        }
        if (args.Length >= 1 && string.Equals(args[0], "--finish-self-update", StringComparison.OrdinalIgnoreCase)) {
            FinishSelfUpdate();
            return;
        }
        bool isLaunchMode = args.Length > 0 && string.Equals(args[0], "--launch", StringComparison.OrdinalIgnoreCase);

        if (isLaunchMode && File.Exists(ExePath)) {
            CleanupTempLauncher();
            string localVer = File.Exists(VersionFile) ? File.ReadAllText(VersionFile).Trim() : "";
            string remoteVer, remoteLauncherVer;
            FetchRemoteInfo(3500, out remoteVer, out remoteLauncherVer);

            // Self-update Launcher.exe if a newer launcher_version is published
            if (!string.IsNullOrEmpty(remoteLauncherVer) &&
                !string.Equals(remoteLauncherVer, LAUNCHER_VERSION, StringComparison.OrdinalIgnoreCase)) {
                if (TryDownloadAndSwapLauncher()) return;
            }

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

    static void CleanupTempLauncher() {
        try {
            string tmp = Path.Combine(InstallDir, "Launcher.new.exe");
            if (File.Exists(tmp)) File.Delete(tmp);
        } catch { }
    }

    static bool TryDownloadAndSwapLauncher() {
        try {
            string tmp = Path.Combine(InstallDir, "Launcher.new.exe");
            var req = (HttpWebRequest)WebRequest.Create(LAUNCHER_URL);
            req.UserAgent = "DiscordPhoenixUpdater/5.1";
            req.Timeout = 10000;
            req.ReadWriteTimeout = 15000;
            req.AllowAutoRedirect = true;
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var stream = resp.GetResponseStream())
            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None)) {
                stream.CopyTo(fs);
            }
            if (new FileInfo(tmp).Length > 50000) {
                Process.Start(new ProcessStartInfo {
                    FileName = tmp,
                    Arguments = "--finish-self-update",
                    WorkingDirectory = InstallDir,
                    UseShellExecute = false
                });
                return true;
            }
        } catch { }
        return false;
    }

    static void FinishSelfUpdate() {
        string installDir = InstallDir;
        string launcherPath = Path.Combine(installDir, "Launcher.exe");
        string selfPath = Application.ExecutablePath;
        for (int i = 0; i < 15; i++) {
            try {
                File.Copy(selfPath, launcherPath, true);
                break;
            } catch {
                Thread.Sleep(200);
            }
        }
        try {
            string ver = File.Exists(VersionFile) ? File.ReadAllText(VersionFile).Trim() : "latest";
            string icoPath = Path.Combine(installDir, "app.ico");
            RegisterUninstallEntry(installDir, launcherPath, icoPath, ver);
            if (IS_SECOND && File.Exists(ExePath)) {
                InstallerForm.PatchTrayGuidDynamic(ExePath);
            }
        } catch { }
        try {
            Process.Start(new ProcessStartInfo {
                FileName = launcherPath,
                Arguments = "--launch",
                WorkingDirectory = installDir,
                UseShellExecute = false
            });
        } catch { }
    }

    static void FetchRemoteInfo(int timeoutMs, out string appVer, out string launcherVer) {
        appVer = null;
        launcherVer = null;
        try {
            var req = (HttpWebRequest)WebRequest.Create(VERSION_URL);
            req.UserAgent = "DiscordPhoenixUpdater/5.1";
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.AllowAutoRedirect = true;
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var reader = new StreamReader(resp.GetResponseStream())) {
                string json = reader.ReadToEnd();
                var m1 = Regex.Match(json, "\"version\"\\s*:\\s*\"([^\"]+)\"");
                if (m1.Success) appVer = m1.Groups[1].Value.Trim();
                var m2 = Regex.Match(json, "\"launcher_version\"\\s*:\\s*\"([^\"]+)\"");
                if (m2.Success) launcherVer = m2.Groups[1].Value.Trim();
            }
        } catch { }
    }

    static string FetchRemoteVersion(int timeoutMs) {
        string appVer, launcherVer;
        FetchRemoteInfo(timeoutMs, out appVer, out launcherVer);
        return appVer;
    }

    static void RunUninstall() {
        var res = MessageBox.Show(
            "ต้องการถอนการติดตั้ง " + APP_NAME + " ออกจากเครื่องหรือไม่?",
            APP_NAME + " Uninstall",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );
        if (res != DialogResult.Yes) return;

        string installDir = InstallDir;
        foreach (var proc in Process.GetProcessesByName(IS_SECOND ? "DiscordDevelopment2" : "DiscordDevelopment")) {
            try {
                if (proc.MainModule != null && proc.MainModule.FileName.StartsWith(installDir, StringComparison.OrdinalIgnoreCase)) {
                    proc.Kill();
                    proc.WaitForExit(3000);
                }
            } catch { }
        }

        try {
            string desktopLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), APP_NAME + ".lnk");
            string startLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), APP_NAME + ".lnk");
            if (File.Exists(desktopLnk)) File.Delete(desktopLnk);
            if (File.Exists(startLnk)) File.Delete(startLnk);
        } catch { }

        try {
            Registry.CurrentUser.DeleteSubKeyTree(UNINSTALL_KEY, false);
        } catch { }

        try {
            Process.Start(new ProcessStartInfo {
                FileName = "cmd.exe",
                Arguments = "/c ping 127.0.0.1 -n 2 >nul & rmdir /s /q \"" + installDir + "\"",
                WindowStyle = ProcessWindowStyle.Hidden,
                CreateNoWindow = true,
                UseShellExecute = false
            });
        } catch { }

        MessageBox.Show("ถอนการติดตั้ง " + APP_NAME + " เรียบร้อยแล้ว", APP_NAME + " Uninstall", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    static void RegisterUninstallEntry(string installDir, string launcherPath, string icoPath, string ver) {
        try {
            using (var key = Registry.CurrentUser.CreateSubKey(UNINSTALL_KEY)) {
                if (key == null) return;
                key.SetValue("DisplayName", APP_NAME, RegistryValueKind.String);
                key.SetValue("DisplayIcon", icoPath, RegistryValueKind.String);
                key.SetValue("DisplayVersion", ver, RegistryValueKind.String);
                key.SetValue("Publisher", "ASAPs", RegistryValueKind.String);
                key.SetValue("InstallLocation", installDir, RegistryValueKind.String);
                key.SetValue("UninstallString", "\"" + launcherPath + "\" --uninstall", RegistryValueKind.String);
                key.SetValue("EstimatedSize", 740000, RegistryValueKind.DWord);
                key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            }
        } catch { }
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
        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        [DllImport("user32.dll")]
        static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wp, int lp);

        readonly GraphicsPath logoPath;
        readonly GraphicsPath discordPath;
        readonly System.Windows.Forms.Timer animTimer;
        readonly Stopwatch clock = Stopwatch.StartNew();

        string statusText;
        string detailText = "";
        float progress = 0f;
        bool indeterminate = true;

        readonly bool isUpdate;
        readonly string targetVersion;
        readonly bool previewMode;
        readonly bool liveDemo;

        public InstallerForm(bool isUpdate, string targetVersion, bool previewMode = false, bool liveDemo = false) {
            this.isUpdate = isUpdate;
            this.targetVersion = targetVersion;
            this.previewMode = previewMode;
            this.liveDemo = liveDemo;
            this.statusText = previewMode ? "Downloading..." : (isUpdate ? ("Updating to " + targetVersion + "...") : "Starting setup...");
            if (previewMode) {
                this.detailText = "248.4 MB / 713.8 MB · 35%";
                this.progress = 0.35f;
                this.indeterminate = false;
            }

            Text = SETUP_TITLE;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(272, 112);
            BackColor = Color.FromArgb(16, 18, 26);
            DoubleBuffered = true;
            ShowInTaskbar = true;
            if (liveDemo) TopMost = true;

            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            logoPath = BuildAsapsPath();
            discordPath = BuildDiscordVectorPath();

            animTimer = new System.Windows.Forms.Timer { Interval = 16 };
            animTimer.Tick += (s, e) => Invalidate();
            if (!previewMode) animTimer.Start();

            KeyPreview = true;
            KeyDown += (s, e) => { if (liveDemo && e.KeyCode == Keys.Escape) Close(); };
            DoubleClick += (s, e) => { if (liveDemo) Close(); };

            MouseDown += (s, e) => {
                if (e.Button == MouseButtons.Left) {
                    ReleaseCapture();
                    SendMessage(Handle, 0xA1, 0x2, 0);
                }
            };

            if (liveDemo) {
                Shown += async (s, e) => await RunLiveDemo();
            } else if (!previewMode) {
                Shown += async (s, e) => await RunInstall();
            }
        }

        async Task RunLiveDemo() {
            while (!IsDisposed) {
                SetUI("Checking latest version...", "Press Esc or double-click to close", 0f, true);
                await Task.Delay(1800);
                for (int i = 0; i <= 100; i += 2) {
                    if (IsDisposed) return;
                    double mb = 713.8 * i / 100.0;
                    double spd = 42.0 + Math.Sin(i * 0.25) * 6.5;
                    SetUI("Downloading...", string.Format("{0:F1} / 713.8 MB · {1}% · {2:F1} MB/s", mb, i, spd), i / 100f, false);
                    await Task.Delay(55);
                }
                for (int i = 0; i <= 100; i += 5) {
                    if (IsDisposed) return;
                    SetUI("Installing...", string.Format("{0}/120 · {1}%", (i * 120) / 100, i), i / 100f, false);
                    await Task.Delay(65);
                }
                SetUI("Starting Discord Phoenix...", "v2.0.102043", 1f, false);
                await Task.Delay(1800);
            }
        }

        public void SavePreviewPng(string outPath) {
            CreateControl();
            using (var bmp = new Bitmap(ClientSize.Width, ClientSize.Height)) {
                DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                bmp.Save(outPath, System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);
            // Windows 11 native rounded corners + disable system 1px border
            int pref = 2; // DWMWCP_ROUND
            int noBorder = unchecked((int)0xFFFFFFFE); // DWMWA_COLOR_NONE
            try { DwmSetWindowAttribute(Handle, 33, ref pref, sizeof(int)); } catch { }
            try { DwmSetWindowAttribute(Handle, 34, ref noBorder, sizeof(int)); } catch { }
            // Fallback rounded region for Windows 10
            using (var rgnPath = RoundedRect(new RectangleF(0, 0, Width, Height), 12f)) {
                Region = new Region(rgnPath);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e) {
            animTimer.Stop();
            animTimer.Dispose();
            logoPath.Dispose();
            discordPath.Dispose();
            base.OnFormClosed(e);
        }

        // Razor-sharp vector Discord Clyde mark (normalized to viewBox 0 0 127.14 96.36)
        static GraphicsPath BuildDiscordVectorPath() {
            var gp = new GraphicsPath(FillMode.Alternate);
            // Outer silhouette (cubic Bezier curves from official Clyde SVG)
            gp.StartFigure();
            gp.AddBezier(107.70f, 8.07f, 99.64f, 4.37f, 90.89f, 1.65f, 81.47f, 0.00f);
            gp.AddBezier(81.47f, 0.00f, 80.34f, 2.02f, 79.02f, 4.74f, 78.11f, 6.83f);
            gp.AddBezier(78.11f, 6.83f, 68.42f, 5.38f, 58.78f, 5.38f, 49.00f, 6.83f);
            gp.AddBezier(49.00f, 6.83f, 48.09f, 4.74f, 46.74f, 2.02f, 45.64f, 0.00f);
            gp.AddBezier(45.64f, 0.00f, 36.22f, 1.65f, 27.47f, 4.38f, 19.39f, 8.09f);
            gp.AddBezier(19.39f, 8.09f, 2.79f, 32.65f, -1.71f, 56.60f, 0.54f, 80.21f);
            gp.AddBezier(0.54f, 80.21f, 11.27f, 88.14f, 21.66f, 92.95f, 32.71f, 96.36f);
            gp.AddBezier(32.71f, 96.36f, 35.30f, 92.81f, 37.61f, 89.07f, 39.60f, 85.25f);
            gp.AddBezier(39.60f, 85.25f, 35.81f, 83.82f, 32.18f, 82.09f, 28.75f, 80.07f);
            gp.AddBezier(28.75f, 80.07f, 29.66f, 79.41f, 30.55f, 78.73f, 31.41f, 78.07f);
            gp.AddBezier(31.41f, 78.07f, 52.32f, 87.75f, 74.82f, 87.75f, 95.73f, 78.07f);
            gp.AddBezier(95.73f, 78.07f, 96.60f, 78.78f, 97.49f, 79.46f, 98.39f, 80.07f);
            gp.AddBezier(98.39f, 80.07f, 94.96f, 82.10f, 91.32f, 83.83f, 87.52f, 85.26f);
            gp.AddBezier(87.52f, 85.26f, 89.51f, 89.08f, 91.82f, 92.82f, 94.41f, 96.36f);
            gp.AddBezier(94.41f, 96.36f, 105.47f, 92.95f, 115.87f, 88.14f, 126.60f, 80.22f);
            gp.AddBezier(126.60f, 80.22f, 129.24f, 52.84f, 122.09f, 29.11f, 107.70f, 8.07f);
            gp.CloseFigure();
            // Left & right eyes (cut out cleanly via FillMode.Alternate)
            gp.AddEllipse(31.0f, 40.26f, 22.89f, 25.43f);
            gp.AddEllipse(73.25f, 40.26f, 22.87f, 25.43f);
            return gp;
        }

        static GraphicsPath BuildAsapsPath() {
            var gp = new GraphicsPath(FillMode.Winding);
            AddPoly(gp, ASAPS_P1);
            AddPoly(gp, ASAPS_P2);
            AddPoly(gp, ASAPS_P3);
            return gp;
        }

        static void AddPoly(GraphicsPath gp, string d) {
            var tokens = d.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var pts = new List<PointF>();
            int i = 0;
            while (i < tokens.Length) {
                string t = tokens[i];
                if (t == "M" || t == "L") {
                    float x = float.Parse(tokens[i + 1], CultureInfo.InvariantCulture);
                    float y = float.Parse(tokens[i + 2], CultureInfo.InvariantCulture);
                    pts.Add(new PointF(x, y));
                    i += 3;
                } else {
                    i++;
                }
            }
            if (pts.Count >= 3) gp.AddPolygon(pts.ToArray());
        }

        static GraphicsPath RoundedRect(RectangleF r, float radius) {
            float d = radius * 2f;
            var gp = new GraphicsPath();
            gp.AddArc(r.X, r.Y, d, d, 180, 90);
            gp.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            gp.CloseFigure();
            return gp;
        }

        protected override void OnPaint(PaintEventArgs e) {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float t = (float)clock.Elapsed.TotalSeconds;
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            // 1. Deep dark background with subtle ambient glow behind left app icon
            using (var bgBrush = new LinearGradientBrush(new Rectangle(0, 0, w, h),
                Color.FromArgb(20, 23, 33), Color.FromArgb(13, 15, 22), 135f)) {
                g.FillRectangle(bgBrush, 0, 0, w, h);
            }
            using (var glowPath = new GraphicsPath()) {
                glowPath.AddEllipse(-20f, 12f, 128f, 112f);
                using (var pgb = new PathGradientBrush(glowPath)) {
                    int glowAlpha = (int)(36 + 10 * Math.Sin(t * 2.2));
                    pgb.CenterColor = Color.FromArgb(glowAlpha, 88, 101, 242);
                    pgb.SurroundColors = new[] { Color.FromArgb(0, 88, 101, 242) };
                    g.FillPath(pgb, glowPath);
                }
            }

            // 2. Top-left brand header: ASAPs mini logo + "ASAPs Installed"
            float miniScale = 0.036f; // ~18.4 x 12.2 px
            var state = g.Save();
            g.TranslateTransform(14f, 11f);
            g.ScaleTransform(miniScale, miniScale);
            float sweep = (t * 0.6f) % 2.0f;
            float gx1 = -200f + sweep * 512f;
            using (var grad = new LinearGradientBrush(
                new PointF(gx1, 0f), new PointF(gx1 + 520f, 340f),
                Color.FromArgb(125, 211, 252), Color.White)) {
                var cb = new ColorBlend(3);
                cb.Colors = new[] {
                    Color.FromArgb(125, 211, 252),
                    Color.FromArgb(165, 180, 252),
                    Color.White
                };
                cb.Positions = new[] { 0f, 0.5f, 1f };
                grad.InterpolationColors = cb;
                grad.WrapMode = WrapMode.TileFlipXY;
                g.FillPath(grad, logoPath);
            }
            g.Restore(state);

            var sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            using (var fBrand = new Font("Segoe UI", 7.6f, FontStyle.Bold))
            using (var bBrand = new SolidBrush(Color.FromArgb(172, 180, 200))) {
                g.DrawString("ASAPs Installed", fBrand, bBrand, new RectangleF(38f, 9f, 180f, 16f), sfLeft);
            }

            // 3. Left side: Razor-sharp vector Discord logo (48x48 badge, centered in content zone)
            float floatY = (float)(Math.Sin(t * 2.2) * 1.0);
            float badgeX = 16f, badgeY = 39f + floatY, badgeS = 48f;
            using (var circleBrush = new LinearGradientBrush(
                new RectangleF(badgeX, badgeY, badgeS, badgeS),
                Color.FromArgb(45, 48, 60), Color.FromArgb(30, 32, 42), 135f)) {
                g.FillEllipse(circleBrush, badgeX, badgeY, badgeS, badgeS);
            }
            var dState = g.Save();
            float cScale = 0.245f; // ~31.1 x 23.6 px inside 48x48 circle
            float cX = badgeX + (badgeS - 127.14f * cScale) / 2f;
            float cY = badgeY + (badgeS - 96.36f * cScale) / 2f + 0.5f;
            g.TranslateTransform(cX, cY);
            g.ScaleTransform(cScale, cScale);
            using (var cBrush = new SolidBrush(Color.White)) {
                g.FillPath(cBrush, discordPath);
            }
            g.Restore(dState);

            // 4. Right side: App info (48px tall stack matched 1:1 with the 48x48 badge)
            float infoX = 76f;
            float infoW = w - infoX - 14f;
            using (var fTitle = new Font("Segoe UI", 10.8f, FontStyle.Bold))
            using (var bTitle = new SolidBrush(Color.FromArgb(245, 246, 250))) {
                g.DrawString(APP_NAME, fTitle, bTitle, new RectangleF(infoX, 38f, infoW, 19f), sfLeft);
            }
            using (var fStatus = new Font("Segoe UI", 8.2f, FontStyle.Regular))
            using (var bStatus = new SolidBrush(Color.FromArgb(182, 190, 208))) {
                g.DrawString(statusText, fStatus, bStatus, new RectangleF(infoX, 58f, infoW, 15f), sfLeft);
            }
            using (var fDetail = new Font("Segoe UI", 7.3f, FontStyle.Regular))
            using (var bDetail = new SolidBrush(Color.FromArgb(124, 132, 154))) {
                g.DrawString(detailText, fDetail, bDetail, new RectangleF(infoX, 74f, infoW, 14f), sfLeft);
            }
            sfLeft.Dispose();

            // 5. Bottom: Edge-to-edge full-bleed progress bar flush along the bottom edge
            RectangleF barRect = new RectangleF(0f, h - 4f, w, 4f);
            using (var trackBrush = new SolidBrush(Color.FromArgb(30, 34, 48))) {
                g.FillRectangle(trackBrush, barRect);
            }
            if (indeterminate) {
                float segW = barRect.Width * 0.34f;
                float pos = ((t * 1.15f) % 1.4f) * (barRect.Width + segW) - segW;
                RectangleF seg = new RectangleF(pos, barRect.Y, segW, barRect.Height);
                using (var fillBrush = new LinearGradientBrush(seg,
                    Color.FromArgb(88, 101, 242), Color.FromArgb(125, 211, 252), 0f)) {
                    g.FillRectangle(fillBrush, seg);
                }
            } else {
                float fillW = barRect.Width * Math.Max(0f, Math.Min(1f, progress));
                if (fillW > 0.5f) {
                    RectangleF fillRect = new RectangleF(0f, barRect.Y, fillW, barRect.Height);
                    using (var fillBrush = new LinearGradientBrush(barRect,
                        Color.FromArgb(88, 101, 242), Color.FromArgb(125, 211, 252), 0f)) {
                        g.FillRectangle(fillBrush, fillRect);
                    }
                }
            }
        }

        void SetUI(string status, string detail, float? pct, bool isIndet) {
            if (InvokeRequired) {
                BeginInvoke((Action)(() => SetUI(status, detail, pct, isIndet)));
                return;
            }
            if (status != null) statusText = status;
            if (detail != null) detailText = detail;
            indeterminate = isIndet;
            if (pct.HasValue) progress = pct.Value;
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

        internal static void PatchTrayGuidDynamic(string exePath) {
            byte[] data = File.ReadAllBytes(exePath);
            bool modified = false;

            // 1. Patch Tray IconGuid (0x80 -> 0x81) so Windows registers a 2nd independent tray icon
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
                            modified = true;
                            goto PatchTooltip;
                        }
                    }
                }
            }

        PatchTooltip:
            // 2. Patch Tray Tooltip ("Discord Phoenix" -> "DiscordPhoenix2", exact 15 bytes)
            byte[] tipNeedle = System.Text.Encoding.ASCII.GetBytes("Discord Phoenixno tray icon is registered");
            byte[] tipReplace = System.Text.Encoding.ASCII.GetBytes("DiscordPhoenix2");
            for (int i = 0; i <= data.Length - tipNeedle.Length; i++) {
                if (data[i] == tipNeedle[0] && data[i + 1] == tipNeedle[1] && data[i + 15] == tipNeedle[15]) {
                    bool ok = true;
                    for (int j = 2; j < tipNeedle.Length; j++) {
                        if (data[i + j] != tipNeedle[j]) { ok = false; break; }
                    }
                    if (ok) {
                        Array.Copy(tipReplace, 0, data, i, tipReplace.Length);
                        modified = true;
                        break;
                    }
                }
            }

            if (modified) {
                File.WriteAllBytes(exePath, data);
            }
        }

        async Task RunInstall() {
            string tempZip = Path.Combine(Path.GetTempPath(), "discord-phoenix-setup-" + Guid.NewGuid().ToString("N") + ".zip");
            string installDir = InstallDir;
            string launcherPath = Path.Combine(installDir, "Launcher.exe");

            try {
                SetUI(isUpdate ? "Checking for updates..." : "Checking latest version...", "", 0f, true);
                string ver = targetVersion ?? await Task.Run(() => FetchRemoteVersion(6000)) ?? "latest";

                SetUI(isUpdate ? "Downloading update..." : "Downloading...", "Connecting...", 0f, true);
                await Task.Run(() => DownloadFile(DOWNLOAD_URL, tempZip));

                SetUI("Preparing installation...", "", 0f, true);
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

                SetUI(isUpdate ? "Installing update..." : "Installing...", "Extracting files...", 0f, false);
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

                SetUI("Creating shortcuts...", "Desktop & Start Menu", 1f, false);
                string icoPath = Path.Combine(installDir, "app.ico");
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string programs = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                await Task.Run(() => {
                    CreateShortcut(Path.Combine(desktop, APP_NAME + ".lnk"), launcherPath, "--launch", installDir, icoPath);
                    CreateShortcut(Path.Combine(programs, APP_NAME + ".lnk"), launcherPath, "--launch", installDir, icoPath);
                    RegisterUninstallEntry(installDir, launcherPath, icoPath, ver);
                });

                SetUI("Starting " + APP_NAME + "...", "v" + ver, 1f, false);
                LaunchApp();
                await Task.Delay(900);
                Close();
            } catch (Exception ex) {
                if (isUpdate && File.Exists(ExePath)) {
                    LaunchApp();
                } else {
                    MessageBox.Show("Installation failed:\n" + ex.Message, SETUP_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                Close();
            } finally {
                try { if (File.Exists(tempZip)) File.Delete(tempZip); } catch { }
            }
        }

        void DownloadFile(string url, string dest) {
            // 1. Resolve final CDN URL & file size (supports HTTP Range)
            string finalUrl = url;
            long total = -1;
            bool supportsRanges = false;
            try {
                var head = (HttpWebRequest)WebRequest.Create(url);
                head.Method = "HEAD";
                head.UserAgent = "DiscordPhoenixSetup/5.0";
                head.Timeout = 20000;
                head.AllowAutoRedirect = true;
                using (var resp = (HttpWebResponse)head.GetResponse()) {
                    finalUrl = resp.ResponseUri.AbsoluteUri;
                    total = resp.ContentLength;
                    string ar = resp.Headers["Accept-Ranges"];
                    supportsRanges = total > 4 * 1024 * 1024 && !string.Equals(ar, "none", StringComparison.OrdinalIgnoreCase);
                }
            } catch {
                supportsRanges = false;
            }

            if (!supportsRanges || total <= 0) {
                DownloadSingleStream(finalUrl, dest);
                return;
            }

            // 2. Pre-allocate destination file & split into 8 parallel range chunks (IDM-style)
            const int THREADS = 8;
            using (var fs = new FileStream(dest, FileMode.Create, FileAccess.Write, FileShare.ReadWrite)) {
                fs.SetLength(total);
            }

            long downloaded = 0;
            var swTotal = Stopwatch.StartNew();
            var lastUiTick = Stopwatch.StartNew();
            object uiLock = new object();
            double totalMb = total / (1024.0 * 1024.0);

            long chunkSize = total / THREADS;
            var tasks = new Task[THREADS];

            for (int tIdx = 0; tIdx < THREADS; tIdx++) {
                long start = tIdx * chunkSize;
                long end = (tIdx == THREADS - 1) ? (total - 1) : (start + chunkSize - 1);
                tasks[tIdx] = Task.Run(() => {
                    long cursor = start;
                    int attempts = 0;
                    byte[] buf = new byte[262144];
                    while (cursor <= end) {
                        try {
                            var req = (HttpWebRequest)WebRequest.Create(finalUrl);
                            req.UserAgent = "DiscordPhoenixSetup/5.0";
                            req.Timeout = 30000;
                            req.ReadWriteTimeout = 60000;
                            req.AllowAutoRedirect = true;
                            req.AddRange(cursor, end);

                            using (var resp = (HttpWebResponse)req.GetResponse())
                            using (var stream = resp.GetResponseStream())
                            using (var fs = new FileStream(dest, FileMode.Open, FileAccess.Write, FileShare.ReadWrite, 262144)) {
                                fs.Seek(cursor, SeekOrigin.Begin);
                                int n;
                                while ((n = stream.Read(buf, 0, buf.Length)) > 0) {
                                    long remain = end - cursor + 1;
                                    int toWrite = n > remain ? (int)remain : n;
                                    fs.Write(buf, 0, toWrite);
                                    cursor += toWrite;
                                    long curTotal = Interlocked.Add(ref downloaded, toWrite);

                                    bool shouldUpdate = false;
                                    lock (uiLock) {
                                        if (lastUiTick.ElapsedMilliseconds >= 120 || curTotal >= total) {
                                            lastUiTick.Restart();
                                            shouldUpdate = true;
                                        }
                                    }
                                    if (shouldUpdate) {
                                        double mb = curTotal / (1024.0 * 1024.0);
                                        double secs = Math.Max(0.1, swTotal.Elapsed.TotalSeconds);
                                        double speed = mb / secs;
                                        float p = (float)curTotal / total;
                                        int pct = (int)(p * 100f);
                                        SetUI(null, string.Format("{0:F1} / {1:F1} MB · {2}% · {3:F1} MB/s", mb, totalMb, pct, speed), p, false);
                                    }
                                    if (cursor > end) break;
                                }
                            }
                        } catch {
                            attempts++;
                            if (attempts >= 4) throw;
                            Thread.Sleep(500 * attempts);
                        }
                    }
                });
            }

            try {
                Task.WaitAll(tasks);
            } catch (AggregateException ae) {
                throw ae.Flatten().InnerException ?? ae;
            }
        }

        void DownloadSingleStream(string url, string dest) {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.UserAgent = "DiscordPhoenixSetup/5.0";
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
                var swTotal = Stopwatch.StartNew();
                var sw = Stopwatch.StartNew();
                while ((n = stream.Read(buf, 0, buf.Length)) > 0) {
                    fs.Write(buf, 0, n);
                    readTotal += n;
                    if (sw.ElapsedMilliseconds >= 120 || readTotal == total) {
                        sw.Restart();
                        double mb = readTotal / (1024.0 * 1024.0);
                        double speed = mb / Math.Max(0.1, swTotal.Elapsed.TotalSeconds);
                        if (total > 0) {
                            double totalMb = total / (1024.0 * 1024.0);
                            float p = (float)readTotal / total;
                            int pct = (int)(p * 100f);
                            SetUI(null, string.Format("{0:F1} / {1:F1} MB · {2}% · {3:F1} MB/s", mb, totalMb, pct, speed), p, false);
                        } else {
                            SetUI(null, string.Format("{0:F1} MB · {1:F1} MB/s", mb, speed), null, true);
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
                    float p = total > 0 ? (float)done / total : 1f;
                    SetUI(null, string.Format("{0}/{1} · {2}%", done, total, (int)(p * 100f)), p, false);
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
