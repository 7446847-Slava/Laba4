using System;

public delegate void SortDelegate(char[] array);

public class PartOne
{
    public static void Run()
    {
        Console.WriteLine("--- Делегат і Лямбда ---");
        char[] chars = { 'b', 'z', 'a', 'f', 'c' };

        Console.WriteLine("Початковий масив: " + new string(chars));

        SortDelegate anonymousSorter = delegate(char[] arr)
        {
            Array.Sort(arr);
            Array.Reverse(arr);
        };
        
        anonymousSorter(chars);
        Console.WriteLine("Після анонімного сортування: " + new string(chars));

        char[] chars2 = { 'n', 'k', 'y', 'o', 'i' };
        Console.WriteLine("\nПочатковий масив 2: " + new string(chars2));

        SortDelegate lambdaSorter = (arr) =>
        {
            Array.Sort(arr, (x, y) => y.CompareTo(x));
        };

        lambdaSorter(chars2);
        Console.WriteLine("Після лямбда-сортування: " + new string(chars2));
    }
}