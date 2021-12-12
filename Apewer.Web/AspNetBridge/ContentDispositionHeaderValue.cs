using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer.AspNetBridge
{

    /// <summary></summary>
    public class ContentDispositionHeaderValue
    {

        /// <summary></summary>
        public string FileName { get; set; }

        /// <summary></summary>
        public ContentDispositionHeaderValue(string dispositionType) => FileName = dispositionType;

    }

}
