using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Vanara.PInvoke;

namespace WPSKiller.Helpers
{
    internal class ProcessHelper
    {
        public static void FindAndKillWpsProcesses()
        {
            Process currentProcess = Process.GetCurrentProcess();
            uint[] processIds = new uint[1024];
            uint bytesReturned;

            if (!Kernel32.EnumProcesses(processIds, (uint)(processIds.Length * sizeof(uint)), out bytesReturned))
            {
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
            }

            uint numProcess = (bytesReturned / sizeof(uint));
            for (int i = 0; i < numProcess; i++)
            {
                uint pid = processIds[i];
                if (pid == 0 || pid == currentProcess.Id) continue; // Skip the System Idle Process

                try
                {
                    using (var process = Process.GetProcessById((int)pid))
                    {
                        if (process.ProcessName.IndexOf("wps", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            //var time = DateTime.Now;
                            //var logBuilder = new StringBuilder();
                            //logBuilder
                            //    .Append(time.ToShortDateString())
                            //    .Append(" ")
                            //    .Append(time.ToShortTimeString())
                            //    .Append(":\t")
                            //    .Append("Found process `")
                            //    .Append(process.ProcessName)
                            //    .Append('`');
                            //Debug.WriteLine(logBuilder.ToString());
                            process.Kill(); // Kill the process
                        }
                    }
                } catch (ArgumentException e)
                {
                    Debug.WriteLine(e.Message);
                }
            }
        }
    }
}
