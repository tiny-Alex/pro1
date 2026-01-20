using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите число элементов в массиве: ");
        int n = int.Parse(Console.ReadLine());

        int[] a = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите {i + 1}-й элемент массива: ");
            a[i] = int.Parse(Console.ReadLine());
        }

        int maxNegative = 0; 

        for (int i = 0; i < n; i++)
        {
            if (a[i] < 0) 
            {
                if (maxNegative == 0) 
                {
                    maxNegative = a[i]; 
                }
                else if (a[i] > maxNegative) 
                {
                    maxNegative = a[i]; 
                }
            }
        }

        if (maxNegative < 0) 
        {
            Console.WriteLine("Наибольший отрицательный: " + maxNegative);
        }
        else
        {
            Console.WriteLine("Отрицательных элементов нет");
        }

        Console.ReadKey();
    }
}
