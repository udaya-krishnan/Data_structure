class Program
{
    public static void Main()
    {
        // StarPattern1();
        StarPattern2();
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
}