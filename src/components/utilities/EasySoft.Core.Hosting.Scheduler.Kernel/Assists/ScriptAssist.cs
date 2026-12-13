namespace EasySoft.Core.Hosting.Scheduler.Kernel.Assists;

/// <summary>
/// 根据运行环境生成安装 / 卸载脚本。
/// 输出到 AppContext.BaseDirectory/scripts/，与 exe 同目录分发。
/// </summary>
public class ScriptAssist
{
    public static void Generate(string serviceName, bool all)
    {
        var outDir = Path.Combine(AppContext.BaseDirectory, "scripts");

        string[] targets;

        if (all)
        {
            targets = new[] { "windows", "linux", "macos" };
        }
        else
        {
            var current = CurrentPlatform();
            if (current is null)
            {
                Console.Error.WriteLine(
                    "Unsupported platform. Use --install-all to generate scripts for all platforms."
                );

                return;
            }

            targets = new[] { current };
        }

        if (!Directory.Exists(outDir))
        {
            try
            {
                Directory.CreateDirectory(outDir);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Cannot create '{outDir}': {ex.Message}");

                return;
            }
        }

        // 识别发布形态（决定脚本里是否需要 dotnet 宿主）
        var (exeName, frameworkDependent) = DescribeExecutable();

        // 逐平台生成
        foreach (var target in targets)
        {
            var paths = target switch
            {
                "windows" => new[]
                {
                    WriteWindowsInstall(
                        outDir,
                        serviceName,
                        exeName,
                        frameworkDependent
                    ),
                    WriteWindowsUninstall(outDir, serviceName),
                    WriteWindowsStart(outDir, serviceName),
                    WriteWindowsStop(outDir, serviceName)
                },
                "linux" => new[]
                {
                    WriteLinuxInstall(
                        outDir,
                        serviceName,
                        exeName,
                        frameworkDependent
                    ),
                    WriteLinuxUninstall(outDir, serviceName),
                    WriteLinuxStart(outDir, serviceName),
                    WriteLinuxStop(outDir, serviceName)
                },
                "macos" => new[]
                {
                    WriteMacInstall(
                        outDir,
                        serviceName,
                        exeName,
                        frameworkDependent
                    ),
                    WriteMacUninstall(outDir, serviceName),
                    WriteMacStart(outDir, serviceName),
                    WriteMacStop(outDir, serviceName)
                },
                _ => throw new InvalidOperationException($"Unsupported target: {target}")
            };

            foreach (var path in paths)
            {
                Console.WriteLine($"Generated: {path}");
            }
        }
    }

    private static string CurrentPlatform()
    {
        return OperatingSystem.IsWindows() ? "windows" :
            OperatingSystem.IsLinux() ? "linux" :
            OperatingSystem.IsMacOS() ? "macos" : null;
    }

    /// <summary>
    /// 框架依赖：ProcessPath=dotnet，EntryAssembly.Location=*.dll
    /// 自包含/单文件：ProcessPath=*(.exe)，Location 可能为空
    /// </summary>
    private static (string ExeName, bool FrameworkDependent) DescribeExecutable()
    {
        var processPath = Environment.ProcessPath;
        var entryLocation = Assembly.GetEntryAssembly()?.Location;

        var frameworkDependent = processPath is not null && Path.GetFileNameWithoutExtension(
                processPath
            )
            .Equals("dotnet", StringComparison.OrdinalIgnoreCase);

        var exeName = frameworkDependent
            ? Path.GetFileName(entryLocation)
            : Path.GetFileName(processPath);

        if (string.IsNullOrEmpty(exeName))
        {
            var assemblyName = Assembly.GetEntryAssembly()?.GetName().Name
                               ?? AppDomain.CurrentDomain.FriendlyName;

            exeName = frameworkDependent ? assemblyName + ".dll" : assemblyName;
        }

        return (exeName, frameworkDependent);
    }

    #region Windows

