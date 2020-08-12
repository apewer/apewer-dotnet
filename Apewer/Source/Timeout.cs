using System;

namespace Apewer.Source
{

    /// <summary>超时。</summary>
    [Serializable]
    public struct Timeout
    {

        private int _connect, _query, _execute;

        /// <summary>获取或设置超时。</summary>
        public Timeout(int connect, int query, int execute)
        {
            _connect = connect;
            _query = query;
            _execute = execute;
        }

        /// <summary>连接。</summary>
        public int Connect
        {
            get { return _connect; }
            set { _connect = (value >= 0) ? value : 0; }
        }

        /// <summary>查询。</summary>
        public int Query
        {
            get { return _query; }
            set { _query = (value >= 0) ? value : 0; }
        }

        /// <summary>执行。</summary>
        public int Execute
        {
            get { return _execute; }
            set { _execute = (value >= 0) ? value : 0; }
        }

        /// <summary>默认超时设置：连接 10000、查询 60000，执行 60000。</summary>
        public static Timeout Default { get { return new Timeout(10000, 60000, 60000); } }

    }

}