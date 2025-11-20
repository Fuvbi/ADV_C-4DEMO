using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C_4.HashSet
{
    internal class Car:IEquatable<Car>,IComparable<Car>
    {

        public int Code { get; set; }
        public string Name { get; set; }
        public decimal Speed { get; set; }

        public Car(int code, string name, decimal speed)
        {
            this.Code = code;
            this.Name = name;
            this.Speed = speed;

        }
        public override string ToString()
        {
            return $"Code={Code}, Name={Name}, Speed={Speed}";
        }

        

        public bool Equals(Car? other)
        {
            if(ReferenceEquals(this, other)) return true;
            if(other == null) return false;
            return Code==other.Code && Name==other.Name && Speed==other.Speed;

        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Code, Name, Speed);
        }

        public int CompareTo(Car? other)
        {
            if(ReferenceEquals(this, other)) return 0;
            if(other == null) return 1;
            return Code.CompareTo(other.Code);
        }
    }
}
