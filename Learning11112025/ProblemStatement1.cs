using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Learning11112025
{
    public class ProblemStatement1
    {
        public static bool ArithmeticCheckWithAssignmentLogic(int a,int b,int c,int d)
        {
            a = a * b + c;

            if (a % d == 0 & a > b & a > c)
                return true;
            return false;
        }

        public static int ExtractDigitFromNumber(int n)
        {
            char[] _c = n.ToString().ToCharArray();

            string _newString =   _c[_c.Length - 1].ToString() + _c[0].ToString();

            int _reverseNum =  Convert.ToInt32(_newString);

            return _reverseNum;
        }

        public static string ConvertSecondToHoursMinutesSecond(int totalSeconds)
        {
            //// Create a TimeSpan object from the total seconds
            //TimeSpan timeSpan = TimeSpan.FromSeconds(totalSeconds);

            //// Extract hours, minutes, and seconds
            //int hours = timeSpan.Hours;
            //int minutes = timeSpan.Minutes;
            //int seconds = timeSpan.Seconds;

            //// Display the result in HH:MM:SS format
            //Console.WriteLine($"Total seconds: {totalSeconds}");
            //Console.WriteLine($"Converted time: {hours:D2}:{minutes:D2}:{seconds:D2}");

            //return timeSpan.ToString(@"hh\:mm\:ss");

            totalSeconds = totalSeconds % (24 * 3600);
            int hour = totalSeconds / 3600;

            totalSeconds %= 3600;
            int minutes = totalSeconds / 60;

            totalSeconds %= 60;
            int seconds = totalSeconds;


            return $"{hour:D2}:{minutes:D2}:{seconds:D2}";

        }

        public int CalculateAvgSpeed(int speed1, int time1, int speed2, int time2)
        {
            int total_distance = speed1 * time1 + speed2 * time2;
            int total_time = time1 + time2;

            decimal avg_speed_d = total_distance / total_time;

            int avg_speed =  Convert.ToInt32(Math.Round(avg_speed_d));

            return avg_speed;
        }

        public static string Get100s50s10sRemainingRupeesFromGivenAmount(int amount)
        {
            int hundreds = amount / 100;
            amount %= 100;
            int fifties = amount / 50;
            amount %= 50;
            int tens = amount / 10;
            amount %= 10;
            return $"100s: {hundreds}, 50s: {fifties}, 10s: {tens}, Remaining Rupees: {amount}";
        }

        public static void PrintFizzBuzzForSequence(int n)
        {
            for(int i = 1;i<= n;i++)
            {
                if(i %3 == 0 && i%4 == 0)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else if(i % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (i % 4 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                 
                    Console.WriteLine(i);
                }
            }
        }

        public static void SecurityCheckPointAccessDecision(int age, int clearance)
        {
            if(age >= 18 && clearance >= 3)
            {
                Console.WriteLine("Access Granted");
            }
            else if ((age > 16 && age < 18) && (clearance == 5))
            {
                Console.WriteLine("Manual Verification Required");
            }
            else
            {
                Console.WriteLine("Access Denied");
            }
        }

        public static void DetermineEligibilityForDiscount(int age, string member)
        {
            if (age < 18 && age > 60)
            {
                if (member == "Y")
                {
                    Console.WriteLine("discount is 20%");
                }
                else
                {
                    Console.WriteLine("discount is 10%");
                }
            }
            else if(age >= 18 && age <=60)
            {
                if (member == "Y")
                {
                    Console.WriteLine("discount is 5%");
                }
                else
                {
                    Console.WriteLine("no discount");
                }
            }
            else
            {
                Console.WriteLine("no discount");
            }
        }

        public static int LibraryFineCalculator(int days)
        {
            if( days < 7)
            {
                return 0;
            }
            else if(days < 15)
            {
                return (days - 7) * 2;
            }
            else if (days >= 8 && days <= 15)
            {
                return (15 - 7) * 2 + (days - 15) * 5;
            }

            return 0;
        }

        public static void createPryamid(int n)
        {
            int num = 1;

            for(int i = 1; i<= n; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(num + " ");
                    num++;
                }
                Console.WriteLine();
            }
        }

        public static string checkNumberIsPalindrome(int n)
        {
            string str = n.ToString();
            char[] charArray = str.ToCharArray();
            Array.Reverse(charArray);
            string reversedStr = new string(charArray);
            if (str == reversedStr)
                return "Palindrome";
            else
                return "Not a Palindrome";
        }

        public static int CountOfOccuranceOfDigitInNumber(int n , int d)
        {
            string _str_number = n.ToString();
            string _str_digit = d.ToString();
            int count = 0;
            for(int i = 0;i<= _str_number.Length - 1;i++ )
            {
                if(_str_number[i].ToString() == _str_digit)
                {
                    count++;
                }
            }

            return count;
        }

        public static string PassOrFailEvaluation(int section1 ,int section2, int section3)
        {
            if(section1 >= 30 && section2 >= 30 && section3 >= 30)
            {
                return "Pass";
            }
            else
            {
                return "Fail";
            }
        }

        public static void PerfectSequaresUpToN(int n)
        {
            for(int i = 1; i * i <= n;i++)
            {
                Console.WriteLine(i * i);
            }
        }

        public static int SumOfDigitsThroughRecursion(int n)
        {
            if (n == 0)
                return 0;

            return (n % 10) + SumOfDigitsThroughRecursion(n / 10);
            

        }

        public static bool CheckArmstrongNumber(int n)
        {
            int sum = 0;
            int originalNumber = n;
            while ( n > 0)
            {
                int digit = n % 10;
                sum += digit * digit * digit;
                n = n / 10;
            }
            if(originalNumber == n)
                return true;
            return false;
        }

        public static int RecursiveDigitProduct(int n)
        {
            if( n  == 0)
            {
                return 1;
            }
            return (n % 10) * RecursiveDigitProduct(n / 10);
        }


        public static void PrintMatrix3X3(int n)
        {
            for(int i= 1;i<= n;i++)
            {
                for(int j = 1;j<= n;j++)
                {
                    if (i == j)
                    {
                        Console.Write("1 ");
                    }
                    else
                    {
                        Console.Write("0 ");
                    }
                }
                Console.WriteLine();
            }
        }

        public static bool checkPerfectNumberOrNot(int n)
        {
            int sum = 0;
            for(int i = 1; i<=n/2;i++)
            {
                if (n % i == 0)
                {
                    sum += i;
                }
            }

            if(sum == n)
                return true;
            return false;
        }
    }
}
