using System;
using System.Collections.Generic;

public class LimitedQueue
{
    private readonly Queue<char> _queue = new Queue<char>();
    private readonly int _capacity;

    public event EventHandler<QueueOverflowEventArgs> Overflow;

    public LimitedQueue(int capacity)
    {
        _capacity = capacity;
    }

    public void Enqueue(char item)
    {
        if (_queue.Count >= _capacity)
        {
            OnOverflow(new QueueOverflowEventArgs(item, _capacity));
        }
        else
        {
            _queue.Enqueue(item);
            Console.WriteLine($"Додано елемент: '{item}' (Розмір черги: {_queue.Count}/{_capacity})");
        }
    }

    public char Dequeue()
    {
        if (_queue.Count == 0)
        {
            Console.WriteLine("Черга порожня.");
            return '\0';
        }
        return _queue.Dequeue();
    }

    protected virtual void OnOverflow(QueueOverflowEventArgs e)
    {
        Overflow?.Invoke(this, e);
    }
}