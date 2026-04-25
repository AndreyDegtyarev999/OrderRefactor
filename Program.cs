using System;

namespace OrderRefactor
{
    class Program
    {
        static void Main()
        {
            var validator = new OrderValidator();
            var repository = new OrderRepository();
            var notifier = new NotificationService();
            var processor = new OrderProcessor(validator, repository, notifier);
            Console.WriteLine("--- Обработка нового заказа ---");
            Console.Write("Введите название товара: ");
            var itemName = Console.ReadLine();
            Console.Write("Введите количество: ");
            int quantity = int.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine();
            processor.ProcessOrder(itemName, quantity);
            Console.WriteLine("\n--- Попытка обработки некорректного заказа ---");
            Console.Write("Введите название товара: ");
            var badName = Console.ReadLine();
            Console.Write("Введите количество: ");
            int badQty = int.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine();
            processor.ProcessOrder(badName, badQty);
        }
    }
}