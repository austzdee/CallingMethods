using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallingMethods
{
    internal class MathMethods
    {
        // create three methods, each of which will take one integer parameter in and return an integer.

        public static int MethodA(int x)
        {
            return x + 100;
        }
        public static int MethodB(int x)
        {
            return x * 2;
        }
        public static int MethodC(int x)
        {
            return x - 3;
        }
        public static int MethodD(int x) {
            if (x == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
                
            }

            return x / x;
        }
    }
}
