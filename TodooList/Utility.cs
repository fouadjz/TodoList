using System;
using System.Collections.Generic;
using System.Text;

namespace TodooList
{
    public class Utility
    {
        public static void Print(string Message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(Message);
            Console.ResetColor();
        }
    }
}
