using System;
using System.Collections.Generic;
public class Stack<T>
{
    private List<T> items = new List<T>();
    public void Push(T item)
    {
        items.Add(item);
    }
    public T Pop()
    {
        if (items.Count == 0)
            throw new InvalidOperationException("Стек порожній");

        T value = items[items.Count - 1];
        items.RemoveAt(items.Count - 1);
        return value;
    }
    public T Peek()
    {
        if (items.Count == 0)
            throw new InvalidOperationException("Стек порожній");

        return items[items.Count - 1];
    }
}
public static class ArrayUtils
{
    public static T FindMax<T>(T[] array) where T : IComparable<T>
    {
        if (array == null || array.Length == 0)
            throw new ArgumentException("Масив порожній");

        T max = array[0];

        for (int i = 1; i < array.Length; i++)
        {
            if (array[i].CompareTo(max) > 0)
            {
                max = array[i];
            }
        }

        return max;
    }
}

class Program
{
    static void Main()
    {
        
        Stack<int> stack = new Stack<int>();
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        Console.WriteLine("Верхній елемент стеку: " + stack.Peek());
        Console.WriteLine("Видалений елемент: " + stack.Pop());

       
        int[] numbers = { 3, 7, 2, 9, 5 };
        Console.WriteLine("Максимальне число: " + ArrayUtils.FindMax(numbers));
        Console.ReadKey();
    }
}


