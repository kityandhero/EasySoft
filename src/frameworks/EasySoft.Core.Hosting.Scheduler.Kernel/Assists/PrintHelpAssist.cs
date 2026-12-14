namespace EasySoft.Core.Hosting.Scheduler.Kernel.Assists;

public class PrintHelpAssist
{
    public static string BuildHelp(string programName)
    {
        return $@"""
               {programName} - cross-platform service host

               Usage:
                 {programName} [--install | --install-all | --console | --help]

               Arguments:
                 (none)          Start normally. Runs as a Windows service or systemd
                                 unit when launched by the service manager; otherwise
                                 runs as a console application.

                 --install       Generate install and uninstall scripts for the
                                 current platform into <exe-dir>/scripts/.
                                 Does not perform any installation.

                 --install-all   Generate install and uninstall scripts for every
                                 supported platform (windows, linux, macos).

                 --console       Run as a console application. Skips Windows service
                                 and systemd integration even when the process was
                                 launched by the service manager.

                 --help, -h, -?  Show this help message.
               """;
    }
}