using Microsoft.VisualStudio.TestTools.UnitTesting;
using MathTasksLibrary; // Подключаем библиотеку

namespace MathTasksLibraryTests
{
    [TestClass]
    public sealed class CalculatorTests
    {
        // |======================================================================================================================|

        // Тест 1: Проверка метода CountVowels - подсчет гласных букв в строке "Hello"
        // Ожидаемый результат: 2 гласные (e, o)
        [TestMethod]
        public void CountVowels_SimpleString_ReturnsCorrectCount()
        {
            // 1. Исходные данные (Arrange)
            Calculator calc = new Calculator();
            string input = "Hello"; // В слове "Hello" 2 гласные: e, o
            int expected = 2;

            // 2. Действие (Act)
            int result = calc.CountVowels(input);

            // 3. Проверка (Assert)
            Assert.AreEqual(expected, result);
        }

        // |======================================================================================================================|

        // Тест 2: Проверка метода Factorial - вычисление факториала числа 5
        // Ожидаемый результат: 120 (5! = 5×4×3×2×1)
        [TestMethod]
        public void Factorial_5_Returns120()
        {
            // Arrange
            Calculator calc = new Calculator();
            int input = 5;
            int expected = 120;

            // Act
            int result = calc.Factorial(input);

            // Assert
            Assert.AreEqual(expected, result);
        }

        // |======================================================================================================================|

        // Тест 3: Проверка метода IsPrime - число 17 является простым
        // Ожидаемый результат: true
        [TestMethod]
        public void IsPrime_17_ReturnsTrue()
        {
            // Arrange
            Calculator calc = new Calculator();
            int input = 17;
            bool expected = true;

            // Act
            bool result = calc.IsPrime(input);

            // Assert
            Assert.IsTrue(result == expected);
            // Или проще: Assert.IsTrue(result);
        }

        // |======================================================================================================================|

        // Тест 4: Проверка метода IsPrime - число 15 НЕ является простым (делится на 3 и 5)
        // Ожидаемый результат: false
        [TestMethod]
        public void IsPrime_15_ReturnsFalse()
        {
            // Arrange
            Calculator calc = new Calculator();
            int input = 15;

            // Act
            bool result = calc.IsPrime(input);

            // Assert
            Assert.IsFalse(result); // Ожидаем, что результат будет ЛОЖЬ
        }

        // |======================================================================================================================|

        // Тест 5: Проверка метода ConvertCelsiusToFahrenheit - перевод 10°C в Фаренгейт
        // Формула: (10 × 1.8) + 32 = 50°F
        // Ожидаемый результат: 50.0 (с погрешностью 0.001)
        [TestMethod]
        public void ConvertCelsiusToFahrenheit_10_Returns50()
        {
            // Arrange
            Calculator calc = new Calculator();
            double input = 10.0;
            double expected = 50.0;

            // Act
            double result = calc.ConvertCelsiusToFahrenheit(input);

            // Assert
            // Третий параметр 0.001 - это допустимая погрешность (delta) для double
            Assert.AreEqual(expected, result, 0.001);
        }

        // |======================================================================================================================|

        // Тест 6: Проверка метода FindMinOfThree - поиск минимума среди 10, 20 и 5
        // Ожидаемый результат: 5
        [TestMethod]
        public void FindMinOfThree_10_20_5_Returns5()
        {
            // Arrange
            Calculator calc = new Calculator();
            int num1 = 10;
            int num2 = 20;
            int num3 = 5;
            int expected = 5;

            // Act
            int result = calc.FindMinOfThree(num1, num2, num3);

            // Assert
            Assert.AreEqual(expected, result);
        }

        // |======================================================================================================================|
    }
}