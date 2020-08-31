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

        /// <summary>错误消息。</summary>
        string Error { get; }

        /// <summary>消息。</summary>
        string Message { get; }

        /// <summary>执行失败时的异常。</summary>
        Exception Exception { get; }

    }

}
