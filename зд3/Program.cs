using System;
namespace StringValidatorApp
{
    public class EmptyStringException : Exception
    {
        public EmptyStringException() : base("Ошибка: Передана пустая строка или значение null.") { }
        public EmptyStringException(string message) : base(message) { }
    }
    public class StringProcessor
    {
        public void ValidateInput(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                throw new EmptyStringException("Входная строка не может быть пустой. Пожалуйста, введите текст.");
            }
            Console.WriteLine($"Ввод прошел проверку: '{input}'");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            StringProcessor processor = new StringProcessor();
            try
            {
                Console.WriteLine("Тест 1: Передаем корректную строку...");
                processor.ValidateInput("Привет, мир!");
            }
            catch (EmptyStringException ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine();
            try
            {
                Console.WriteLine("Тест 2: Передаем пустую строку...");
                processor.ValidateInput("");
            }
            catch (EmptyStringException ex)
            {
                Console.WriteLine($"Поймано исключение: {ex.Message}");
            }
            Console.ReadKey();
        }
    }
}
