using Apewer;
using Apewer.Network;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Apewer.Run
{

    class Extensions
    {

        public Extensions()
        {
            Sub();
        }

        static void Sub()
        {
            var list = new List<IEnumerable<string>>()
            {
                new string[] { "aa", "bb", "c" }.Sub(),
                new string[] { "aa", "bb", "c" }.Sub(-2),
                new string[] { "aa", "bb", "c" }.Sub(-3,2),
                new string[] { "aa", "bb", "c" }.Sub(-2,3),
                new string[] { "aa", "bb", "c" }.Sub(-2,8),
                new string[] { "aa", "bb", "c" }.Sub(1),
                new string[] { "aa", "bb", "c" }.Sub(1,1),
                new string[] { "aa", "bb", "c" }.Sub(1,5),
                new string[] { "aa", "bb", "c" }.Sub(6),
                new string[] { "aa", "bb", "c" }.Sub(6,5),
            };
            foreach (var i in list) Console.WriteLine(TextUtility.Join("|", i));
        }

    }

}
