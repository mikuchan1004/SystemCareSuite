using Microsoft.Win32;
using System.IO;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using SystemCareSuite.Models;

namespace SystemCareSuite.Services
{
    public static class CleanerService
    {
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern uint GetCompressedFileSizeW(string lpFileName, out uint lpFileSizeHigh);

        [StructLayout(LayoutKind.Sequential, Pack = 0)]
        private struct SHQUERYRBINFO
        {
            public int cbSize;
            public long i64Size;
            public long i64NumItems;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHQueryRecycleBinW(string? pszRootPath, ref SHQUERYRBINFO pSHQueryRBInfo);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHEmptyRecycleBinW(IntPtr hwnd, string? pszRootPath, uint dwFlags);

        private const uint SHERB_NOCONFIRMATION = 0x00000001;
        private const uint SHERB_NOPROGRESSUI = 0x00000002;
        private const uint SHERB_NOSOUND = 0x00000004;

        /// <summary>
        /// 스파스(Sparse) 파일이나 NTFS 압축 파일의 경우 논리적 크기(FileInfo.Length) 대신
        /// 실제 디스크(SSD)에 할당된 물리적 점유 크기를 반환합니다.
        /// </summary>
        private static long GetActualDiskSize(FileInfo fi)
        {
            try
            {
                uint low = GetCompressedFileSizeW(fi.FullName, out uint high);
                if (low == 0xFFFFFFFF && Marshal.GetLastWin32Error() != 0)
                {
                    return fi.Length;
                }
                return ((long)high << 32) | low;
            }
            catch
            {
                return fi.Length;
            }
        }
        public static List<CleanerTargetItem> CreateDefaultTargets() =>
        [
            new CleanerTargetItem
            {
                Id = "user_temp",
                Category = "시스템",
                Title = "사용자 임시 파일",
                Description = "프로그램을 쓰다가 잠깐 만들어 두고 남은 임시 파일",
                IsSelected = true
            },
            new CleanerTargetItem
            {
                Id = "sys_temp",
                Category = "시스템",
                Title = "Windows 임시 파일",
                Description = "Windows가 작업 중에 잠깐 쓰고 남긴 임시 파일",
                IsSelected = true
            },
            new CleanerTargetItem
            {
                Id = "prefetch",
                Category = "시스템",
                Title = "오래된 실행 기록 파일",
                Description = "예전에 프로그램을 빠르게 켜려고 만들어 둔 오래된 기록 (지워도 필요할 때 다시 만들어집니다)",
                IsSelected = true
            },
            new CleanerTargetItem
            {
                Id = "wu_cache",
                Category = "업데이트",
                Title = "Windows 업데이트 임시 파일",
                Description = "업데이트를 받을 때 내려받았던 임시 파일 (설치된 업데이트는 유지됩니다)",
                IsSelected = true
            },
            new CleanerTargetItem
            {
                Id = "do_cache",
                Category = "업데이트",
                Title = "업데이트 전달용 임시 파일",
                Description = "Windows 업데이트를 빠르게 주고받기 위해 잠깐 저장해 둔 파일",
                IsSelected = true
            },
            new CleanerTargetItem
            {
                Id = "discord",
                Category = "앱 캐시",
                Title = "Discord 임시 파일",
                Description = "Discord에 쌓인 오래된 그림·화면 임시 파일 (대화·로그인은 유지됩니다)",
                IsSelected = true
            },
            new CleanerTargetItem
            {
                Id = "browser_cache",
                Category = "앱 캐시",
                Title = "인터넷 브라우저 임시 파일 (Chrome / Edge)",
                Description = "웹사이트를 빠르게 열려고 저장해 둔 임시 파일 (로그인·즐겨찾기는 유지됩니다)",
                IsSelected = true
            },
            new CleanerTargetItem
            {
                Id = "steam_cache",
                Category = "앱 캐시",
                Title = "Steam 임시 파일",
                Description = "Steam 상점 화면의 임시 파일과 오래된 오류 기록 (게임·저장 데이터·로그인은 유지됩니다)",
                IsSelected = true
            },
            new CleanerTargetItem
            {
                Id = "wer_thumb",
                Category = "시스템",
                Title = "오류 기록 & 미리보기 그림 파일",
                Description = "프로그램이 꺼졌을 때 남은 오류 기록과 폴더 미리보기 그림 (필요할 때 다시 만들어집니다)",
                IsSelected = true
            },
            new CleanerTargetItem
            {
                Id = "dev_projects",
                Category = "개발 환경",
                Title = "개발 프로젝트 빌드 임시 파일 (bin / obj / .vs)",
                Description = "개발 폴더 안에 쌓인 중간 결과물 정리 (배포 폴더인 Publish와 이 앱은 보호됩니다)",
                IsSelected = true
            },
            new CleanerTargetItem
            {
                Id = "ide_cache",
                Category = "개발 환경",
                Title = "개발 도구 임시 파일 (VS Code / Visual Studio / JetBrains)",
                Description = "개발 도구에 쌓인 임시 파일과 오래된 기록 (설정·확장 기능은 유지됩니다)",
                IsSelected = true
            },
            new CleanerTargetItem
            {
                Id = "pkg_cache",
                Category = "개발 환경",
                Title = "개발 패키지 임시 파일 (NuGet / npm / pip / pnpm / yarn)",
                Description = "라이브러리를 내려받을 때 쌓인 임시 파일 (pnpm 공용 저장소는 건드리지 않습니다)",
                IsSelected = false
            },
            new CleanerTargetItem
            {
                Id = "recycle_bin",
                Category = "시스템",
                Title = "Windows 휴지통 비우기",
                Description = "휴지통에 들어 있는 파일을 완전히 삭제합니다 (복구 불가)",
                IsSelected = false
            }
        ];

