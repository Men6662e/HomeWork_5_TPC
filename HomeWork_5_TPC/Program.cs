using System; // Список библиотек using (System для вывода в консоль) они не нужны так как этот код top-level statements
using System.Collections.Generic; // Список библиотек using (System.Collections.Generic для списка в консоли)
                                  // они не нужны так как этот код top-level statements

namespace HomeWork_5_TPC
{
    class Program // Создаем стартовый класс программы
    {
        static void Main(string[] args) // Главный метод — точка входа, откуда начнется выполнение кода
        {
            Console.WriteLine("--- Система обработки текста на плагинах ---\n"); // Выводим красивый заголовок в консоль

            string sourceText = "Hello World! This is a test."; // Создаем переменную с исходным текстом из задания
            Console.WriteLine($"Искодная строка: {sourceText}\n"); // Выводим исходную строку на экран

            List<ITextPlugin> plugins = new List<ITextPlugin> // Создаем список, который может хранить любые плагины
            {
                new ToUpperPlugin(), // Кладим в список первый плагин (в верхний регистр)
                new SpaceRemoverPlugin(), // Кладим в список второй плагин (удаление пробелов)
                new ReversePlugin() // Кладим в список третий плагин (ревёрс)
            };

            Console.WriteLine("Примененные плагины:"); // Выводим пояснительный текст перед списком плагинов
            foreach (var plugin in plugins) // Запускаем цикл, чтобы перебрать созданные плагины
            {
                Console.WriteLine($"- {plugin.GetType().Name}"); // Автоматически узнаем системное имя класса и печатаем его
            }

            TextProcessor processor = new TextProcessor(); // Создаем объект нашего главного класса-обработчика
            string finalResult = processor.ProcessText(sourceText, plugins); // Передаем ему текст со списком пагинов и получаем итог

            Console.WriteLine($"\nРезультат после обработки: {finalResult}"); // Выводим финальную обработанную строку на экран
            Console.ReadLine(); // Держим консоль открытой, пока пользователь не нажмёт Enter
        }
    }
}