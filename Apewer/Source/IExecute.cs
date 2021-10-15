using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer.Source
{

    /// <summary>数据库引擎的执行结果。</summary>
    public interface IExecute 
    {

        /// <summary>语句执行成功。</summary>
        bool Success { get; }

        /// <summary>受影响的行数。</summary>
        int Rows { get; }

        /// <summary>消息。</summary>
        string Message { get; }

    }

}
