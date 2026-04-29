using System;
namespace DatabaseApp
{
    public class DatabaseConnectionException : Exception
    {
        public DatabaseConnectionException(string message, Exception innerException)
            : base(message, innerException) { }
    }
    public class DatabaseConnector
    {
        public void Connect(string connectionString)
        {
            throw new InvalidOperationException("Сервер базы данных недоступен или строка подключения неверна.");
        }
    }
    public class DatabaseManager
    {
        private DatabaseConnector _connector = new DatabaseConnector();
        public void InitializeConnection(string connStr)
        {
            try
            {
                _connector.Connect(connStr);
            }
            catch (Exception ex)
            {
                throw new DatabaseConnectionException("Не удалось инициализировать соединение с БД через менеджер.", ex);
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            DatabaseManager manager = new DatabaseManager();
            try
            {
                manager.InitializeConnection("Server=MyServer;DB=Test;");
            }
            catch (DatabaseConnectionException ex)
            {
                Console.WriteLine("--- ЛОГ ОШИБКИ ---");
                Console.WriteLine($"Сообщение: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Внутреннее исключение: {ex.InnerException.Message}");
                }
                Console.WriteLine("\n--- СТЕК ВЫЗОВОВ ---");
                Console.WriteLine(ex.StackTrace);

                Console.WriteLine("\n--- ПОЛНАЯ ИНФОРМАЦИЯ (ToString) ---");
                Console.WriteLine(ex.ToString());
            }
            Console.ReadKey();
        }
    }
}
