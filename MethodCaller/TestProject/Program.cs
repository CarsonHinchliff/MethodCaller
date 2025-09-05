using System;
using m = MethodCaller;

namespace TestProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            m.MethodCaller.CallStaticMethod(typeof(Console), "WriteLine", new[] { " hello ", " abc " });
        }
    }
}
