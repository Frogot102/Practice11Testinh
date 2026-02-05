using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice11Testing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Калькулятор среднего арифметического положительных элементов ===\n");

            bool continueTesting = true;
            while (continueTesting)
            {
                // 1. Ввод массива чисел
                double[] numbers = InputArray();

                // 2. Ввод ожидаемого результата для теста
                Console.Write("\nВведите ожидаемое значение среднего арифметического (для теста): ");
                double expectedMean = double.Parse(Console.ReadLine());

                // 3. Ввод погрешности
                Console.Write("Введите допустимую погрешность (например, 0.001): ");
                double tolerance = double.Parse(Console.ReadLine());

                // 4. Вычисление результата
                try
                {
                    double actualMean = CalculateMeanPositive(numbers);

                    // 5. Проверка теста
                    bool testPassed = Math.Abs(actualMean - expectedMean) <= tolerance;

                    // 6. Вывод результатов
                    Console.WriteLine("\n=== РЕЗУЛЬТАТЫ ТЕСТИРОВАНИЯ ===");
                    Console.WriteLine($"Входной массив: [{string.Join(", ", numbers)}]");
                    Console.WriteLine($"Положительные элементы: [{string.Join(", ", numbers.Where(n => n > 0))}]");
                    Console.WriteLine($"Количество положительных элементов: {numbers.Count(n => n > 0)}");
                    Console.WriteLine($"Фактическое среднее арифметическое: {actualMean:F6}");
                    Console.WriteLine($"Ожидаемое значение: {expectedMean:F6}");
                    Console.WriteLine($"Допустимая погрешность: {tolerance:F6}");
                    Console.WriteLine($"Разница: {Math.Abs(actualMean - expectedMean):F6}");
                    Console.WriteLine($"Статус теста: {(testPassed ? "✓ ПРОШЁЛ" : "✗ НЕ ПРОШЁЛ")}");

                    // Подсказка при ошибке
                    if (!testPassed)
                    {
                        Console.WriteLine($"\nПодсказка: Проверьте правильность ожидаемого значения или увеличьте погрешность.");
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"\nОшибка: {ex.Message}");
                }

                // 7. Продолжить тестирование?
                Console.WriteLine("\nХотите провести ещё один тест? (да/нет): ");
                string answer = Console.ReadLine()?.Trim().ToLower();
                continueTesting = (answer == "да" || answer == "д" || answer == "yes" || answer == "y");
                Console.WriteLine();
            }

            Console.WriteLine("Тестирование завершено. Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        /// <summary>
        /// Ввод массива чисел из консоли
        /// </summary>
        static double[] InputArray()
        {
            Console.WriteLine("Введите числа через пробел (можно использовать десятичную точку или запятую):");
            Console.Write("> ");
            string input = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(input))
            {
                Console.Write("Массив не может быть пустым. Повторите ввод: ");
                input = Console.ReadLine();
            }

            try
            {
                // Обработка запятых и точек как десятичных разделителей
                var numbers = input.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                   .Select(s => double.Parse(s.Replace(',', '.')))
                                   .ToArray();

                if (numbers.Length == 0)
                    throw new ArgumentException("Массив не содержит чисел.");

                return numbers;
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введены некорректные числа. Повторите ввод.");
                return InputArray();
            }
        }

        /// <summary>
        /// Вычисляет среднее арифметическое положительных элементов массива
        /// </summary>
        public static double CalculateMeanPositive(double[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                throw new ArgumentException("Массив не может быть пустым.");

            double sum = 0;
            int count = 0;

            foreach (double num in numbers)
            {
                if (num > 0)
                {
                    sum += num;
                    count++;
                }
            }

            if (count == 0)
                throw new ArgumentException("Массив не содержит положительных элементов.");

            return sum / count;
        }
    }
}
