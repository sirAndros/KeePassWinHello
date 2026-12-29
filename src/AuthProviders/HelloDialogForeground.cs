using System;
using System.Diagnostics;
using System.Threading;

namespace KeePassWinHello
{
    /// <summary>
    /// Keeps the Windows Hello dialog in front of KeePass's own windows while the prompt is being shown.
    /// The dialog belongs to another process and ignores biometrics when it is not the foreground window.
    /// </summary>
    sealed class HelloDialogForeground : IDisposable
    {
        // The title is localized, so the dialog is looked up by its class only
        private const string DialogClass = "Credential Dialog Xaml Host";
        private const int CheckIntervalMs = 100;
        private const int MaxChecks = 50;

        private volatile bool _stopped;

        private HelloDialogForeground() { }

        public static IDisposable Keep()
        {
            var keeper = new HelloDialogForeground();
            var thread = new Thread(keeper.Run) { IsBackground = true };
            thread.Start();
            return keeper;
        }

        private void Run()
        {
            try
            {
                for (int i = 0; i < MaxChecks && !_stopped; ++i)
                {
                    var dialog = Win32Window.Find(DialogClass, null);
                    if (dialog != null && !_stopped)
                        dialog.TakeForegroundFromCurrentProcess();
                    Thread.Sleep(CheckIntervalMs);
                }
            }
            catch (Exception ex)
            {
                Debug.Fail(ex.Message);
            }
        }

        public void Dispose()
        {
            _stopped = true;
        }
    }
}
