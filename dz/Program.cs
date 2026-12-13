using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static dz.Program;

namespace dz
{
    internal class Program
    {
        abstract public class Coffee
        {
            protected string title;
            protected double price;
            protected ushort standardCalories;
            protected ushort syrup;
            protected ushort espresso;
            public abstract void PrintInfo();
            public abstract void Аdditives(ushort view, ushort count);

        }

        public class Raf : Coffee
        {
            public Raf()
            {
                base.title = "Раф";
                base.price = 349;
                base.standardCalories = 195;
                base.syrup = 0;
                base.espresso = 0;

            }
            public override void PrintInfo()
            {
                if (syrup != 0 && espresso != 0)
                    Console.WriteLine($"Информация о кофе\nНазвание: {title}\nЦена: {price}\nКалорийность: {standardCalories}\nПорций сиропа: {syrup}\nПорций эспрессо: {espresso}");
                if (syrup != 0 && espresso == 0)
                    Console.WriteLine($"Информация о кофе\nНазвание: {title}\nЦена: {price}\nКалорийность: {standardCalories}\nПорций сиропа: {syrup}");
                if (syrup == 0 && espresso != 0)
                    Console.WriteLine($"Информация о кофе\nНазвание: {title}\nЦена: {price}\nКалорийность: {standardCalories}\nПорций эспрессо: {espresso}");
                if (syrup == 0 && espresso == 0)
                    Console.WriteLine($"Информация о кофе\nНазвание: {title}\nЦена: {price}\nКалорийность: {standardCalories}");
            }
            public override void Аdditives(ushort view, ushort count)
            {
                if (view == 1)
                {
                    price += (35 * count);
                    standardCalories += (ushort)(35 * count);
                    syrup += count;
                }
                if (view == 2)
                {
                    price += (60 * count);
                    standardCalories += (ushort)(7 * count);
                    espresso += count;
                }
            }
        }

        public class Latte : Coffee
        {
            public Latte()
            {
                base.title = "Латте";
                base.price = 320;
                base.standardCalories = 150;
                base.syrup = 0;
                base.espresso = 0;

            }
            public override void PrintInfo()
            {
                if (syrup != 0 && espresso != 0)
                    Console.WriteLine($"Информация о кофе\nНазвание: {title}\nЦена: {price}\nКалорийность: {standardCalories}\nПорций сиропа: {syrup}\nПорций эспрессо: {espresso}");
                if (syrup != 0 && espresso == 0)
                    Console.WriteLine($"Информация о кофе\nНазвание: {title}\nЦена: {price}\nКалорийность: {standardCalories}\nПорций сиропа: {syrup}");
                if (syrup == 0 && espresso != 0)
                    Console.WriteLine($"Информация о кофе\nНазвание: {title}\nЦена: {price}\nКалорийность: {standardCalories}\nПорций эспрессо: {espresso}");
                if (syrup == 0 && espresso == 0)
                    Console.WriteLine($"Информация о кофе\nНазвание: {title}\nЦена: {price}\nКалорийность: {standardCalories}");
            }
            public override void Аdditives(ushort view, ushort count)
            {
                if (view == 1)
                {
                    price += (35 * count);
                    standardCalories += (ushort)(35 * count);
                    syrup += count;
                }
                if (view == 2)
                {
                    price += (60 * count);
                    standardCalories += (ushort)(7 * count);
                    espresso += count;
                }
            }
        }
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                ushort countSyrup = 0, countEspresso = 0, answer, additives;
                string answerАdditives;
                Coffee сoffee1 = null;
                Console.WriteLine("Здравствуйте, какое кофе вы хотите?\n1.Раф \n2.Латте");
                answer = UInt16.Parse(Console.ReadLine());
                if (answer == 1)
                {
                    сoffee1 = new Raf();
                }
                if (answer == 2)
                {
                    сoffee1 = new Latte();
                }
                else if (answer >= 3)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("У нас нет такого кофе");
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                }
                Console.WriteLine("Хотите что-то добавить?");
                answerАdditives = Console.ReadLine().ToLower();
                if (answerАdditives == "да")
                {
                    Console.WriteLine("Какую добавку хотите?\n1.Cироп \n2.Эспрессо \n3.Сироп и эспрессо");
                    additives = UInt16.Parse(Console.ReadLine());
                    if (additives == 1)
                    {
                        Console.WriteLine("Сколько порций сиропа?");
                        countSyrup = UInt16.Parse(Console.ReadLine());
                        сoffee1.Аdditives(1, countSyrup);
                    }
                    if (additives == 2)
                    {
                        Console.WriteLine("Сколько порций эспрессо?");
                        countEspresso = UInt16.Parse(Console.ReadLine());
                        сoffee1.Аdditives(2, countEspresso);
                    }
                    if (additives == 3)
                    {
                        Console.WriteLine("Сколько порций сиропа?");
                        countSyrup = UInt16.Parse(Console.ReadLine());
                        сoffee1.Аdditives(1, countSyrup);

                        Console.WriteLine("Сколько порций эспрессо?");
                        countEspresso = UInt16.Parse(Console.ReadLine());
                        сoffee1.Аdditives(2, countEspresso);
                    }
                    Console.WriteLine("\nВаш кофе c добавками");
                    сoffee1.PrintInfo();
                }
                else if (answerАdditives == "нет")
                {
                    Console.WriteLine("\nВаш кофе без добавок");
                    сoffee1.PrintInfo();
                }

                Console.Write("\nХотите купить еще кофе? (Да/Нет): ");
                string exit = Console.ReadLine();
                if (exit.ToLower() == "да") continue;
                else if (exit.ToLower() == "нет")
                {
                    Console.WriteLine("Досвидание");
                    break;
                }
                while (exit.ToLower() != "да" && exit.ToLower() != "нет")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Пожалуйста, введите да или нет: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    exit = Console.ReadLine();
                    if (exit.ToLower() == "нет")
                    {
                        Console.WriteLine("Досвидание");
                        return;
                    }
                }
            }
            Console.ReadKey();
        }
    }
}

