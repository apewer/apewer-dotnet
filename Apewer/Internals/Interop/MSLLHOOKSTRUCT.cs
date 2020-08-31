using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Apewer.Internals.Interop
{

    /// <summary>Mouse Hook Struct</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal class MSLLHOOKSTRUCT
    {

        public Point pt;
        public int hwnd;
        public int wHitTestCode;
        public int dwExtraInfo;

    }

}