        // =====================================================================
        // DETAILED FILE SCAN & SELECTIVE DELETE
        // =====================================================================

        public const int DefaultMaxFilesPerCategory = 2500;
        public const string RecycleBinVirtualPath = "SHELL:::{645FF040-5081-101B-9F08-00AA002F954E}";

        public static CleanerScanResult ScanDetailedFiles(
            IEnumerable<string> targetIds,
            string devRootPath,
            bool protectRecentFiles,
            IProgress<(double Percent, string? Log)>? progress = null,
            int maxPerCategory = DefaultMaxFilesPerCategory)
        {
            var idList = targetIds.ToList();
            var results = new List<CleanerFileItem>();
            var truncatedCategories = new List<string>();
            int skippedRecent = 0;
            DateTime cutoffUtc = DateTime.UtcNow.AddHours(-24);

            for (int i = 0; i < idList.Count; i++)
            {
                string tid = idList[i];
                int targetCount = 0;
                string? categoryLabel = null;

                switch (tid)
                {
                    case "user_temp":
                        categoryLabel = "사용자 임시";
                        progress?.Report((i * 100.0 / idList.Count, " • 사용자 임시 파일 확인 중..."));
                        CollectFilesRecursive(new DirectoryInfo(Path.GetTempPath()), categoryLabel, tid, results, maxPerCategory, ref targetCount, protectRecentFiles ? cutoffUtc : null, ref skippedRecent);
                        break;

                    case "sys_temp":
                        categoryLabel = "시스템 임시";
                        progress?.Report((i * 100.0 / idList.Count, " • Windows 임시 파일 확인 중..."));
                        CollectFilesRecursive(new DirectoryInfo(@"C:\Windows\Temp"), categoryLabel, tid, results, maxPerCategory, ref targetCount, protectRecentFiles ? cutoffUtc : null, ref skippedRecent);
                        break;

                    case "prefetch":
                        categoryLabel = "프리패치";
                        progress?.Report((i * 100.0 / idList.Count, " • 오래된 실행 기록 확인 중..."));
                        CollectFilesRecursive(new DirectoryInfo(@"C:\Windows\Prefetch"), categoryLabel, tid, results, maxPerCategory, ref targetCount, protectRecentFiles ? cutoffUtc : null, ref skippedRecent);
                        break;

                    case "wu_cache":
                        categoryLabel = "업데이트 캐시";
                        progress?.Report((i * 100.0 / idList.Count, " • Windows 업데이트 임시 파일 확인 중..."));
                        CollectFilesRecursive(new DirectoryInfo(@"C:\Windows\SoftwareDistribution\Download"), categoryLabel, tid, results, maxPerCategory, ref targetCount, null, ref skippedRecent);
                        break;

                    case "do_cache":
                        categoryLabel = "배달 최적화";
                        progress?.Report((i * 100.0 / idList.Count, " • 업데이트 전달용 임시 파일 확인 중..."));
                        CollectFilesRecursive(new DirectoryInfo(@"C:\Windows\ServiceProfiles\NetworkService\AppData\Local\Microsoft\Windows\DeliveryOptimization\Cache"), categoryLabel, tid, results, maxPerCategory, ref targetCount, null, ref skippedRecent);
                        break;

                    case "discord":
                        categoryLabel = "디스코드 캐시";
                        progress?.Report((i * 100.0 / idList.Count, " • Discord 임시 파일 확인 중..."));
                        string discordBase = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "discord");
                        foreach (var sub in new[] { "Cache", "Code Cache", "GPUCache" })
                        {
                            string full = Path.Combine(discordBase, sub);
                            if (Directory.Exists(full))
                                CollectFilesRecursive(new DirectoryInfo(full), categoryLabel, tid, results, maxPerCategory, ref targetCount, protectRecentFiles ? cutoffUtc : null, ref skippedRecent);
                        }
                        break;

                    case "browser_cache":
                        categoryLabel = "브라우저 캐시";
                        progress?.Report((i * 100.0 / idList.Count, " • Chrome / Edge 임시 파일 확인 중..."));
                        CollectBrowserCaches(categoryLabel, tid, results, maxPerCategory, ref targetCount, protectRecentFiles ? cutoffUtc : null, ref skippedRecent);
                        break;

                    case "steam_cache":
                        categoryLabel = "스팀 캐시";
                        progress?.Report((i * 100.0 / idList.Count, " • Steam 임시 파일 확인 중..."));
                        CollectSteamCaches(categoryLabel, tid, results, maxPerCategory, ref targetCount, protectRecentFiles ? cutoffUtc : null, ref skippedRecent);
                        break;

                    case "wer_thumb":
                        categoryLabel = "오류·썸네일";
                        progress?.Report((i * 100.0 / idList.Count, " • 오류 기록·미리보기 그림 확인 중..."));
                        CollectWerAndThumbnailCaches(categoryLabel, tid, results, maxPerCategory, ref targetCount, protectRecentFiles ? cutoffUtc : null, ref skippedRecent);
                        break;

                    case "dev_projects":
                        categoryLabel = "개발 캐시";
                        progress?.Report((i * 100.0 / idList.Count, " • 개발 폴더 임시 파일 확인 중..."));
                        if (!string.IsNullOrWhiteSpace(devRootPath) && Directory.Exists(devRootPath))
                        {
                            CollectDevFilesRecursive(new DirectoryInfo(devRootPath), results, maxPerCategory, ref targetCount);
                        }
                        break;

                    case "ide_cache":
                        categoryLabel = "IDE 캐시";
                        progress?.Report((i * 100.0 / idList.Count, " • 개발 도구 임시 파일 확인 중..."));
                        CollectIdeCaches(categoryLabel, tid, results, maxPerCategory, ref targetCount, protectRecentFiles ? cutoffUtc : null, ref skippedRecent);
                        break;

                    case "pkg_cache":
                        categoryLabel = "패키지 캐시";
                        progress?.Report((i * 100.0 / idList.Count, " • 개발 패키지 임시 파일 확인 중..."));
                        CollectPackageCaches(categoryLabel, tid, results, maxPerCategory, ref targetCount);
                        break;

                    case "recycle_bin":
                        categoryLabel = "휴지통";
                        progress?.Report((i * 100.0 / idList.Count, " • Windows 휴지통 상태 확인 중..."));
                        CollectRecycleBinItem(results);
                        break;
                }

                if (categoryLabel != null && targetCount >= maxPerCategory)
                {
                    truncatedCategories.Add(categoryLabel);
                }

                progress?.Report(((i + 1) * 100.0 / idList.Count, null));
            }

