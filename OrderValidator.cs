using System;
namespace OrderRefactor
{
	public class OrderValidator
	{
		public bool Validate(string itemName, int quantity, out string? errorMessage)
		{
			errorMessage = null;

			if (string.IsNullOrEmpty(itemName))
			{
				errorMessage = "Ошибка: Название товара не может быть пустым.";
				return false;
			}

			if (quantity <= 0)
			{
				errorMessage = "Ошибка: Количество должно быть больше нуля.";
				return false;
			}

			return true;
		}
	}
}