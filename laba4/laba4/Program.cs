using System;
using System.Text;
using Lab4.Cli;

namespace Lab4.App
{
    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            new ConsoleMenu(Console.In, Console.Out).Run();
        }
    }
}