            return new CleanerScanResult
            {
                Files = results,
                TruncatedCategories = truncatedCategories,
                SkippedRecentCount = skippedRecent
            };
        }

        private static void CollectBrowserCaches(
            string category,
            string targetId,
            List<CleanerFileItem> results,
            int maxItems,
            ref int targetCount,
            DateTime? cutoffUtc,
            ref int skippedRecent)
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string[] userDataRoots =
            [
                Path.Combine(localAppData, "Google", "Chrome", "User Data"),
                Path.Combine(localAppData, "Microsoft", "Edge", "User Data")
            ];
            string[] cacheSubDirs = ["Cache", "Code Cache", "GPUCache"];

            foreach (string root in userDataRoots)
            {
                if (!Directory.Exists(root) || targetCount >= maxItems) continue;
                try
                {
                    foreach (var profileDir in new DirectoryInfo(root).GetDirectories())
                    {
                        if (!profileDir.Name.Equals("Default", StringComparison.OrdinalIgnoreCase) &&
                            !profileDir.Name.StartsWith("Profile ", StringComparison.OrdinalIgnoreCase))
                            continue;

                        foreach (var sub in cacheSubDirs)
                        {
                            string cachePath = Path.Combine(profileDir.FullName, sub);
                            if (Directory.Exists(cachePath))
                            {
                                CollectFilesRecursive(new DirectoryInfo(cachePath), category, targetId, results, maxItems, ref targetCount, cutoffUtc, ref skippedRecent);
                            }
                            if (targetCount >= maxItems) return;
                        }
                    }
                }
                catch { }
            }
        }

