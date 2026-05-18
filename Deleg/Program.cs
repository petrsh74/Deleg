using System;

class Program
{
    static void ShowTime()
    {
        Console.WriteLine("Поточний час: " + DateTime.Now.ToLongTimeString());
    }

    static void ShowDate()
    {
        Console.WriteLine("Поточна дата: " + DateTime.Now.ToLongDateString());
    }

    static void ShowDayOfWeek()
    {
        Console.WriteLine("День тижня: " + DateTime.Now.DayOfWeek);
    }

    static void Client(Action action)
    {
        action();
    }

    static void Main()
    {
        Client(ShowTime);
        Client(ShowDate);
        Client(ShowDayOfWeek);
    }
}
