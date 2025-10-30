using System;

namespace Apewer.Source
{

    /// <summary>正在执行的 SQL 语句。</summary>
    [Serializable]
    public sealed class ExecutingStatement
    {

        /// <summary></summary>
        public long Session { get; set; }

        /// <summary></summary>
        public string Status { get; set; }

        /// <summary></summary>
        public long CpuTime { get; set; }

        /// <summary></summary>
        public long LogicalReads { get; set; }

        /// <summary></summary>
        public long Reads { get; set; }

        /// <summary></summary>
        public long Writes { get; set; }

        /// <summary></summary>
        public double ElapsedTime { get; set; }

        /// <summary></summary>
        public string StatementText { get; set; }

        /// <summary></summary>
        public string LoginName { get; set; }

        /// <summary></summary>
        public string HostName { get; set; }

        /// <summary></summary>
        public DateTime LoginTime { get; set; }

        /// <summary></summary>
        public long OpenTransactionCount { get; set; }

    }

}
