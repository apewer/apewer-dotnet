using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer.Internals
{

    internal sealed class FontCollection : IDisposable
    {

        public IntPtr NativePointer = IntPtr.Zero;

        ~FontCollection() { Dispose(false); }

        public void Dispose() { Dispose(true); GC.SuppressFinalize(this); }

        private void Dispose(bool disposing) { }

    }

}
