using System;
using System.Management;
using System.Runtime.InteropServices;

namespace DaireApplication.ViewModels
{
    public static class BrightnessManager
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        private const int HWND_BROADCAST = 0xffff;
        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_MONITORPOWER = 0xF170;

        public static void SetBrightness(byte targetBrightness)
        {
            using var mclass = new ManagementClass("WmiMonitorBrightnessMethods");
            mclass.Scope = new ManagementScope("root\\wmi");
            foreach (ManagementObject instance in mclass.GetInstances())
            {
                instance.InvokeMethod("WmiSetBrightness", new object[] { UInt32.MaxValue, targetBrightness });
            }
        }

        public static void TurnOffScreen()
        {
            SendMessage((IntPtr)HWND_BROADCAST, WM_SYSCOMMAND, (IntPtr)SC_MONITORPOWER, (IntPtr)2);
        }
    }
}