    private static string WriteWindowsInstall(
        string outDir,
        string name,
        string exeName,
        bool frameworkDependent
    )
    {
        var exeLine = frameworkDependent
            ? $"$dotnet = (Get-Command dotnet).Source\n$exe = Join-Path $root \"{exeName}\""
            : $"$dotnet = $null\n$exe = Join-Path $root \"{exeName}\"";

        var script = $$"""
                       #Requires -Version 5.1
                       param([string]$ServiceName = "{{name}}")
                       $ErrorActionPreference = 'Stop'

                       $isAdmin = ([Security.Principal.WindowsPrincipal]
                           [Security.Principal.WindowsIdentity]::GetCurrent()
                       ).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
                       if (-not $isAdmin) {
                           Write-Host "Please run this script as Administrator." -ForegroundColor Red
                           exit 1
                       }

                       # 脚本在 publish/scripts/windows/，exe 在 publish/
                       $root = Split-Path $PSScriptRoot -Parent
                       $root = Split-Path $root -Parent

                       {{exeLine}}
                       if (-not (Test-Path $exe)) {
                           Write-Host "Executable not found: $exe" -ForegroundColor Red
                           exit 1
                       }

                       # 升级：先停后删，等 SCM 清理
                       $svc = Get-Service $ServiceName -ErrorAction SilentlyContinue
                       if ($svc) {
                           if ($svc.Status -ne 'Stopped') {
                               Stop-Service $ServiceName -Force
                               $svc.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(15))
                           }
                           & sc.exe delete $ServiceName | Out-Null
                           for ($i = 0; $i -lt 20; $i++) {
                               Start-Sleep -Milliseconds 500
                               if (-not (Get-Service $ServiceName -ErrorAction SilentlyContinue)) { break }
                           }
                       }

                       # 注意 = 后必须有空格
                       $binPath = if ($dotnet) { "`"$dotnet`" `"$exe`"" } else { "`"$exe`"" }
                       & sc.exe create $ServiceName binPath= $binPath start= auto DisplayName= $ServiceName | Out-Null
                       if ($LASTEXITCODE -ne 0) {
                           Write-Host "sc create failed: $LASTEXITCODE" -ForegroundColor Red
                           exit 1
                       }

                       Write-Host "Service '$ServiceName' installed." -ForegroundColor Green
                       Write-Host "Start with: Start-Service $ServiceName"
                       """;

        var path = Path.Combine(
            outDir,
            "windows",
            "install.ps1"
        );

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        WriteScript(
            path,
            script,
            true
        );

        return path;
    }

    private static string WriteWindowsUninstall(string outDir, string name)
    {
        var script = $$"""
                       #Requires -Version 5.1
                       param([string]$ServiceName = "{{name}}")
                       $ErrorActionPreference = 'Stop'

                       $isAdmin = ([Security.Principal.WindowsPrincipal]
                           [Security.Principal.WindowsIdentity]::GetCurrent()
                       ).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
                       if (-not $isAdmin) {
                           Write-Host "Please run this script as Administrator." -ForegroundColor Red
                           exit 1
                       }

                       $svc = Get-Service $ServiceName -ErrorAction SilentlyContinue
                       if (-not $svc) { Write-Host "Not installed."; exit 0 }

                       if ($svc.Status -ne 'Stopped') {
                           Stop-Service $ServiceName -Force
                           $svc.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(15))
                       }
                       & sc.exe delete $ServiceName | Out-Null
                       Write-Host "Service '$ServiceName' uninstalled." -ForegroundColor Green
                       """;

        var path = Path.Combine(
            outDir,
            "windows",
            "uninstall.ps1"
        );

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        WriteScript(
            path,
            script,
            true
        );

        return path;
    }

    private static string WriteWindowsStart(string outDir, string name)
    {
        var script = $$"""
                       #Requires -Version 5.1
                       param([string]$ServiceName = "{{name}}")
                       $ErrorActionPreference = 'Stop'

                       $isAdmin = ([Security.Principal.WindowsPrincipal]
                           [Security.Principal.WindowsIdentity]::GetCurrent()
                       ).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
                       if (-not $isAdmin) {
                           Write-Host "Please run this script as Administrator." -ForegroundColor Red
                           exit 1
                       }

                       $svc = Get-Service $ServiceName -ErrorAction SilentlyContinue
                       if (-not $svc) {
                           Write-Host "Service '$ServiceName' is not installed." -ForegroundColor Red
                           exit 1
                       }

                       if ($svc.Status -eq 'Running') {
                           Write-Host "Service '$ServiceName' is already running."
                           exit 0
                       }

                       Start-Service $ServiceName
                       $svc.WaitForStatus('Running', [TimeSpan]::FromSeconds(15))
                       Write-Host "Service '$ServiceName' started." -ForegroundColor Green
                       """;

        var path = Path.Combine(
            outDir,
            "windows",
            "start.ps1"
        );
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        WriteScript(
            path,
            script,
            true
        );
        return path;
    }

