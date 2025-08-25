using Demo.Example01;
using Demo.Example02;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Example01 Swap

            //int A = 10;
            //int B = 20;

            //Console.WriteLine($"A => {A}");//10
            //Console.WriteLine($"B => {B}");//20

            //Console.WriteLine("After Swaping");

            //Helper.Swap(ref A ,ref B);

            //Console.WriteLine($"A => {A}");//20
            //Console.WriteLine($"B => {B}");//10

            //decimal M = 2.10m; decimal L = 3.15m;

            //Console.WriteLine($"M => {M}");
            //Console.WriteLine($"L => {L}");

            //Console.WriteLine("After Swaping");

            //Helper.Swap(ref M , ref L);

            //Console.WriteLine($"M => {M}");
            //Console.WriteLine($"L => {L}");

            //Point P1 = new Point(10, 20);

            //Point P2 = new Point(30, 40);

            //Console.WriteLine($"Point 1 = {P1}");
            //Console.WriteLine($"Point 2 = {P2}");

            //Console.WriteLine("After Swaping");

            //Helper.Swap(ref P1 , ref P2);

            //Console.WriteLine($"Point 1 = {P1}");
            //Console.WriteLine($"Point 2 = {P2}");

            #endregion


            #region Example02 Linear Search

            //int[] Numbers = { 1, 2, 3, 8, 4, 5, 7, 9 };
            //int Value = 8;

            //int Index = Helper.LinerSearch(Numbers, Value);
            //Console.WriteLine($"Index of {Value} is {Index}");

            //Point[] points =
            //    {
            //    new Point(10,20),
            //    new Point(30,40),
            //    new Point(50,60)
            //    };

            //Point P = new Point(30, 40);

            //int index = Helper<Point>.LinerSearch(points, P);
            //Console.WriteLine($"Index Of Point is {index} and Value is {P}");

            //Employee Employee01 = new Employee(10, "Youssef", 6000);
            //Employee Employee02 = new Employee(20, "Aliaa", 2000);
            //// Employee is Over Loaded The == And != Operators
            //if (Employee01.Equals(Employee02))//As Employee Is A Reference Type The == Operator Will Compare The instance State
            //{
            //    Console.WriteLine("Emp01 == Emp02");
            //}
            //else
            //{
            //    Console.WriteLine("Emp01 != Emp02");
            //}







            #endregion


            #region Equality and GetHash Code

            //Employee Employee01 = new Employee(10, "Youssef", 6000);
            //Employee Employee02 = new Employee(70, "Mona", 8000);

            //string Message = Employee01.Equals(Employee02) ? "Equal" : "Not Equal";
            //string Message = Employee01 == Employee02 ? "Equal" : "Not Equal"; // Compare Referances 
            //Console.WriteLine($"Message is {Message}");
            //Console.WriteLine($" Emp 01 HashCode => {Employee01.GetHashCode()}");
            //Console.WriteLine($" Emp 02 HashCode => {Employee02.GetHashCode()}");

            //HashSet<Employee> employees = new HashSet<Employee>();

            //Employee Employee01 = new Employee(10, "Youssef", 6000);
            //Employee Employee02 = new Employee(70, "Mona", 8000);

            //employees.Add(Employee01);

            //Console.WriteLine(Employee01.Equals(Employee02));//True
            //Console.WriteLine(employees.Contains(Employee02));//False






            #endregion

            #region IS And AS
            //// It is Type-Testing Operators and cast expression - is , as , Typeof and Casts
            //Employee Employee01 = new Employee(10, "Youssef", 6000);
            //Employee Employee02 = new Employee(70, "Mona", 8000);

            //Console.WriteLine(Employee01.Equals(Employee02));
            #endregion

        }
    }
}
