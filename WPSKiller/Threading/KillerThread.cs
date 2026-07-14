using System;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace WPSKiller.Threading
{
    // Wrapper to the Thread class, to help handling the stopping and starting phases
    internal class KillerThread
    {
        private Thread _thread;
        private bool _shouldRun;

        public KillerThread()
        {
            _thread = new Thread(new ThreadStart(KillWpsLoop));
            _thread.IsBackground = true;
            _shouldRun = false;
        }

        public bool IsAlive()
        {
            return _shouldRun;
        }

        public void Start()
        {
            _shouldRun = true;
            _thread.Start();
        }

        public void Stop()
        {
            _shouldRun = false;
            // The thread should stop automatically
        }

        private void KillWpsLoop()
        {
            while (_shouldRun)
            {
                FindAndKillWpsProcesses();

                Thread.Sleep(15000);
            }
        }

        private void FindAndKillWpsProcesses() 
        {
            Process[] wpsProcesses = Process.GetProcessesByName("wps");

            foreach (Process ps in wpsProcesses)
            {
                var time = DateTime.Now;
                var logBuilder = new StringBuilder();

                logBuilder
                    .Append(time.ToShortDateString())
                    .Append(" ")
                    .Append(time.ToShortTimeString())
                    .Append(":\t")
                    .Append("Found process `")
                    .Append(ps.ProcessName)
                    .Append('`');

                Debug.WriteLine(logBuilder.ToString());
                // ps.Kill();
            }
        }
    }
}
