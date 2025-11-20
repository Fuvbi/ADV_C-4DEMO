using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C_4.HashSet
{
    internal class CarCodeModelCpmparer : IEqualityComparer<Car>
    {
       

        public bool Equals(Car? x, Car? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if(x == null || y == null) return false;
            return x.Code == y.Code && x.Name == y.Name;

        }

        public int GetHashCode([DisallowNull] Car obj)
        {

            return HashCode.Combine(obj.Code, obj.Name);

        }
    }
}
