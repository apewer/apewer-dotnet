using System;
using System.Runtime.InteropServices;

namespace Apewer.Internals.Interop
{

    /// <summary></summary>
    [StructLayout(LayoutKind.Sequential)]
    struct ProcessInformation
    {
        /// <summary></summary>
        public IntPtr hProcess;
        /// <summary></summary>
        public IntPtr hThread;
        /// <summary></summary>
        public uint dwProcessId;
        /// <summary></summary>
        public uint dwThreadId;
    }

}
