using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop3
{
    public class Employee
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public Gender Gender { get; set; }
        public SecurityLevel Security { get; set; }
        public double Salary { get; set; }
        public HireDate HireDate { get; set; }

        public Employee(int id, string name, Gender gender, SecurityLevel security, double salary, HireDate hireDate)
        {
            ID = id;
            Name = name;
            Gender = gender;
            Security = security;
            Salary = salary >= 0 ? salary : throw new ArgumentException("Salary cannot be negative");
            HireDate = hireDate;
        }

        public override string ToString()
        {
            return $"ID: {ID}, Name: {Name}, Gender: {Gender}, Security: {Security}, Salary: {string.Format(CultureInfo.CurrentCulture, "{0:C}", Salary)}, Hire Date: {HireDate}";
        }
    }

}
