using System;
using System.IO;
namespace OrderRefactor
{
    public class OrderRepository
    {
        private readonly string _filePath;

        public OrderRepository(string filePath = "order.txt")
        {
            _filePath = filePath;
        }

        public void Save(string itemName, int quantity)
        {
            File.WriteAllText(_filePath, $"Товар: {itemName}, Количество: {quantity}");
            Console.WriteLine("Заказ сохранен в файл.");
        }
    }
}