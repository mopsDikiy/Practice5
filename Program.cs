using System;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        string[] input = Console.ReadLine().Split();
        for (int i = 0; i < n; i++)
            arr[i] = int.Parse(input[i]);
        int min = arr[0];
        int max = arr[0];
        for (int i = 1; i < n; i++)
        {
            if (arr[i] < min) min = arr[i];
            if (arr[i] > max) max = arr[i];
        }
        for (int x = min + 1; x < max; x++)
        {
            bool found = false;
            for (int i = 0; i < n; i++)
            {
                if (arr[i] == x)
                {
                    found = true;
                    break;
                }
            }
            if (!found)
                Console.Write(x + " ");
        }
    }
}