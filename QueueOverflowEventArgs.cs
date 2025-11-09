using System;

public class QueueOverflowEventArgs : EventArgs
{
    public char Item { get; }
    public int Capacity { get; }

    public QueueOverflowEventArgs(char item, int capacity)
    {
        Item = item;
        Capacity = capacity;
    }
}