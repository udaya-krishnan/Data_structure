class Program
{
    public static void Main()
    {
        int[] arr={6,6,5,5,4,4,4,2,2,1,1,0,0};

        int largest=findLargest(arr);
        int secondLargest=SecondLargest(arr);
        int unique=RemoveDuplicate(arr);

        Console.WriteLine("largest:-"+largest);
        Console.WriteLine("secondLargest:-"+secondLargest);
        Console.WriteLine("unique:-"+unique);
        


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



    public static int RemoveDuplicate(int[] arr)
    {
        if (arr.Length == 0)
        {
            return 0;       
         }

         int x=0;

         for (int i = 1; i < arr.Length; i++)
        {
            if (arr[x] != arr[i])
            {
                arr[x+1]=arr[i];
                x++;

            }
        }

        return x+1;
    }


    public static int RemoveElement(int[] arr,int val)
    {
        int x=0;
        for(int i=0; i < arr.Length; i++)
        {
            if (arr[i] != val)
            {
                arr[x]=arr[i];
                x=x+1;
            }
        }
        return x;
    }
}