        private static void CollectWerAndThumbnailCaches(
            string category,
            string targetId,
            List<CleanerFileItem> results,
            int maxItems,
            ref int targetCount,
            DateTime? cutoffUtc,
            ref int skippedRecent)
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string explorerDir = Path.Combine(localAppData, "Microsoft", "Windows", "Explorer");

            if (Directory.Exists(explorerDir) && targetCount < maxItems)
            {
                try
                {
                    foreach (var fi in new DirectoryInfo(explorerDir).GetFiles())
                    {
                        if (!fi.Name.StartsWith("thumbcache_", StringComparison.OrdinalIgnoreCase) &&
                            !fi.Name.StartsWith("iconcache_", StringComparison.OrdinalIgnoreCase))
                            continue;

                        TryAddScannedFile(fi, category, targetId, results, maxItems, ref targetCount, cutoffUtc, ref skippedRecent);
                        if (targetCount >= maxItems) break;
                    }
                }
                catch { }
            }

            string[] werDirs =
            [
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft", "Windows", "WER", "ReportQueue"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft", "Windows", "WER", "ReportArchive"),
                Path.Combine(localAppData, "CrashDumps")
            ];

            foreach (string dir in werDirs)
            {
                if (Directory.Exists(dir) && targetCount < maxItems)
                {
                    CollectFilesRecursive(new DirectoryInfo(dir), category, targetId, results, maxItems, ref targetCount, cutoffUtc, ref skippedRecent);
                }
            }
        }

        private static List<string> GetIdeCacheDirectories()
        {
            var dirs = new List<string>();
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            // VS Code
            string vsCodeBase = Path.Combine(appData, "Code");
            foreach (string sub in new[] { "Cache", "CachedData", "CachedExtensionVSIXs", "Code Cache", "GPUCache", "logs" })
            {
                dirs.Add(Path.Combine(vsCodeBase, sub));
            }

            // Visual Studio (ComponentModelCache, ImageLibrary)
            string vsLocalBase = Path.Combine(localAppData, "Microsoft", "VisualStudio");
            if (Directory.Exists(vsLocalBase))
            {
                try
                {
                    foreach (var versionDir in new DirectoryInfo(vsLocalBase).GetDirectories())
                    {
                        if (IsReparsePoint(versionDir)) continue;
                        dirs.Add(Path.Combine(versionDir.FullName, "ComponentModelCache"));
                        dirs.Add(Path.Combine(versionDir.FullName, "ImageLibrary"));
                    }
                }
                catch { }
            }

            // JetBrains IDE (LocalAppData caches & log only; %APPDATA%\JetBrains settings protected)
            string jetBrainsLocalBase = Path.Combine(localAppData, "JetBrains");
            if (Directory.Exists(jetBrainsLocalBase))
            {
                try
                {
                    foreach (var productDir in new DirectoryInfo(jetBrainsLocalBase).GetDirectories())
                    {
                        if (IsReparsePoint(productDir)) continue;
                        dirs.Add(Path.Combine(productDir.FullName, "caches"));
                        dirs.Add(Path.Combine(productDir.FullName, "log"));
                    }
                }
                catch { }
            }

            return dirs;
        }

        private static void CollectIdeCaches(
            string category,
            string targetId,
            List<CleanerFileItem> results,
            int maxItems,
            ref int targetCount,
            DateTime? cutoffUtc,
            ref int skippedRecent)
        {
            foreach (string dir in GetIdeCacheDirectories())
            {
                if (Directory.Exists(dir) && targetCount < maxItems)
                {
                    CollectFilesRecursive(new DirectoryInfo(dir), category, targetId, results, maxItems, ref targetCount, cutoffUtc, ref skippedRecent);
                }
            }
        }

        private static string[] GetPackageCacheDirectories()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return
            [
                Path.Combine(localAppData, "NuGet", "v3-cache"),
                Path.Combine(localAppData, "NuGet", "plugins-cache"),
                Path.Combine(localAppData, "npm-cache"),
                Path.Combine(appData, "npm-cache"),
                Path.Combine(localAppData, "pip", "cache"),
                Path.Combine(localAppData, "uv", "cache"),
                Path.Combine(localAppData, "pnpm-cache"),
                Path.Combine(localAppData, "pnpm", "cache"),
                Path.Combine(localAppData, "Yarn", "Cache")
            ];
        }

        private static void CollectPackageCaches(
            string category,
            string targetId,
            List<CleanerFileItem> results,
            int maxItems,
            ref int targetCount)
        {
            int dummySkipped = 0;
            foreach (string dir in GetPackageCacheDirectories())
            {
                if (Directory.Exists(dir) && targetCount < maxItems)
                {
                    CollectFilesRecursive(new DirectoryInfo(dir), category, targetId, results, maxItems, ref targetCount, null, ref dummySkipped);
                }
            }
        }

        private static string? GetSteamInstallPath()
        {
            static string? NormalizeCandidate(string? raw)
            {
                if (string.IsNullOrWhiteSpace(raw)) return null;
                string normalized = raw.Trim().Replace('/', '\\');
                return Directory.Exists(normalized) ? normalized : null;
            }

            try
            {
                using var hkcuKey = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
                string? path = NormalizeCandidate(hkcuKey?.GetValue("SteamPath") as string);
                if (path != null) return path;
            }
            catch { }

            try
            {
                using var wowKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam");
                string? path = NormalizeCandidate(wowKey?.GetValue("InstallPath") as string);
                if (path != null) return path;
            }
            catch { }

            try
            {
                using var hklmKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Valve\Steam");
                string? path = NormalizeCandidate(hklmKey?.GetValue("InstallPath") as string);
                if (path != null) return path;
            }
            catch { }

            return NormalizeCandidate(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam"));
        }

        private static List<string> GetSteamCacheDirectories()
        {
            var dirs = new List<string>();
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            dirs.Add(Path.Combine(localAppData, "Steam", "htmlcache"));

            string? steamPath = GetSteamInstallPath();
            if (!string.IsNullOrWhiteSpace(steamPath))
            {
                dirs.Add(Path.Combine(steamPath, "appcache", "httpcache"));
                dirs.Add(Path.Combine(steamPath, "logs"));
                dirs.Add(Path.Combine(steamPath, "dumps"));
            }

            return dirs;
        }

        private static void CollectSteamCaches(
            string category,
            string targetId,
            List<CleanerFileItem> results,
            int maxItems,
            ref int targetCount,
            DateTime? cutoffUtc,
            ref int skippedRecent)
        {
            foreach (string dir in GetSteamCacheDirectories())
            {
                if (Directory.Exists(dir) && targetCount < maxItems)
                {
                    CollectFilesRecursive(new DirectoryInfo(dir), category, targetId, results, maxItems, ref targetCount, cutoffUtc, ref skippedRecent);
                }
            }
        }

        private static bool IsReparsePoint(FileSystemInfo fsi)
        {
            try
            {
                return (fsi.Attributes & FileAttributes.ReparsePoint) != 0;
            }
            catch
            {
                return false;
            }
        }

        private static string NormalizeDirPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return string.Empty;
            try
            {
                return Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
            }
            catch
            {
                return string.Empty;
            }
        }

        private static bool IsPathEqualOrUnder(string path, string baseDir)
        {
            string normPath = NormalizeDirPath(path);
            string normBase = NormalizeDirPath(baseDir);
            if (string.IsNullOrEmpty(normPath) || string.IsNullOrEmpty(normBase)) return false;

            if (normPath.Equals(normBase, StringComparison.OrdinalIgnoreCase)) return true;

            string prefix = normBase.EndsWith(Path.DirectorySeparatorChar)
                ? normBase
                : normBase + Path.DirectorySeparatorChar;
            return normPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
        }

        private static bool OverlapsCurrentAppDirectory(string dirPath)
        {
            string normTarget = NormalizeDirPath(dirPath);
            string normApp = NormalizeDirPath(AppContext.BaseDirectory);
            if (string.IsNullOrEmpty(normTarget) || string.IsNullOrEmpty(normApp)) return false;

            return IsPathEqualOrUnder(normTarget, normApp) || IsPathEqualOrUnder(normApp, normTarget);
        }

        private static HashSet<string> BuildProtectedRootSet(string? devRootPath = null)
        {
            var roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            void AddRoot(string? path)
            {
                string norm = NormalizeDirPath(path ?? string.Empty);
                if (!string.IsNullOrEmpty(norm))
                {
                    roots.Add(norm);
                }
            }

            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string commonAppData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

            AddRoot(Path.GetTempPath());
            AddRoot(@"C:\Windows\Temp");
            AddRoot(@"C:\Windows\Prefetch");
            AddRoot(@"C:\Windows\SoftwareDistribution\Download");
            AddRoot(@"C:\Windows\ServiceProfiles\NetworkService\AppData\Local\Microsoft\Windows\DeliveryOptimization\Cache");

            string discordBase = Path.Combine(appData, "discord");
            AddRoot(discordBase);
            foreach (string sub in new[] { "Cache", "Code Cache", "GPUCache" })
            {
                AddRoot(Path.Combine(discordBase, sub));
            }

            string[] browserRoots =
            [
                Path.Combine(localAppData, "Google", "Chrome", "User Data"),
                Path.Combine(localAppData, "Microsoft", "Edge", "User Data")
            ];
            foreach (string bRoot in browserRoots)
            {
                AddRoot(bRoot);
                if (!Directory.Exists(bRoot)) continue;
                try
                {
                    foreach (var profileDir in new DirectoryInfo(bRoot).GetDirectories())
                    {
                        if (!profileDir.Name.Equals("Default", StringComparison.OrdinalIgnoreCase) &&
                            !profileDir.Name.StartsWith("Profile ", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        AddRoot(profileDir.FullName);
                        foreach (string sub in new[] { "Cache", "Code Cache", "GPUCache" })
                        {
                            AddRoot(Path.Combine(profileDir.FullName, sub));
                        }
                    }
                }
                catch { }
            }

            AddRoot(Path.Combine(localAppData, "Microsoft", "Windows", "Explorer"));
            AddRoot(Path.Combine(commonAppData, "Microsoft", "Windows", "WER", "ReportQueue"));
            AddRoot(Path.Combine(commonAppData, "Microsoft", "Windows", "WER", "ReportArchive"));
            AddRoot(Path.Combine(localAppData, "CrashDumps"));

            foreach (string pkgDir in GetPackageCacheDirectories())
            {
                AddRoot(pkgDir);
            }

            AddRoot(Path.Combine(appData, "Code"));
            foreach (string ideDir in GetIdeCacheDirectories())
            {
                AddRoot(ideDir);
            }

            AddRoot(Path.Combine(localAppData, "Steam"));
            string? steamPath = GetSteamInstallPath();
            if (!string.IsNullOrWhiteSpace(steamPath))
            {
                AddRoot(steamPath);
                AddRoot(Path.Combine(steamPath, "appcache"));
            }
            foreach (string steamDir in GetSteamCacheDirectories())
            {
                AddRoot(steamDir);
            }

            if (!string.IsNullOrWhiteSpace(devRootPath))
            {
                AddRoot(devRootPath);
            }

            AddRoot(AppContext.BaseDirectory);

            return roots;
        }

        private static bool IsProtectedDirectory(string dirPath, HashSet<string> protectedRoots)
        {
            string norm = NormalizeDirPath(dirPath);
            if (string.IsNullOrEmpty(norm)) return true;

            string driveRoot = NormalizeDirPath(Path.GetPathRoot(norm) ?? string.Empty);
            if (!string.IsNullOrEmpty(driveRoot) && norm.Equals(driveRoot, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            string appDir = NormalizeDirPath(AppContext.BaseDirectory);
            if (!string.IsNullOrEmpty(appDir) && IsPathEqualOrUnder(appDir, norm))
            {
                return true;
            }

            return protectedRoots.Contains(norm);
        }

        private static void CollectRecycleBinItem(List<CleanerFileItem> results)
        {
            try
            {
                var info = new SHQUERYRBINFO { cbSize = Marshal.SizeOf<SHQUERYRBINFO>() };
                int hr = SHQueryRecycleBinW(null, ref info);
                if (hr == 0 && (info.i64NumItems > 0 || info.i64Size > 0))
                {
                    results.Add(new CleanerFileItem
                    {
                        Category = "휴지통",
                        TargetId = "recycle_bin",
                        FileName = $"휴지통 전체 항목 ({info.i64NumItems:N0}개)",
                        FullPath = RecycleBinVirtualPath,
                        FileSizeBytes = info.i64Size,
                        IsSelected = true
                    });
                }
            }
            catch { }
        }

        private static bool TryAddScannedFile(
            FileInfo fi,
            string category,
            string targetId,
            List<CleanerFileItem> results,
            int maxItems,
            ref int targetCount,
            DateTime? cutoffUtc,
            ref int skippedRecent)
        {
            if (targetCount >= maxItems) return false;

            try
            {
                if (cutoffUtc.HasValue && fi.LastWriteTimeUtc > cutoffUtc.Value)
                {
                    skippedRecent++;
                    return true;
                }

                results.Add(new CleanerFileItem
                {
                    Category = category,
                    TargetId = targetId,
                    FileName = fi.Name,
                    FullPath = fi.FullName,
                    FileSizeBytes = GetActualDiskSize(fi),
                    IsSelected = true
                });
                targetCount++;
            }
            catch { }

            return targetCount < maxItems;
        }

        private static void CollectFilesRecursive(
            DirectoryInfo di,
            string category,
            string targetId,
            List<CleanerFileItem> results,
            int maxItems,
            ref int targetCount,
            DateTime? cutoffUtc,
            ref int skippedRecent)
        {
            if (!di.Exists || IsReparsePoint(di) || targetCount >= maxItems) return;

            try
            {
                foreach (var fi in di.GetFiles())
                {
                    if (!TryAddScannedFile(fi, category, targetId, results, maxItems, ref targetCount, cutoffUtc, ref skippedRecent))
                        return;
                }
            }
            catch { return; }

            try
            {
                foreach (var sub in di.GetDirectories())
                {
                    if (IsReparsePoint(sub)) continue;
                    CollectFilesRecursive(sub, category, targetId, results, maxItems, ref targetCount, cutoffUtc, ref skippedRecent);
                    if (targetCount >= maxItems) return;
                }
            }
            catch { }
        }

        private static void CollectDevFilesRecursive(
            DirectoryInfo di,
            List<CleanerFileItem> results,
            int maxItems,
            ref int targetCount)
        {
            if (!di.Exists || IsReparsePoint(di) || targetCount >= maxItems) return;

            try
            {
                foreach (var sub in di.GetDirectories())
                {
                    if (IsReparsePoint(sub))
                        continue;

                    string name = sub.Name.ToLowerInvariant();
                    int dummySkipped = 0;
                    if (name is "bin" or "obj" or ".vs")
                    {
                        if (OverlapsCurrentAppDirectory(sub.FullName))
                            continue;

                        int beforeCount = targetCount;
                        CollectFilesRecursive(sub, "개발 캐시", "dev_projects", results, maxItems, ref targetCount, null, ref dummySkipped);

                        if (targetCount == beforeCount && targetCount < maxItems)
                        {
                            results.Add(new CleanerFileItem
                            {
                                Category = "개발 캐시",
                                TargetId = "dev_projects",
                                FileName = $"[빈 폴더] {sub.Name}",
                                FullPath = sub.FullName,
                                FileSizeBytes = 0,
                                IsSelected = true,
                                IsDirectory = true
                            });
                            targetCount++;
                        }
                    }
                    else if (name is not "publish" and not ".git" and not "node_modules")
                    {
                        if (!IsPathEqualOrUnder(NormalizeDirPath(sub.FullName), NormalizeDirPath(AppContext.BaseDirectory)))
                        {
                            CollectDevFilesRecursive(sub, results, maxItems, ref targetCount);
                        }
                    }

                    if (targetCount >= maxItems) return;
                }
            }
            catch { }
        }

        public static (long FreedBytes, int DeletedFiles, int FailedFiles, bool RecycleBinEmptied) DeleteSelectedFiles(
            IEnumerable<CleanerFileItem> filesToDelete,
            IProgress<(double Percent, string? Log)>? progress,
            string? devRootPath = null)
        {
            var fileList = filesToDelete.ToList();
            if (fileList.Count == 0) return (0, 0, 0, false);

            bool hasWuFiles = fileList.Any(x => x.TargetId == "wu_cache");
            ServiceController? sc = null;
            bool stoppedWuService = false;

            if (hasWuFiles)
            {
                try
                {
                    sc = new ServiceController("wuauserv");
                    if (sc.Status == ServiceControllerStatus.Running)
                    {
                        progress?.Report((0, " -> [안내] 파일 정리를 위해 Windows 업데이트 기능을 잠시 멈추는 중..."));
                        sc.Stop();
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                        stoppedWuService = true;
                    }
                }
                catch (Exception ex)
                {
                    progress?.Report((0, $" -> [참고] 업데이트 기능을 잠시 멈추지 못했습니다: {ex.Message}"));
                }
            }

            var protectedRoots = BuildProtectedRootSet(devRootPath);
            long freedBytes = 0;
            int deleted = 0;
            int failed = 0;
            bool recycleBinEmptied = false;
            var affectedDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int reportStep = Math.Max(1, Math.Min(150, fileList.Count / 20));

            for (int i = 0; i < fileList.Count; i++)
            {
                var item = fileList[i];
                try
                {
                    if (item.TargetId == "recycle_bin" && item.FullPath == RecycleBinVirtualPath)
                    {
                        int hr = SHEmptyRecycleBinW(IntPtr.Zero, null, SHERB_NOCONFIRMATION | SHERB_NOPROGRESSUI | SHERB_NOSOUND);
                        if (hr == 0)
                        {
                            freedBytes += item.FileSizeBytes;
                            deleted++;
                            recycleBinEmptied = true;
                            progress?.Report(((i + 1) * 100.0 / fileList.Count, $" -> [휴지통] 휴지통 비우기 완료 ({CleanerTargetItem.FormatBytes(item.FileSizeBytes)} 확보)"));
                        }
                        else
                        {
                            failed++;
                        }
                    }
                    else if (item.IsDirectory && Directory.Exists(item.FullPath))
                    {
                        if (!IsProtectedDirectory(item.FullPath, protectedRoots) &&
                            !OverlapsCurrentAppDirectory(item.FullPath) &&
                            !Directory.EnumerateFiles(item.FullPath, "*", SearchOption.AllDirectories).Any())
                        {
                            Directory.Delete(item.FullPath, true);
                            deleted++;
                        }
                    }
                    else if (File.Exists(item.FullPath))
                    {
                        long len = item.FileSizeBytes;
                        File.Delete(item.FullPath);
                        freedBytes += len;
                        deleted++;

                        string? dir = Path.GetDirectoryName(item.FullPath);
                        if (!string.IsNullOrEmpty(dir))
                        {
                            affectedDirs.Add(dir);
                        }
                    }
                }
                catch
                {
                    failed++;
                }

                bool isLast = i == fileList.Count - 1;
                if ((i + 1) % reportStep == 0 || isLast)
                {
                    double pct = (i + 1) * 100.0 / fileList.Count;
                    string? msg = ((i + 1) % 150 == 0 || isLast)
                        ? $" -> [{i + 1}/{fileList.Count}] 파일 삭제 진행 중... ({CleanerTargetItem.FormatBytes(freedBytes)} 확보)"
                        : null;
                    progress?.Report((pct, msg));
                }
            }

            // 빈 폴더 연쇄 정리 시도 (시스템/캐시 루트 폴더 및 현재 앱 실행 폴더 보호)
            foreach (var startDir in affectedDirs.OrderByDescending(d => d.Length))
            {
                string? current = startDir;
                while (!string.IsNullOrEmpty(current))
                {
                    try
                    {
                        if (IsProtectedDirectory(current, protectedRoots)) break;
                        if (!Directory.Exists(current)) break;
                        if (Directory.EnumerateFileSystemEntries(current).Any()) break;

                        string dirName = Path.GetFileName(NormalizeDirPath(current));
                        Directory.Delete(current, false);

                        // 개발 빌드 폴더(bin/obj/.vs) 자체를 지웠으면 상위 프로젝트 폴더는 건드리지 않음
                        if (dirName.Equals("bin", StringComparison.OrdinalIgnoreCase) ||
                            dirName.Equals("obj", StringComparison.OrdinalIgnoreCase) ||
                            dirName.Equals(".vs", StringComparison.OrdinalIgnoreCase))
                        {
                            break;
                        }

                        current = Directory.GetParent(current)?.FullName;
                    }
                    catch
                    {
                        break;
                    }
                }
            }

            if (sc != null)
            {
                try
                {
                    if (stoppedWuService && sc.Status == ServiceControllerStatus.Stopped)
                    {
                        progress?.Report((100, " -> [안내] Windows 업데이트 기능을 다시 켜는 중..."));
                        sc.Start();
                    }
                }
                catch { }
                finally
                {
                    sc.Dispose();
                }
            }

            progress?.Report((100, $" -> 정리 완료: {deleted:N0}개 삭제 ({CleanerTargetItem.FormatBytes(freedBytes)} 확보, 사용 중이라 남긴 파일 {failed:N0}개)"));
            return (freedBytes, deleted, failed, recycleBinEmptied);
        }
    }
}
