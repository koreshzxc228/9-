using System;
using System.IO;
using System.Text;

namespace TextEditorConsole
{
    class Program
    {
        private static string currentFile = "";
        private static StringBuilder text = new StringBuilder();
        private static bool isModified = false;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== ТЕКСТОВЫЙ РЕДАКТОР (Консольный) ===");
            ShowMenu();

            while (true)
            {
                Console.Write("\nВыберите действие: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": NewFile(); break;
                    case "2": OpenFile(); break;
                    case "3": SaveFile(); break;
                    case "4": ShowText(); break;
                    case "5": EditText(); break;
                    case "6": FindText(); break;
                    case "7": FileInfo(); break;
                    case "8": ShowMenu(); break;
                    case "0": Exit(); return;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("=== ТЕКСТОВЫЙ РЕДАКТОР ===");
            Console.WriteLine("1 - Создать новый файл");
            Console.WriteLine("2 - Открыть файл");
            Console.WriteLine("3 - Сохранить файл");
            Console.WriteLine("4 - Просмотреть текст");
            Console.WriteLine("5 - Редактировать текст");
            Console.WriteLine("6 - Найти текст");
            Console.WriteLine("7 - Информация о файле");
            Console.WriteLine("8 - Показать меню");
            Console.WriteLine("0 - Выход");
            Console.WriteLine("===========================");
        }

        static void NewFile()
        {
            if (isModified && text.Length > 0)
            {
                Console.Write("Сохранить текущий файл? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    SaveFile();
                }
            }

            text.Clear();
            currentFile = "";
            isModified = false;
            Console.WriteLine("Создан новый файл");
        }

        static void OpenFile()
        {
            Console.Write("Введите путь к файлу: ");
            string path = Console.ReadLine();

            try
            {
                if (File.Exists(path))
                {
                    text.Clear();
                    text.Append(File.ReadAllText(path, Encoding.UTF8));
                    currentFile = path;
                    isModified = false;
                    Console.WriteLine($"Файл открыт: {path}");
                    Console.WriteLine($"Размер: {text.Length} символов");
                }
                else
                {
                    Console.WriteLine("Файл не найден!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void SaveFile()
        {
            try
            {
                if (string.IsNullOrEmpty(currentFile))
                {
                    Console.Write("Введите путь для сохранения: ");
                    currentFile = Console.ReadLine();
                }

                File.WriteAllText(currentFile, text.ToString(), Encoding.UTF8);
                isModified = false;
                Console.WriteLine($"Файл сохранен: {currentFile}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения: {ex.Message}");
            }
        }

        static void ShowText()
        {
            if (text.Length == 0)
            {
                Console.WriteLine("Текст пуст");
                return;
            }

            Console.WriteLine("\n=== СОДЕРЖИМОЕ ФАЙЛА ===");
            Console.WriteLine(text.ToString());
            Console.WriteLine("=========================");
            Console.WriteLine($"Всего символов: {text.Length}");
        }

        static void EditText()
        {
            Console.WriteLine("\nРежим редактирования (для выхода введите 'exit')");

            while (true)
            {
                Console.Write(">> ");
                string input = Console.ReadLine();

                if (input.ToLower() == "exit")
                    break;

                text.AppendLine(input);
                isModified = true;
            }

            Console.WriteLine("Редактирование завершено");
        }

        static void FindText()
        {
            if (text.Length == 0)
            {
                Console.WriteLine("Текст пуст");
                return;
            }

            Console.Write("Введите текст для поиска: ");
            string searchText = Console.ReadLine();

            if (string.IsNullOrEmpty(searchText))
            {
                Console.WriteLine("Пустой поисковый запрос");
                return;
            }

            string fullText = text.ToString();
            int count = 0;
            int index = 0;

            Console.WriteLine("\nРезультаты поиска:");
            while ((index = fullText.IndexOf(searchText, index, StringComparison.OrdinalIgnoreCase)) >= 0)
            {
                Console.WriteLine($"Найдено в позиции {index}");
                index += searchText.Length;
                count++;
            }

            Console.WriteLine($"Всего найдено: {count} совпадений");
        }

        static void FileInfo()
        {
            Console.WriteLine("\n=== ИНФОРМАЦИЯ О ФАЙЛЕ ===");
            Console.WriteLine($"Текущий файл: {(string.IsNullOrEmpty(currentFile) ? "Не сохранен" : currentFile)}");
            Console.WriteLine($"Размер текста: {text.Length} символов");
            Console.WriteLine($"Количество строк: {text.ToString().Split('\n').Length}");
            Console.WriteLine($"Изменен: {(isModified ? "Да" : "Нет")}");

            if (!string.IsNullOrEmpty(currentFile) && File.Exists(currentFile))
            {
                FileInfo info = new FileInfo(currentFile);
                Console.WriteLine($"Размер файла: {info.Length} байт");
                Console.WriteLine($"Создан: {info.CreationTime}");
                Console.WriteLine($"Изменен: {info.LastWriteTime}");
            }
            Console.WriteLine("==========================");
        }

        static void Exit()
        {
            if (isModified)
            {
                Console.Write("Сохранить изменения перед выходом? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    SaveFile();
                }
            }

            Console.WriteLine("До свидания!");
        }
    }
}