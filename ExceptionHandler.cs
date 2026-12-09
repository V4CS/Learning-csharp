// Обработчик исключений с бесконечным циклом и выходом только по команде
// Exception handler with an infinite loop that exits only on command

using System;

namespace V4CS
{
    class ExceptionHandler
    {
        static void Main()
        {
            bool cycle = true;

            Console.Write("Введи команду если нету, то просто нажми [enter]: ");
            string exit = Console.ReadLine();

            while(cycle)
            {
                try
                {
                    if(exit == "exit" || exit == "stop" || exit == "close" || exit == "стоп" || exit == "остановить")
                    {
                        Console.WriteLine("Остановка программы...");
                        cycle = false;
                    }
                    else
                    {
                        Console.Write("Введи первое число: ");
                        double a = double.Parse(Console.ReadLine());

                        Console.Write("Введи второе число: ");
                        double b = double.Parse(Console.ReadLine());

                        double result = a / b;
                        Console.WriteLine("Ответ: " + result);

                        Console.Write("Введи команду если нету, то просто нажми [enter]: ");
                        exit = Console.ReadLine();
                    }
                }
                catch(DivideByZeroException)
                {
                    Console.WriteLine($"На 0 делить нельзя!");
                }
                catch(FormatException)
                {
                    Console.WriteLine("Делить можно только цифры!");
                }
                catch(OverflowException)
                {
                    Console.WriteLine("Число слишком большое!");
                }
            }
        }
    }
}
