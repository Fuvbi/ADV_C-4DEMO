using ADV_C_4.Dictionary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C_4.SortedDictionary
{
    internal class EmployeeNameComparer : IComparer<Employee>
    {
        public int Compare(Employee? x, Employee? y)
        {

            if(ReferenceEquals(x, y)) return -1;
            if (x == null || y == null) return 1;
            //هنعكس التريتب

            return string.Compare(y.Name, x.Name, StringComparison.OrdinalIgnoreCase);
        }
    }
}
