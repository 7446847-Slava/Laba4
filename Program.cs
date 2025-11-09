using System;

public class Program
{
    public static void Main(string[] args)
    {
        PartOne.Run();
        
        Console.WriteLine("\n--- Події та Обробники ---");

        LimitedQueue myQueue = new LimitedQueue(3);

        myQueue.Overflow += HandleQueueOverflow;

        myQueue.Enqueue('a');
        myQueue.Enqueue('b');
        myQueue.Enqueue('c');

        Console.WriteLine("--- Спроба переповнити чергу ---");
        
        myQueue.Enqueue('d'); 
        
        myQueue.Enqueue('e');
    }

    private static void HandleQueueOverflow(object sender, QueueOverflowEventArgs e)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"ПОДІЯ: ПЕРЕПОВНЕННЯ ЧЕРГИ!");
        Console.WriteLine($"  > Не вдалося додати елемент: '{e.Item}'");
        Console.WriteLine($"  > Максимальна ємність: {e.Capacity}");
        
        if (sender is LimitedQueue)
        {
            Console.WriteLine($"  > Ініціатор: {sender.GetType().Name}");
        }
        Console.ResetColor();
    }
}