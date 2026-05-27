using System;
using System.Runtime.InteropServices;

namespace Presentation.Helpers
{
    internal static class AnimateWindows
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool AnimateWindow(IntPtr hWnd, int time, AnimateWindowFlags flags);

        [Flags]
        public enum AnimateWindowFlags
        {
            // Tipos de Animaciones
            AW_CENTER = 0x00000010,
            AW_SLIDE = 0X00040000,
            AW_BLEND = 0x00080000,

            //Direcciones de Animación

            AW_HOR_POSITIVE = 0x000000001,
            AW_HOR_NEGATIVE = 0x000000002,
            AW_VER_POSITIVE = 0x000000004,
            AW_VER_NEGATIVE = 0x000000008,

            //Acciones de Animación

            AW_HIDE = 0x00010000,
            AW_ACTIVATE = 0x00020000,
        }
        public static void Start(Control target, int duracionMS, AnimateWindowFlags flags)
        {
            if (target == null)
                return;
            AnimateWindow(target.Handle, duracionMS, flags);

        }
    }
}