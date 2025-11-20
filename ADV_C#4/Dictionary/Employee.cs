using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C_4.Dictionary
{
    internal class Employee :IComparable<Employee>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public Employee(int id, string name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;

        }

        public override string ToString()
        {
            return $"Id={Id} , Name={Name}, Salary= {Salary}";
        }

        public override bool Equals(object? obj)
        {
            return obj is Employee emp &&
                Id == emp.Id && Name == emp.Name && Salary == emp.Salary;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Salary);
        }

        public int CompareTo(Employee? other)
        {

            if (other == null) return 0;
            return Id.CompareTo(other.Id);
        }
    }
}
