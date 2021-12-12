using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Apewer.AspNetBridge
{

    /// <summary></summary>
    public class StreamContent : HttpContent
    {

        /// <summary></summary>
        public StreamContent(Stream stream) => Stream = stream;

    }

}
