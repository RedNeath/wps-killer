using System;
using System.Diagnostics;
using System.Text;
using System.Threading;
using WPSKiller.Helpers;

namespace WPSKiller.Threading
{
    // Wrapper to the Thread class, to help handling the stopping and starting phases
    internal class KillerThread
    {
        private Thread? _thread;
        private bool _shouldRun;

        public KillerThread()
        {
            _shouldRun = false;
        }

        public bool IsAlive()
        {
            return _shouldRun;
        }

        public void Start()
        {
            _shouldRun = true;
            _thread = new Thread(new ThreadStart(KillWpsLoop));
            _thread.IsBackground = true;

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
                ProcessHelper.FindAndKillWpsProcesses();

                Thread.Sleep(16000);
            }
        }
    }
}
