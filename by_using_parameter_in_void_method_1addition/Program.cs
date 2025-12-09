using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace by_using_parameter_in_void_method_1addition
{
    class Addition
    {
        public void Add( int a,int b)
        {
            int c = a + b;
            Console.WriteLine("The sum of a and b is " + c);
        }
        public void sub(int a, int b)
        {
            int c = a - b;
            Console.WriteLine("the sub of a and b" + c);
        }
        public void mul(int a,int b)
        {
            int c = a * b;
            Console.WriteLine("The mul of a and b" + c);
        }
        public void div(int a, int b)
        {
            int c = a / b;
            Console.WriteLine("The div of a  and bis"+c);
        }
    }
    internal class Program
    {
       
        static void Main(string[] args)
        {
            Addition obj = new Addition();
            obj.Add(100, 50);
            obj.sub(100,50);
            obj.mul(100, 2);
            obj.div( 50,2);

        }
    }
}
