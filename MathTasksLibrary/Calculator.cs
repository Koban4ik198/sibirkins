using System;


namespace MathTasksLibrary

{
    public class Calculator
    {
        // |======================================================================================================================|

        // Метод 1: Подсчет гласных букв в строке
        public int CountVowels(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            string vowels = "aeiouyAEIOUYаеёиоуыэюяАЕЁИОУЫЭЮЯ";
            int count = 0;

            foreach (char c in text)
            {
                if (vowels.Contains(c))
                {
                    count++;
                }
            }
            return count;
        }

        // |======================================================================================================================|

        // Метод 2: Вычисление факториала
        public int Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentException("Число должно быть неотрицательным");

            if (n == 0 || n == 1)
                return 1;

            int result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        // |======================================================================================================================|

        // Метод 3: Проверка на простое число
        public bool IsPrime(int number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (int i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }

        // |======================================================================================================================|

        // Метод 4: Перевод температуры из Цельсия в Фаренгейт
        public double ConvertCelsiusToFahrenheit(double celsius)
        {
            return celsius * 1.8 + 32;
        }

        // |======================================================================================================================|

        // Метод 5: Нахождение минимального из трех чисел
        public int FindMinOfThree(int a, int b, int c)
        {
            int min = a;

            if (b < min)
                min = b;

            if (c < min)
                min = c;

            return min;
        }

        // |======================================================================================================================|
    }
}
