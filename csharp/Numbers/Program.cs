// Write a function that return count of digits in a number

using System.Globalization;

class Program
{
    public static void Main()
    {

        int num=23242340;
        Console.WriteLine(CountDigit(num));
        Console.WriteLine(IsPalidrome(num));
        Console.WriteLine(ReverseInt(num));
        
    }

    static int CountDigit(int num)
    {
        if (num == 0)
        {
            return 1;
        }

        num=Math.Abs(num);
        int count=0;

        while (num > 0)
        {
            num=num/10;
            count++;
        }

        return count;
    }


    static bool IsPalidrome(int num)
    {
        if (num < 0)
        {
            return false;
        }

        int numCopy=num;
        int rev=0;
        int rem=0;

        while (num > 0)
        {
            rem=num%10;
            rev=(rev*10)+rem;
            num=num/10;

        }

        return numCopy==rev;
    }


    static int ReverseInt(int num)
    {
        int rem=0;
        int rev=0;
        bool negative=false;
        if (num < 0)
        {
            num=Math.Abs(num);
            negative=true;

        }

        while (num > 0)
        {
            rem=num%10;
            rev=(rev*10)+rem;
            num=num/10;
        }

        return negative?-rev:rev;

    }
}