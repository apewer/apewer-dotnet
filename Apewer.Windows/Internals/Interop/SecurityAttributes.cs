using System;
using System.Runtime.InteropServices;

namespace Apewer.Internals.Interop
{

    /// <summary></summary>
    [StructLayout(LayoutKind.Sequential)]
    class SecurityAttributes
    {
        /// <summary></summary>
        public int length;
        /// <summary></summary>
        public IntPtr lpSecurityDescriptor;
        /// <summary></summary>
        public bool bInheritHandle;
    }

}
