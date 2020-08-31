using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer
{

    /// <summary>实验性的。</summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = true)]
    public sealed class ExperimentalAttribute : Attribute { }

}
