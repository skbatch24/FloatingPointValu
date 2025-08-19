using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FloatingPointValu
{
    /*
     * Floating point data types: 
     * we have 3 data types under floating point.
     * 1)float: float 
     * precesion value is considered and it should post fix with "f"
     * 2)double:
     * 3)decimal:
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            float a = 200.22f;
            Console.WriteLine(a);
            Console.WriteLine("min value of float is {0}",float.MinValue);
            Console.WriteLine("max value of float is {0}",float.MaxValue);
            Console.WriteLine("size of float is {0} bytes",sizeof(float));
            Console.WriteLine("base type of float is  {0}",a.GetType());

            double b = 200;
            Console.WriteLine(b);
            Console.WriteLine("min value of double is {0}",double.MinValue);
            Console.WriteLine("max value of double is  {0}",double.MaxValue);
            Console.WriteLine("size of double is {0} bytes",sizeof (double));
            Console.WriteLine("base type of double is  {0}", b.GetType());

            decimal c = 200.22m;
            Console.WriteLine(c);
            Console.WriteLine("min value of decimal is {0}",decimal.MinValue);
            Console.WriteLine("max value of decimal is {0}",decimal.MaxValue);
            Console.WriteLine("size of decimal is {0} bytes",sizeof(decimal));
            Console.WriteLine("base type of decimal is {0}",c.GetType());

        }
    }
}
