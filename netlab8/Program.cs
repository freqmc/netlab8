using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary1;
using ClassLibrary2;
using ClassLibrary3;

namespace netlab8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.GetEncoding(1251);
            int choice;
            while (true)
            {
                Console.WriteLine("Выберите фукнцию (1-6). Для выхода введите 0\n" +
                    "1) Разность первого и последнего чисел\n" +
                    "2) Создать папку\n" +
                    "3) Создание текстового файла\n" +
                    "4) Посмотреть содержимое файла\n" +
                    "5) Открыть Windows Forms\n");
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Неверный ввод данных");
                    continue;
                }
                switch (choice)
                {
                    case 1:
                        task1();
                        break;
                    case 2:
                        task2();
                        break;
                    case 3:
                        task3();
                        break;
                    case 4:
                        task4();
                        break;
                    case 5:
                        Form1 form = new Form1();
                        form.ShowDialog();
                        break;
                    case 0:
                        return;
                }
            }
        }

        static void task1()
        {
            Console.Write("Введите имя файла с числами (*.txt): ");
            string fileName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(fileName))
            {
                Console.WriteLine("Ошибка: имя файла не может быть пустым.");
                return;
            }

            string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string filePath = Path.Combine(appDirectory, fileName);

            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"Файл '{fileName}' не найден в папке: {appDirectory}");
                    return;
                }

                double difference = CalculateFirstMinusLast(filePath);
                Console.WriteLine($"Разность (первое − последнее) = {difference:F6}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static double CalculateFirstMinusLast(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            List<double> numbers = new List<double>();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(new char[] { ' ', '\t', ',', ';' },
                                            StringSplitOptions.RemoveEmptyEntries);

                foreach (string part in parts)
                {
                    if (double.TryParse(part, out double num))
                    {
                        numbers.Add(num);
                    }
                }
            }

            if (numbers.Count == 0)
                throw new InvalidOperationException("В файле не найдено ни одного числа.");

            double first = numbers[0];
            double last = numbers[numbers.Count - 1];
            return first - last;
        }

        static void task2()
        {
            Console.Write("Введите имя папки для создания: ");
            string folderName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(folderName))
            {
                Console.WriteLine("Ошибка: имя папки не может быть пустым.");
                return;
            }

            try
            {
                FolderCreator folderCreator = new FolderCreator();
                folderCreator.CreateFolder(folderName);
                Console.WriteLine($"Папка '{folderName}' успешно создана");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void task3()
        {
            Console.WriteLine("Создание текстового файла");
            Console.WriteLine("1 — Через StreamWriter");
            Console.WriteLine("2 — Через File.WriteAllText");

            Console.Write("\nВыберите метод (1 или 2): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || (choice != 1 && choice != 2))
            {
                Console.WriteLine("Ошибка: выберите 1 или 2.");
                return;
            }

            Console.Write("Введите имя файла (например, output.txt): ");
            string fileName = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(fileName))
            {
                Console.WriteLine("Ошибка: имя файла не может быть пустым.");
                return;
            }

            string content = $"Данный файл создан методом {choice}";
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

            var creator = new FileCreator();

            try
            {
                if (choice == 1)
                {
                    creator.CreateFileStreamWriter(filePath, content);
                }
                else
                {
                    creator.CreateFileWriteAllText(filePath, content);
                }

                Console.WriteLine($"\nФайл успешно создан: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка при создании файла: {ex.Message}");
            }
        }

        static void task4()
        {
            Console.Write("Введите имя файла для чтения: ");
            string fileName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(fileName))
            {
                Console.WriteLine("Ошибка: имя файла не может быть пустым.");
                return;
            }
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);
            var reader = new FileReader();
            string content = reader.ReadFile(filePath);

            Console.WriteLine("\n--- Содержимое файла ---");
            Console.WriteLine(content);
            Console.WriteLine("--------------------------");
        }
    }
}
