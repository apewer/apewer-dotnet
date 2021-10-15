using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer.Source
{

    /// <summary></summary>
    public class Example
    {

        /// <summary></summary>
        public static IExecute InvalidExecuteConnection => new Execute(false, "连接无效。");

        /// <summary></summary>
        public static IExecute InvalidExecuteStatement => new Execute(false, "语句无效。");

        /// <summary></summary>
        public static IExecute InvalidExecuteParameters => new Execute(false, "参数无效。");

        /// <summary></summary>
        public static IQuery InvalidQueryConnection => new Query(false, "连接无效。");

        /// <summary></summary>
        public static IQuery InvalidQueryStatement => new Query(false, "语句无效。");

        /// <summary></summary>
        public static IQuery InvalidQueryParameters => new Query(false, "参数无效。");

    }

}
