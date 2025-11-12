using ExtensionLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning11112025
{
    public static class Extension_Method
    {
        public static void Test3(this Class1 c1)
        {
            Console.WriteLine("Method three ");
        }
        public static void Test4(this Class1 c1)
        {
            Console.WriteLine("Method four ");
        }
    }

    public static class ClsWordCountExtension
    {
        public static int WordCount(this string str)
        {
            string[] _str = str.Split(' ');

            int _wordCount = 0;

            foreach(string _word in _str)
            {
                _wordCount += _word.Length;
            }

            return _wordCount;
        }
    }

    public static class StringExtensions
    {
        public static string ToStringCaptalize(this string str)
        {
            return str.ToUpper();
        }
    }
}
