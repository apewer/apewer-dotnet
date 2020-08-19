#if NET20

using Apewer.Internals.Interop;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using System;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.IO.Pipes
{

    [HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
    internal sealed class AnonymousPipeServerStream : PipeStream
    {
        private SafePipeHandle m_clientHandle;

        private bool m_clientHandleExposed;

        public SafePipeHandle ClientSafePipeHandle
        {
            [SecurityCritical]
            get
            {
                m_clientHandleExposed = true;
                return m_clientHandle;
            }
        }

        public override PipeTransmissionMode TransmissionMode
        {
            [SecurityCritical]
            get
            {
                return PipeTransmissionMode.Byte;
            }
        }

        public override PipeTransmissionMode ReadMode
        {
            [SecurityCritical]
            set
            {
                CheckPipePropertyOperations();
                switch (value)
                {
                    case PipeTransmissionMode.Byte:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("value", System.SR.GetString("ArgumentOutOfRange_TransmissionModeByteOrMsg"));
                    case PipeTransmissionMode.Message:
                        throw new NotSupportedException(System.SR.GetString("NotSupported_AnonymousPipeMessagesNotSupported"));
                }
            }
        }

        public AnonymousPipeServerStream()
            : this(PipeDirection.Out, HandleInheritability.None, 0, null)
        {
        }

        public AnonymousPipeServerStream(PipeDirection direction)
            : this(direction, HandleInheritability.None, 0)
        {
        }

        public AnonymousPipeServerStream(PipeDirection direction, HandleInheritability inheritability)
            : this(direction, inheritability, 0)
        {
        }

        [SecurityCritical]
        [PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
        public AnonymousPipeServerStream(PipeDirection direction, HandleInheritability inheritability, int bufferSize)
            : base(direction, bufferSize)
        {
            if (direction == PipeDirection.InOut)
            {
                throw new NotSupportedException(System.SR.GetString("NotSupported_AnonymousPipeUnidirectional"));
            }
            if (inheritability >= HandleInheritability.None && inheritability <= HandleInheritability.Inheritable)
            {
                SECURITY_ATTRIBUTES secAttrs = PipeStream.GetSecAttrs(inheritability);
                Create(direction, secAttrs, bufferSize);
                return;
            }
            throw new ArgumentOutOfRangeException("inheritability", System.SR.GetString("ArgumentOutOfRange_HandleInheritabilityNoneOrInheritable"));
        }

        [SecurityCritical]
        [PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
        public AnonymousPipeServerStream(PipeDirection direction, HandleInheritability inheritability, int bufferSize, PipeSecurity pipeSecurity)
            : base(direction, bufferSize)
        {
            if (direction == PipeDirection.InOut)
            {
                throw new NotSupportedException(System.SR.GetString("NotSupported_AnonymousPipeUnidirectional"));
            }
            if (inheritability >= HandleInheritability.None && inheritability <= HandleInheritability.Inheritable)
            {
                object obj;
                SECURITY_ATTRIBUTES secAttrs = PipeStream.GetSecAttrs(inheritability, pipeSecurity, out obj);
                try
                {
                    Create(direction, secAttrs, bufferSize);
                }
                finally
                {
                    if (obj != null)
                    {
                        ((GCHandle)obj).Free();
                    }
                }
                return;
            }
            throw new ArgumentOutOfRangeException("inheritability", System.SR.GetString("ArgumentOutOfRange_HandleInheritabilityNoneOrInheritable"));
        }

        ~AnonymousPipeServerStream()
        {
            Dispose(false);
        }

        [SecurityCritical]
        [PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
        public AnonymousPipeServerStream(PipeDirection direction, SafePipeHandle serverSafePipeHandle, SafePipeHandle clientSafePipeHandle)
            : base(direction, 0)
        {
            if (direction == PipeDirection.InOut)
            {
                throw new NotSupportedException(System.SR.GetString("NotSupported_AnonymousPipeUnidirectional"));
            }
            if (UnsafeNativeMethods.GetFileType(serverSafePipeHandle) != 3)
            {
                throw new IOException(System.SR.GetString("IO_IO_InvalidPipeHandle"));
            }
            if (UnsafeNativeMethods.GetFileType(clientSafePipeHandle) != 3)
            {
                throw new IOException(System.SR.GetString("IO_IO_InvalidPipeHandle"));
            }
            base.InitializeHandle(serverSafePipeHandle, true, false);
            m_clientHandle = clientSafePipeHandle;
            m_clientHandleExposed = true;
            base.State = PipeState.Connected;
        }

        [SecurityCritical]
        public string GetClientHandleAsString()
        {
            m_clientHandleExposed = true;
            return m_clientHandle.DangerousGetHandle().ToString();
        }

        [SecurityCritical]
        public void DisposeLocalCopyOfClientHandle()
        {
            if (m_clientHandle != null && !m_clientHandle.IsClosed)
            {
                m_clientHandle.Dispose();
            }
        }

        [SecurityCritical]
        protected override void Dispose(bool disposing)
        {
            try
            {
                if (!m_clientHandleExposed && m_clientHandle != null && !m_clientHandle.IsClosed)
                {
                    m_clientHandle.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        [SecurityCritical]
        private void Create(PipeDirection direction, SECURITY_ATTRIBUTES secAttrs, int bufferSize)
        {
            SafePipeHandle safePipeHandle;
            if (!((direction != PipeDirection.In) ? UnsafeNativeMethods.CreatePipe(out m_clientHandle, out safePipeHandle, secAttrs, bufferSize) : UnsafeNativeMethods.CreatePipe(out safePipeHandle, out m_clientHandle, secAttrs, bufferSize)))
            {
                System.IO.__Error.WinIOError(Marshal.GetLastWin32Error(), string.Empty);
            }
            SafePipeHandle handle;
            if (!UnsafeNativeMethods.DuplicateHandle(UnsafeNativeMethods.GetCurrentProcess(), safePipeHandle, UnsafeNativeMethods.GetCurrentProcess(), out handle, 0u, false, 2u))
            {
                System.IO.__Error.WinIOError(Marshal.GetLastWin32Error(), string.Empty);
            }
            safePipeHandle.Dispose();
            base.InitializeHandle(handle, false, false);
            base.State = PipeState.Connected;
        }
    }


}

#endif
