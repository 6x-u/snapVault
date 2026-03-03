using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Reflection;

namespace SnapVault.Helpers
{
    public static class AntiReverseEngineering
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool IsDebuggerPresent();

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CheckRemoteDebuggerPresent(IntPtr hProcess, ref bool isDebuggerPresent);

        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtQueryInformationProcess(IntPtr processHandle, int processInformationClass, ref IntPtr processInformation, int processInformationLength, ref int returnLength);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetModuleHandle(string? lpModuleName);

        public static void Initialize()
        {
            if (DetectDebugger())
            {
                Environment.Exit(0);
                return;
            }

            if (DetectRemoteDebugger())
            {
                Environment.Exit(0);
                return;
            }

            if (DetectDebuggerTools())
            {
                Environment.Exit(0);
                return;
            }

            if (DetectSandbox())
            {
                Environment.Exit(0);
                return;
            }

            if (DetectHooks())
            {
                Environment.Exit(0);
                return;
            }

            ValidateAssembly();

            Task.Run(async () =>
            {
                while (true)
                {
                    await Task.Delay(3000);
                    if (DetectDebugger() || DetectRemoteDebugger() || DetectDebuggerTools())
                        Environment.Exit(0);
                }
            });
        }

        private static bool DetectDebugger()
        {
            try { return IsDebuggerPresent() || Debugger.IsAttached; }
            catch { return false; }
        }

        private static bool DetectRemoteDebugger()
        {
            try
            {
                bool isDebuggerPresent = false;
                CheckRemoteDebuggerPresent(Process.GetCurrentProcess().Handle, ref isDebuggerPresent);
                return isDebuggerPresent;
            }
            catch { return false; }
        }

        private static bool DetectDebuggerTools()
        {
            try
            {
                string[] dangerousProcesses = {
                    "dnspy", "dnSpy", "x64dbg", "x32dbg", "ollydbg", "ida", "ida64",
                    "idag", "idag64", "idaw", "idaw64", "idaq", "idaq64",
                    "windbg", "immunitydebugger", "wireshark", "fiddler",
                    "charles", "processhacker", "procmon", "procexp",
                    "pestudio", "megadumper", "de4dot", "ilspy",
                    "dotpeek", "justdecompile", "reflexil", "sae",
                    "cheatengine", "httpdebugger", "httpdebuggerpro",
                    "ghidra", "cutter", "radare2", "r2", "binary ninja",
                    "hxd", "010editor", "reshacker", "cff explorer",
                    "die", "exeinfope", "lordpe", "petools"
                };

                foreach (Process proc in Process.GetProcesses())
                {
                    try
                    {
                        string name = proc.ProcessName.ToLower();
                        foreach (string danger in dangerousProcesses)
                            if (name.Contains(danger.ToLower()))
                                return true;
                    }
                    catch { }
                }
                return false;
            }
            catch { return false; }
        }

        private static bool DetectSandbox()
        {
            try
            {
                string[] sandboxModules = { "sbiedll.dll", "dbghelp.dll", "api_log.dll", "dir_watch.dll", "pstorec.dll", "vmcheck.dll", "wpespy.dll", "SxIn.dll", "Sf2.dll", "snxhk.dll", "cmdvrt32.dll", "cmdvrt64.dll" };
                foreach (string mod in sandboxModules)
                    if (GetModuleHandle(mod) != IntPtr.Zero)
                        return true;

                string sys = Environment.SystemDirectory.ToLower();
                if (sys.Contains("sandbox") || sys.Contains("virus") || sys.Contains("malware") || sys.Contains("sample"))
                    return true;

                if (Environment.MachineName.ToLower().Contains("sandbox") || Environment.MachineName.ToLower().Contains("malware"))
                    return true;

                return false;
            }
            catch { return false; }
        }

        private static bool DetectHooks()
        {
            try
            {
                string[] hookDlls = { "EasyHook32.dll", "EasyHook64.dll", "HookSharp.dll", "mhook.dll", "Detours.dll" };
                foreach (string dll in hookDlls)
                    if (GetModuleHandle(dll) != IntPtr.Zero)
                        return true;
                return false;
            }
            catch { return false; }
        }

        private static void ValidateAssembly()
        {
            try
            {
                var asm = Assembly.GetExecutingAssembly();
                var name = asm.GetName();
                if (name.Name != "SnapVault") Environment.Exit(0);
                var attrs = asm.GetCustomAttributes<AssemblyCompanyAttribute>().ToArray();
                if (attrs.Length > 0 && !attrs[0].Company.Contains("MERO")) Environment.Exit(0);
            }
            catch { }
        }
    }
}
