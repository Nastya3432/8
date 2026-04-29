using System;
namespace BankApp
{
    public class InsufficientFundsException : Exception
    {
        public InsufficientFundsException() : base("На счете недостаточно средств.") { }
        public InsufficientFundsException(string message) : base(message) { }
        public InsufficientFundsException(string message, Exception innerException)
            : base(message, innerException) { }
    }
    public class BankAccount
    {
        public decimal Balance { get; private set; }
        public BankAccount(decimal initialBalance)
        {
            Balance = initialBalance;
        }
        public void Withdraw(decimal amount)
        {
            if (amount > Balance)
            {
                throw new InsufficientFundsException($"Попытка снять {amount:C}, но на балансе всего {Balance:C}.");
            }
            Balance -= amount;
            Console.WriteLine($"Снято успешно: {amount:C}. Остаток: {Balance:C}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount(500); 
            try
            {
                Console.WriteLine("Пытаемся снять 200...");
                account.Withdraw(200);

                Console.WriteLine("\nПытаемся снять 1000...");
                account.Withdraw(1000); 
            }
            catch (InsufficientFundsException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Причина: {ex.InnerException.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Общая системная ошибка: {ex.Message}");
            }
            Console.WriteLine("\nПрограмма завершена.");
            Console.ReadKey();
        }
    }
}
