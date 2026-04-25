using System;

namespace OrderRefactor
{
    public class NotificationService
    {
        public void SendOrderConfirmation()
        {
            Console.WriteLine("Отправка email-уведомления: 'Ваш заказ принят'.");
        }
    }
}