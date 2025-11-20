using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C_4.SortedDictionary
{
    internal class StringDecComparer : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {

            if (x == null && y == null) return 0;
            //علشان اعكس الترتيب
            return string.Compare(y, x);

        }
    }
}
