using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning11112025
{
    public class Recursive_Function
    {
        public static int factorial(int n)
        {
            if( n == 0)
                return 1;

            return n * factorial(n - 1);

        }
    }
}
