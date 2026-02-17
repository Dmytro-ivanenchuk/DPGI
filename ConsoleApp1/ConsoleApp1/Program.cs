using System;

namespace Lab1_Git
{
    /// <summary>
    /// Клас для виведення привітання
    /// </summary>
    public class Hello
    {
        /// <summary>
        /// Виводить привітання
        /// </summary>
        public static void SayHello()
        {
            Console.WriteLine("Hello from Hello class!");
        }
    }

    /// <summary>
    /// Головний клас програми
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Точка входу в програму
        /// </summary>
        /// <param name="args">Аргументи командного рядка</param>
        static void Main(string[] args)
        {
            Hello.SayHello();
        }
    }
}