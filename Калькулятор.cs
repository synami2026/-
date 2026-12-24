using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO.Pipelines;

namespace калькулятор
{
   class Program
{
    static void Main()
    {
        Console.WriteLine("Введите первое число: ");
        int user_input1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите второе число: ");
        int user_input2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите действие(+ - * /): ");
        string action = Console.ReadLine() ?? "Неизвестный символ";
        int result = 0;

        switch (action)
            {
                case "+":
                    sum();
                    break;
                case "-":
                    sub();
                    break;
                case "*":
                    mul();
                    break;
                case "/":
                    div();
                    break;
                default:
                    Console.WriteLine("Неизвестная операция!");
                    return;
            }
        Console.WriteLine("Ответ: " + result);

        // Объявление функции прямо внутри Main (слово static тут не нужно)
        void sum()
        {
            result = user_input1 + user_input2;
        }
        void sub()
        {
            result = user_input1 - user_input2;
        }
        void mul()
        {
            result = user_input1 * user_input2;
        }
        void div()
        {
            if (user_input2 != 0)
            {
                result = user_input1 / user_input2;                  
            }
            else
            {
                Console.WriteLine("Нельзя делить на 0");               
            }
        }
    
            
}
}
}

