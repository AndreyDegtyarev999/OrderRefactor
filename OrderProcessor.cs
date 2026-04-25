using System;
namespace OrderRefactor
{
    public class OrderProcessor
    {
        private readonly OrderValidator _validator;
        private readonly OrderRepository _repository;
        private readonly NotificationService _notifier;

        public OrderProcessor(OrderValidator validator, OrderRepository repository, NotificationService notifier)
        {
            _validator = validator;
            _repository = repository;
            _notifier = notifier;
        }
        public void ProcessOrder(string itemName, int quantity)
        {
            if (!_validator.Validate(itemName, quantity, out var error))
            {
                Console.WriteLine(error);
                return;
            }
            Console.WriteLine("Заказ прошел валидацию.");
            _repository.Save(itemName, quantity);
            _notifier.SendOrderConfirmation();
        }
    }
}