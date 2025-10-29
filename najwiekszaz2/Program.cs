using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace najwiekszaz2
{
    public class Najwieksza
    {

        public int maxA(int a, int b)
        {

            if (a > b)
            {

                return a;

            }
            else
            {

                return b;

            }

        }

        public int maxB(int a, int b)
        {

            if (a > b)
            {

                return a;

            }

            return b;

        }



        public int maxC(int a, int b)
        {

            return a > b ? a : b;

        }



        public int maxD(int a, int b)
        {

            if (a >= b)
            {

                return a;

            }

            return b;

        }


        public int maxM(int a, int b)
        {
            if (a > b)
            {
                return a;
            }
            else if (b > a)
            {
                return b;
            }
            else
            {
                return a;


            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Najwieksza n = new Najwieksza();

            Console.WriteLine(n.maxA(5, 3));
            Console.WriteLine(n.maxA(2, 8));
            Console.WriteLine(n.maxA(7, 7));
            Console.WriteLine("--------");
            Console.WriteLine(n.maxB(2, 8));
            Console.WriteLine(n.maxB(5, 3));
            Console.WriteLine(n.maxB(7, 7));
            Console.WriteLine("--------");
            Console.WriteLine(n.maxC(7, 7));
            Console.WriteLine(n.maxC(5, 3));
            Console.WriteLine(n.maxC(2, 8));
            Console.WriteLine("--------");
            Console.WriteLine(n.maxD(5, 3));
            Console.WriteLine(n.maxD(2, 8));
            Console.WriteLine(n.maxD(7, 7));
            Console.WriteLine("--------");

            Console.WriteLine(n.maxM(5, 3));
            Console.WriteLine(n.maxM(3, 10));
            Console.WriteLine(n.maxM(7, 7));
            Console.WriteLine("--------");

        }
    }
}
