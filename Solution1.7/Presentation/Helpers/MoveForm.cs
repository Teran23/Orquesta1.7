using System;

namespace Presentation.Helpers
{
    internal class MoveForm
    {
        [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "ReleaseCapture")]

        public extern static void ReleaseCapture();

        [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "SendMessage")]

        public extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);


    }
}
