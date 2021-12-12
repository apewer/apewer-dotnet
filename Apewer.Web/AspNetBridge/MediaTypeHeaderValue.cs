using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer.AspNetBridge
{

    /// <summary></summary>
    public class MediaTypeHeaderValue
    {

        /// <summary></summary>
        public string MediaType { get; set; }

        /// <summary></summary>
        public MediaTypeHeaderValue(string mediaType) => MediaType = mediaType;

    }

}
