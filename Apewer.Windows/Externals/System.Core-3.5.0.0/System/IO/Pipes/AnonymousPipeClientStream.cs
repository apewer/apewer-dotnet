#if NET20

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
    internal sealed class AnonymousPipeClientStream : PipeStream
    {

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
                        throw new ArgumentOutOfRangeException("value", "ArgumentOutOfRange_TransmissionModeByteOrMsg");
                    case PipeTransmissionMode.Message:
                        throw new NotSupportedException("NotSupported_AnonymousPipeMessagesNotSupported");
                }
            }
        }

        public AnonymousPipeClientStream(string pipeHandleAsString)
            : this(PipeDirection.In, pipeHandleAsString)
        {
        }

        [SecurityCritical]
        [PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
        public AnonymousPipeClientStream(PipeDirection direction, string pipeHandleAsString)
            : this(direction, new SafePipeHandle((IntPtr)long.Parse(pipeHandleAsString), true))
        {
        }

        [SecurityCritical]
        [PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
        public AnonymousPipeClientStream(PipeDirection direction, SafePipeHandle safePipeHandle)
            : base(direction, 0)
        {
            if (direction == PipeDirection.InOut)
            {
                throw new NotSupportedException("NotSupported_AnonymousPipeUnidirectional");
            }
            if (UnsafeNativeMethods.GetFileType(safePipeHandle) != 3)
            {
                throw new IOException("IO_IO_InvalidPipeHandle");
            }
            base.InitializeHandle(safePipeHandle, true, false);
            base.State = PipeState.Connected;
        }

        ~AnonymousPipeClientStream()
        {
            Dispose(false);
        }
    }


}

#endif
