using System;

namespace Apewer
{

    /// <summary>表示方法不可并行。</summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class UnparallelAttribute : Attribute
    {

        /// <summary></summary>
        public static implicit operator bool(UnparallelAttribute unparallel) => unparallel != null;

    }

}
