class Program
{
    public static void Main()
    {
        int[] arr={6,4,9,6,3,2,7,1,8,9};

        int largest=findLargest(arr);
        int secondLargest=SecondLargest(arr);

        Console.WriteLine("largest:-"+largest);
        Console.WriteLine("secondLargest:-"+secondLargest);
        


    }

    public static int findLargest(int[] arr)
    {
        if(arr.Length==0)
            return -1;
        
        int larg=arr[0];

        for(int i = 0; i < arr.Length; i++)
        {
            if (larg < arr[i])
            {
                larg=arr[i];
            }
        }

        return larg;
    }

    public static int SecondLargest(int[] arr)
    {
        if(arr.Length<2)
            return -1;
        
        int largest=arr[0];
        int secondLargest= arr[0];

        for(int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > largest)
            {
                secondLargest=largest;
                largest=arr[i];
            }else if (arr[i] > secondLargest && arr[i] != largest)
            {
                secondLargest=arr[i];
            }
        }

        return secondLargest;
    }
}