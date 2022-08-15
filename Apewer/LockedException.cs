using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer
{

    /// <summary>发生了锁定异常。</summary>
    public sealed class LockedException : Exception
    {

        /// <summary>创建锁定异常。</summary>
        public LockedException(string message = null) : base(message) { }

    }

}
