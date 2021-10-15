using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer.Source
{

    /// <summary>枚举的 SQL Server 源。</summary>
    public class SqlServerSource
    {

        /// <summary></summary>
        public string ServerName { get; set; }

        /// <summary></summary>
        public string InstanceName { get; set; }

        /// <summary></summary>
        public string IsClustered { get; set; }

        /// <summary></summary>
        public string Version { get; set; }

    }

}
