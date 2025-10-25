using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegados1
{
    public class Exercise
    {
        //ejercicio 1 
        //public delegate bool ValidarNumero(int x);

        //public static bool MayorACero(int x)
        //{
        //    if (x > 0)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}
        //static void Main(string[] args)
        //{
        //    ValidarNumero validate = new ValidarNumero(MayorACero);
        //    Console.WriteLine(validate(-2));
        //}

        
        //ejercicio 2 
        
        public delegate void ValidarNumero(int x);

        public static void MayorACero(int a)
        {
            Console.WriteLine(a > 0);
        }

        public static void EsPar(int x)
        {
            Console.WriteLine(x % 2 == 0);
        }
        static void Main(string[] args)
        {
            ValidarNumero validate = new ValidarNumero(MayorACero);
            validate += new ValidarNumero(EsPar);
            validate(3);
        }
    }
}
