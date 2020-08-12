using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer
{

    /// <summary>可记录日志。</summary>
    public interface ILogable
    {

        /// <summary>日志记录程序。</summary>
        Logger Logger { get; }

    }

}
