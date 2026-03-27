using System.Security.AccessControl;

class Program
{
    public static void Main()
    {
        // StarPattern1();
        // StarPattern2();
        // NumberPattern1();
        // NumberPattern2();
        // StarPattern3();
        NumberPattern3();
    }

    public static void StarPattern1()
    {

        // * * * *
        // * * * *
        // * * * *
        // * * * *

        int n=4;

        for(int i = 0; i < n; i++)
        {
            Console.WriteLine(new string('*',n));
        }
    }

    public static void StarPattern2()
    {
        // *
        // **
        // ***
        // ****

        int n=4;

        for(int i = 1; i <= n; i++)
        {
            Console.WriteLine(new string('*',i));
        }
    }

    public static void NumberPattern1()
    {
        // 1
        // 12
        // 123
        // 1234

        int n=4;

    for (int i = 1; i <= n; i++)
        {
            int row =0;

            for(int j = 1; j <= i; j++)
            {
                 row=(row*10)+j;
               
            }
             Console.WriteLine(row);
        }
    }

    public static void NumberPattern2()
    {
        
        // 1
        // 22
        // 333
        // 4444

        int n=4;

        for(int i = 1; i <= n; i++)
        {
            int row=0;
            for(int j = 1; j <= i; j++)
            {
                row=(row*10)+i;
            }

            Console.WriteLine(row);
        }
    }

    public static void StarPattern3()
    {
        //     *
        //    **
        //   ***
        //  ****

        int n=5;
       

        for (int i = 0; i < n; i++)
        {
            string row="";

            for (int j = 1; j <= n; j++)
            {
                if (j >= n-i)
                {
                    row=row+"*";

                }
                else
                {
                    row=row+" ";
                }
            }
           
            Console.WriteLine(row);
        }
    }

    public static void NumberPattern3()
    {
        
        // 1
        // 10
        // 101
        // 1010
        // 101010

        int n=5;

        for(int i = 1; i < n; i++)
        {
            string row="";
            for(int j = 1; j <= i; j++)
            {
                if (j % 2 == 0)
                {
                    row=row+"0";
                }
                else
                {
                    row=row+"1";
                }
            }

            Console.WriteLine(row);
        }
    }
}