    private static string WriteWindowsStop(string outDir, string name)
    {
        var script = $$"""
                       #Requires -Version 5.1
                       param([string]$ServiceName = "{{name}}")
                       $ErrorActionPreference = 'Stop'

                       $isAdmin = ([Security.Principal.WindowsPrincipal]
                           [Security.Principal.WindowsIdentity]::GetCurrent()
                       ).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
                       if (-not $isAdmin) {
                           Write-Host "Please run this script as Administrator." -ForegroundColor Red
                           exit 1
                       }

                       $svc = Get-Service $ServiceName -ErrorAction SilentlyContinue
                       if (-not $svc) {
                           Write-Host "Service '$ServiceName' is not installed." -ForegroundColor Red
                           exit 1
                       }

                       if ($svc.Status -eq 'Stopped') {
                           Write-Host "Service '$ServiceName' is already stopped."
                           exit 0
                       }

                       Stop-Service $ServiceName -Force
                       $svc.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(15))
                       Write-Host "Service '$ServiceName' stopped." -ForegroundColor Green
                       """;

        var path = Path.Combine(
            outDir,
            "windows",
            "stop.ps1"
        );

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        WriteScript(
            path,
            script,
            true
        );

        return path;
    }

    #endregion

    #region Linux

    private static string WriteLinuxInstall(
        string outDir,
        string name,
        string exeName,
        bool frameworkDependent
    )
    {
        var execStart = frameworkDependent
            ? $"/usr/bin/dotnet \"${{ROOT_DIR}}/{exeName}\""
            : $"\"${{ROOT_DIR}}/{exeName}\"";

        var dotnetCheck = frameworkDependent
            ? "command -v dotnet >/dev/null 2>&1 || { echo 'dotnet not found in PATH.' >&2; exit 1; }"
            : string.Empty;

        var script = $$"""
                       #!/usr/bin/env bash
                       set -euo pipefail

                       SERVICE_NAME="{{name}}"
                       SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
                       ROOT_DIR="$(cd "${SCRIPT_DIR}/../.." && pwd)"
                       UNIT="/etc/systemd/system/${SERVICE_NAME}.service"

                       [[ $EUID -eq 0 ]] || { echo "Please run as root (sudo)." >&2; exit 1; }
                       {{dotnetCheck}}

                       if systemctl list-unit-files | grep -q "^${SERVICE_NAME}.service"; then
                           systemctl stop "$SERVICE_NAME" || true
                           systemctl disable "$SERVICE_NAME" || true
                       fi

                       cat > "$UNIT" <<EOF
                       [Unit]
                       Description=${SERVICE_NAME}
                       After=network.target

                       [Service]
                       Type=simple
                       ExecStart={{execStart}}
                       WorkingDirectory=${ROOT_DIR}
                       Restart=always
                       RestartSec=10
                       # 如需非 root 运行：
                       # User=myuser
                       # Group=myuser

                       [Install]
                       WantedBy=multi-user.target
                       EOF

                       systemctl daemon-reload
                       systemctl enable "$SERVICE_NAME"
                       systemctl start "$SERVICE_NAME"
                       echo "Service '$SERVICE_NAME' installed and started."
                       """;

        var path = Path.Combine(
            outDir,
            "linux",
            "install.sh"
        );

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        WriteScript(
            path,
            script,
            false
        );

        return path;
    }

    private static string WriteLinuxUninstall(string outDir, string name)
    {
        var script = $$"""
                       #!/usr/bin/env bash
                       set -euo pipefail

                       SERVICE_NAME="{{name}}"
                       UNIT="/etc/systemd/system/${SERVICE_NAME}.service"

                       [[ $EUID -eq 0 ]] || { echo "Please run as root (sudo)." >&2; exit 1; }
                       [[ -f "$UNIT" ]] || { echo "Not installed."; exit 0; }

                       systemctl stop "$SERVICE_NAME" || true
                       systemctl disable "$SERVICE_NAME" || true
                       rm -f "$UNIT"
                       systemctl daemon-reload
                       systemctl reset-failed "$SERVICE_NAME" 2>/dev/null || true
                       echo "Service '$SERVICE_NAME' uninstalled."
                       """;

        var path = Path.Combine(
            outDir,
            "linux",
            "uninstall.sh"
        );

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        WriteScript(
            path,
            script,
            false
        );

        return path;
    }

