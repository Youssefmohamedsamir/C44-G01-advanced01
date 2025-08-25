using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Example02
{
    internal struct Employee :IEquatable<Employee>
    {
       
        public int Id { get; set; }
        public string? Name { get; set; }

        public int Salary { get; set; }


        public Employee(int id, string name, int salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }

        public override string? ToString()
        {
            return $"Id = {Id} , Name = {Name} , Salary = {Salary}";
        }


        #region Operators OverLoading

        public static bool operator == (Employee E1, Employee E2)
        {
            return E1.Equals(E2);
            //Equals Inherited From ValueType (struct) To Compare Instance State
            //Equals Of Object By Default Compare References
        }

        public static bool operator != (Employee E1, Employee E2)
        {
            return !E1.Equals(E2);
        }

        public override bool Equals(object? obj)
        {
            Employee? employee = (Employee?)obj; // Explicit Casting
                                                 //Unsafe Casting
            if (employee is null)
            {
                return false;
            }
            else
            {
                return this.Id == employee?.Id && this.Name.Equals(employee?.Name) && this.Salary == employee?.Salary;
            }

            #region is Operator
            // Is Operator => For Check and Casing [Optional With Pattern Matching] Obj 
            // True => Obj is Employee Or Type Inherit From Employee[Casting Using Pattern Matching]
            // False => obj is Not an Employee

            //if (obj is Employee employee)
            //{
            //    return Id == employee.Id && Name == employee.Name && Salary == employee.Salary;
            //}
            //else
            //{
            //    return false;
            //}


            #endregion

            #region As Operator
            //Employee? employee = obj as Employee;

            //if (employee is not null)
            //{
            //    return Id == employee.Id && Name == employee.Name && Salary == employee.Salary;
            //}
            //else
            //{
            //    return false;
            //}






            #endregion



        }

        override public int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Salary);// helper Method [C# 7 , .NetCore 2]



        }

        public bool Equals(Employee other)
        {
            
        }







        #endregion

    }
}
