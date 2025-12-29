using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boxing_and_Unboxing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Boxing:It is a process of converting value type to reference type data type.
            //here we are declaring the variable double and assign the data at a time.
            //Syntax:. ToString(); ( dot.tostring)
            //Ex: Value type variablename.tostring ()


            double d = 12345.20;
            string result = d.ToString();

            int a = 100;
            string intresult = a.ToString();
            Console.WriteLine("the value of intresult is:" + intresult);
            Console.WriteLine("the value of result is:" + result);


            //Unboxing:-It is a process of converting reference data type to values type .
            //Syntax:Data type. Parse (reference type varaiblename);

            string s = "20";
            int i = int.Parse(s);
            double dresult = double.Parse(s);


            Console.WriteLine("the value of int is:" + i);
            Console.WriteLine("the value of double is:" + dresult);
            Console.ReadLine();



        }
    }
}
