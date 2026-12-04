using System; // Список библиотек using (System для вывода в консоль) они не нужны так как этот код top-level statements
using System.Collections.Generic; // Список библиотек using (System.Collections.Generic для списка в консоли)
                                  // они не нужны так как этот код top-level statements

namespace HomeWork_5_TPC
{
    public interface ITextPlugin // Объявляем интерфейс-контракт для будущих плагинов
    {
        string Process(string input); // Правило: каждый плагин обязан иметь такой метод
    }

    public class ToUpperPlugin : ITextPlugin // Класс обязуется выполнять контракт интерфейса
    {
        public string Process(string input) // Реализуем обязательный метод для перевода в верхний регистр
        {
            return input.ToUpper(); // Делаем все буквы заглавными и возвращаем результат
        }
    }

    public class SpaceRemoverPlugin : ITextPlugin // Класс обязуется выполнять конракт интерфейса
    {
        public string Process(string input) // Реализуем обязательный метод для удаления пробелов
        {
            return input.Replace(" ", ""); // Заменяем все пробелы на "ничего" и возвращаем результат
        }
    }

    public class ReversePlugin : ITextPlugin // Класс обязуется выполнять контракт интерфейса
    {
        public string Process(string input) // Реализуем обязательный метод для переворота строки
        {
            char[] charArray = input.ToCharArray(); // Разбиваем строку на массив отдельных символов
            Array.Reverse(charArray); // Раворачиваем этот массив задом наперед
            return new string(charArray); // Собираем из перевернутого массива новую строку и возвращаем её
        }
    }

    public class TextProcessor // Создаем класс-движок, управляющий обработкой
    {
        public string ProcessText(string originalText, List<ITextPlugin> plugins) // Метод принимает текст и список плагинов
        {
            string currentResult = originalText; // Создаем переменную, где будем копить изменения текста

            foreach (var plugin in plugins) // Запускаем цикл: берем по очереди каждый плагин из списка
            {
                currentResult = plugin.Process(currentResult); // Передаем текст в плагин, а результат пишем обратно в переменную
            }

            return currentResult; // Возвращаем финальный результат, когда все плагины отработали
        }
    }
}