    private static string WriteLinuxStart(string outDir, string name)
    {
        var script = $$"""
                       #!/usr/bin/env bash
                       set -euo pipefail

                       SERVICE_NAME="{{name}}"
                       UNIT="/etc/systemd/system/${SERVICE_NAME}.service"

                       [[ $EUID -eq 0 ]] || { echo "Please run as root (sudo)." >&2; exit 1; }
                       [[ -f "$UNIT" ]] || { echo "Service '$SERVICE_NAME' is not installed." >&2; exit 1; }

                       if systemctl is-active --quiet "$SERVICE_NAME"; then
                           echo "Service '$SERVICE_NAME' is already running."
                           exit 0
                       fi

                       systemctl start "$SERVICE_NAME"
                       echo "Service '$SERVICE_NAME' started."
                       """;

        var path = Path.Combine(
            outDir,
            "linux",
            "start.sh"
        );
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        WriteScript(
            path,
            script,
            false
        );
        return path;
    }

    private static string WriteLinuxStop(string outDir, string name)
    {
        var script = $$"""
                       #!/usr/bin/env bash
                       set -euo pipefail

                       SERVICE_NAME="{{name}}"
                       UNIT="/etc/systemd/system/${SERVICE_NAME}.service"

                       [[ $EUID -eq 0 ]] || { echo "Please run as root (sudo)." >&2; exit 1; }
                       [[ -f "$UNIT" ]] || { echo "Service '$SERVICE_NAME' is not installed." >&2; exit 1; }

                       if ! systemctl is-active --quiet "$SERVICE_NAME"; then
                           echo "Service '$SERVICE_NAME' is already stopped."
                           exit 0
                       fi

                       systemctl stop "$SERVICE_NAME"
                       echo "Service '$SERVICE_NAME' stopped."
                       """;

        var path = Path.Combine(
            outDir,
            "linux",
            "stop.sh"
        );

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        WriteScript(
            path,
            script,
            false
        );

        return path;
    }

    #endregion

    #region Mac

    private static string WriteMacInstall(
        string outDir,
        string name,
        string exeName,
        bool frameworkDependent
    )
    {
        var label = "com.example." + name.ToLowerInvariant();

        var programArgs = frameworkDependent
            ? $"<string>/usr/bin/dotnet</string><string>${{ROOT_DIR}}/{exeName}</string>"
            : $"<string>${{ROOT_DIR}}/{exeName}</string>";

        var script = $$"""
                       #!/usr/bin/env bash
                       set -euo pipefail

                       LABEL="{{label}}"
                       SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
                       ROOT_DIR="$(cd "${SCRIPT_DIR}/../.." && pwd)"
                       PLIST="/Library/LaunchDaemons/${LABEL}.plist"

                       [[ $EUID -eq 0 ]] || { echo "Please run as root (sudo)." >&2; exit 1; }

                       if [[ -f "$PLIST" ]]; then
                           launchctl bootout system "$PLIST" 2>/dev/null \
                               || launchctl unload -w "$PLIST" 2>/dev/null || true
                       fi

                       cat > "$PLIST" <<EOF
                       <?xml version="1.0" encoding="UTF-8"?>
                       <!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
                       <plist version="1.0"><dict>
                         <key>Label</key><string>${LABEL}</string>
                         <key>ProgramArguments</key>
                         <array>{{programArgs}}</array>
                         <key>WorkingDirectory</key><string>${ROOT_DIR}</string>
                         <key>RunAtLoad</key><true/>
                         <key>KeepAlive</key><dict><key>Crashed</key><true/></dict>
                         <key>StandardOutPath</key><string>/var/log/${LABEL}.out.log</string>
                         <key>StandardErrorPath</key><string>/var/log/${LABEL}.err.log</string>
                       </dict></plist>
                       EOF

                       launchctl bootstrap system "$PLIST"
                       launchctl enable "system/${LABEL}"
                       echo "Service '$LABEL' installed."
                       """;

        var path = Path.Combine(
            outDir,
            "macos",
            "install.sh"
        );
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        WriteScript(
            path,
            script,
            false
        );
        return path;
    }

