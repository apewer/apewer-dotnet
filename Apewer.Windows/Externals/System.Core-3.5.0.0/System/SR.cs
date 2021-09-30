using System;
using System.Collections.Generic;
using System.Text;

namespace System
{

    class SR
    {

        public static string GetString(string name) => name ?? "";

        public static string GetString(string name, params object[] args) => name ?? "";

    }

}
