using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C_4.HashTable
{
    internal class StringEqualityComparer : IEqualityComparer
    {
        public new bool Equals(object? x, object? y)
        {
            string? str01=x as string;
            string? str02=y as string;

            return string.Equals(str01,str02,StringComparison.OrdinalIgnoreCase);



        }

        public int GetHashCode(object obj)
        {

            string? str=obj as string;

            return string.GetHashCode(str,StringComparison.OrdinalIgnoreCase);

        }
    }

}