    private static string WriteMacUninstall(string outDir, string name)
    {
        var label = "com.example." + name.ToLowerInvariant();

        var script = $$"""
                       #!/usr/bin/env bash
                       set -euo pipefail

                       LABEL="{{label}}"
                       PLIST="/Library/LaunchDaemons/${LABEL}.plist"

                       [[ $EUID -eq 0 ]] || { echo "Please run as root (sudo)." >&2; exit 1; }
                       [[ -f "$PLIST" ]] || { echo "Not installed."; exit 0; }

                       launchctl bootout system "$PLIST" 2>/dev/null \
                           || launchctl unload -w "$PLIST" 2>/dev/null || true
                       rm -f "$PLIST"
                       echo "Service '$LABEL' uninstalled."
                       """;

        var path = Path.Combine(
            outDir,
            "macos",
            "uninstall.sh"
        );

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        WriteScript(
            path,
            script,
            false
        );

        return path;
    }

    private static string WriteMacStart(string outDir, string name)
    {
        var label = "com.example." + name.ToLowerInvariant();

        var script = $$"""
                       #!/usr/bin/env bash
                       set -euo pipefail

                       LABEL="{{label}}"
                       PLIST="/Library/LaunchDaemons/${LABEL}.plist"

                       [[ $EUID -eq 0 ]] || { echo "Please run as root (sudo)." >&2; exit 1; }
                       [[ -f "$PLIST" ]] || { echo "Service '$LABEL' is not installed." >&2; exit 1; }

                       # 已在 launchd 中注册：直接 kickstart；否则 bootstrap
                       if launchctl print "system/${LABEL}" >/dev/null 2>&1; then
                           if launchctl print "system/${LABEL}" 2>/dev/null | grep -q "state = running"; then
                               echo "Service '$LABEL' is already running."
                               exit 0
                           fi
                           launchctl kickstart "system/${LABEL}"
                       else
                           launchctl bootstrap system "$PLIST"
                           launchctl enable "system/${LABEL}"
                       fi

                       echo "Service '$LABEL' started."
                       """;

        var path = Path.Combine(
            outDir,
            "macos",
            "start.sh"
        );
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        WriteScript(
            path,
            script,
            false
        );
        return path;
    }

    private static string WriteMacStop(string outDir, string name)
    {
        var label = "com.easy-soft." + name.ToLowerInvariant();

        var script = $$"""
                       #!/usr/bin/env bash
                       set -euo pipefail

                       LABEL="{{label}}"
                       PLIST="/Library/LaunchDaemons/${LABEL}.plist"

                       [[ $EUID -eq 0 ]] || { echo "Please run as root (sudo)." >&2; exit 1; }
                       [[ -f "$PLIST" ]] || { echo "Service '$LABEL' is not installed." >&2; exit 1; }

                       if ! launchctl print "system/${LABEL}" >/dev/null 2>&1; then
                           echo "Service '$LABEL' is already stopped."
                           exit 0
                       fi

                       # KeepAlive 会立即重启被 kill 的进程，必须 bootout 才能真正停住
                       launchctl bootout system "$PLIST"
                       echo "Service '$LABEL' stopped."
                       """;

        var path = Path.Combine(
            outDir,
            "macos",
            "stop.sh"
        );

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        WriteScript(
            path,
            script,
            false
        );

        return path;
    }

    #endregion

    /// <summary>
    /// 统一 LF，避免 Windows 上生成的 .sh 到 Linux 下因 CRLF 无法执行。
    /// .ps1 用 UTF-8 BOM（PowerShell 5.1 友好），.sh 用 UTF-8 无 BOM（BOM 会破坏 shebang）。
    /// 非 Windows 平台自动 chmod +x。
    /// </summary>
    private static void WriteScript(string path, string content, bool isPowerShell)
    {
        content = content.Replace("\r\n", "\n");

        var encoding = new UTF8Encoding(isPowerShell);

        File.WriteAllText(
            path,
            content,
            encoding
        );

        if (!OperatingSystem.IsWindows())
        {
            try
            {
                File.SetUnixFileMode(
                    path,
                    UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
                    UnixFileMode.GroupRead | UnixFileMode.GroupExecute |
                    UnixFileMode.OtherRead | UnixFileMode.OtherExecute
                );
            }
            catch
            {
                // 不支持 Unix 权限位的文件系统（如 FAT）忽略
            }
        }
    }
}